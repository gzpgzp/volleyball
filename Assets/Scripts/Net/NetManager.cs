using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;
using Battle;
using Manager;
using Net.FrameSync;
using Tools;
using Net.NetRoom;
using UnityEngine;
using Newtonsoft.Json;

namespace Net
{
    public enum NetType
    {
        None,
        Guest,
        Host,
    }

    public class NetContext
    {
        public NetEventType netEventType;
        public string msg;
    }
    
    class ClientConnection {
        public TcpClient tcpClient;
        public string playerId; // 可在 AddRoom 时设置
    }

    public class NetManager : MMSingleton<NetManager>, 
        MMEventListener<NetInitEvent>
    {
        [SerializeField] private bool isBattleTest;
        private TcpListener listener;
        private List<ClientConnection> connectedClients = new List<ClientConnection>();
        private TcpClient client;
        private NetworkStream stream;
        private ConcurrentQueue<string> messageQueue = new ConcurrentQueue<string>();

        private NetRoomContext roomContext;
        private NetType netType;
        
        private NetContext tmpNetContext;

        private void Start()
        {
            this.MMEventStartListening();
            listener = null;
            stream = null;
            connectedClients = new List<ClientConnection>();
            netType = NetType.None;
            tmpNetContext = new NetContext();
        }

        public string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());

            foreach (var ip in host.AddressList)
            {
                // 只取 IPv4 地址，排除 IPv6 和回环地址
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }

            return "127.0.0.1"; // fallback
        }

        public void OnMMEvent(NetInitEvent e)
        {
            netType = e.netType;
            if (e.netType == NetType.Host)
            {
                InitHost(e.address,e.port);
            }
            else
            {
                InitGuest(e.address,e.port);
            }
        }

        public List<string> GetRoomPlayerIds()
        {
            var playerIds = new List<string>();
            foreach (var player in roomContext.players)
            {
                playerIds.Add(player.id);
            }

            return playerIds;
        }

        public PlayerContext GetPlayerContext(string id)
        {
            foreach (var player in roomContext.players)
            {
                if (player.id == id)
                {
                    return player;
                }
            }

            return null;
        }

        #region 初始化网络

        // 初始化游客
        private void InitGuest(string ip, int port = 9999)
        {
            try
            {
                client = new TcpClient();
                client.Connect(ip, port); // 连接主机
                stream = client.GetStream();
                Debug.Log("连接主机成功");

                // 初始化本地房间信息（仅自己）
                roomContext = new NetRoomContext
                {
                    roomId = ip + ":" + port,
                    roomName = ip + ":" + port,
                    players = new List<PlayerContext> { UserManager.Instance.playerContext }
                };

                // 启动接收线程监听主机广播
                new Thread(() => ReceiveLoop(new ClientConnection()
                {
                    tcpClient = client,
                })).Start();

                // 向主机发送“我加入了”的消息
                OnGuestCreated();
            }
            catch (Exception ex)
            {
                Debug.LogError("连接主机失败：" + ex.Message);
            }
        }


        private void OnGuestCreated()
        {
            Debug.Log("guest created");
            SendMsg(NetEventType.AddRoom, JsonConvert.SerializeObject(UserManager.Instance.playerContext));
        }

        // 初始化房主
        private void InitHost(string ip,int port = 9999)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Debug.Log("正在房间中，等待加入");
            listener.BeginAcceptTcpClient(OnClientConnected, null);

            roomContext = new NetRoomContext()
            {
                roomId = ip + ":" + port,
                roomName = ip + ":" + port,
                players = new List<PlayerContext>() { UserManager.Instance.playerContext }
            };

            OnHostCreated(roomContext);
        }

        private void OnHostCreated(NetRoomContext roomContext)
        {
            NetInitRoomEvent.Trigger(roomContext);
        }

        private void OnClientConnected(IAsyncResult ar)
        {
            var newClient = listener.EndAcceptTcpClient(ar);

            var clientConn = new ClientConnection
            {
                tcpClient = newClient,
                playerId = null // 初始为空，等待访客发来的 AddRoom 消息
            };

            lock (connectedClients)
            {
                connectedClients.Add(clientConn);
            }

            new Thread(() => ReceiveLoop(clientConn)).Start();

            listener.BeginAcceptTcpClient(OnClientConnected, null);
        }

        #endregion
        
        #region 网络监听

        private void ReceiveLoop(ClientConnection clientConn)
        {
            NetworkStream clientStream = clientConn.tcpClient.GetStream();
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int count = clientStream.Read(buffer, 0, buffer.Length);
                    if (count <= 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, count);
                    messageQueue.Enqueue(msg);

                    if (IsHost())
                    {
                        BroadcastMsgToGuests(msg, except: clientConn.tcpClient);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("接收异常: " + ex.Message);
            }
        }

        private void BroadcastMsgToGuests(string msg, TcpClient except = null)
        {
            byte[] data = Encoding.UTF8.GetBytes(msg);
            lock (connectedClients)
            {
                foreach (var conn in connectedClients)
                {
                    if (conn.tcpClient == except) continue;
                    try
                    {
                        NetworkStream ns = conn.tcpClient.GetStream();
                        ns.Write(data, 0, data.Length);
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning("广播失败: " + e.Message);
                    }
                }
            }
        }
        
        private void Update()
        {
            while (messageQueue.TryDequeue(out var msg))
            {
                var context = JsonConvert.DeserializeObject<NetContext>(msg);
                ParseNetworkMsg(context);
            }
        }

        public void SendMsg(NetEventType netEventType, string msg)
        {
            tmpNetContext.netEventType = netEventType;
            tmpNetContext.msg = msg;
            SendMsg(tmpNetContext);
        }

        public void SendMsg(NetContext netContext)
        {
            // Debug.Log($"send msg type is {netContext.netEventType}");

            string json = JsonConvert.SerializeObject(netContext);
            byte[] data = Encoding.UTF8.GetBytes(json);

            if (IsHost())
            {
                // 主机自己解析 + 广播
                ParseNetworkMsg(netContext);
                BroadcastMsgToGuests(json); // 广播给所有访客
            }
            else if (stream != null)
            {
                stream.Write(data, 0, data.Length);
            }
        }

        // TODO: 后续是否所有操作都应该分为 操作指令和主机反馈
        private void ParseNetworkMsg(NetContext context)
        {
            switch (context.netEventType)
            {
                case NetEventType.InitRoom:
                    roomContext = JsonConvert.DeserializeObject<NetRoomContext>(context.msg);
                    NetInitRoomEvent.Trigger(roomContext);
                    break;
                case NetEventType.AddRoom:
                    if (IsHost())
                    {
                        var ctx = JsonConvert.DeserializeObject<PlayerContext>(context.msg);
                        if (!roomContext.players.Exists(p => p.id == ctx.id))
                        {
                            roomContext.players.Add(ctx);
                            NetAddPlayerEvent.Trigger(roomContext);

                            lock (connectedClients)
                            {
                                foreach (var conn in connectedClients)
                                {
                                    if (conn.playerId == null) // 第一次发来的AddRoom
                                    {
                                        conn.playerId = ctx.id;
                                        break;
                                    }
                                }
                            }

                            SendMsg(NetEventType.InitRoom, JsonConvert.SerializeObject(roomContext));
                        }
                    }
                    break;
                case NetEventType.EnterBattle:
                    EnterBattleEvent.Trigger(); // TODO: 虽然子客户端已经在上面发送过房间信息了，但是在这一步在发送一次校准更好？
                    break;
                case NetEventType.InitBattlePreparation:
                    InitBattlePreparationEvent.Trigger(JsonConvert.DeserializeObject<PlayersSelectHero>(context.msg));
                    break;
                case NetEventType.SelectHeroOver:
                    if (IsHost())
                    {
                        SelectHeroEvent.Trigger(JsonConvert.DeserializeObject<SelectHeroContext>(context.msg));
                    }
                    break;
                case NetEventType.InitBattle:
                    BattleInitEvent.Trigger(JsonConvert.DeserializeObject<BattleInitContext>(context.msg));
                    break;
                case NetEventType.FrameSync:
                    FrameSyncEvent.Trigger(JsonConvert.DeserializeObject<FrameData>(context.msg));
                    break;
                case NetEventType.UserInput:
                    if (IsHost())
                    {
                        AddPlayerInputEvent.Trigger(JsonConvert.DeserializeObject<FrameInput>(context.msg));
                    }
                    break;
                case NetEventType.StartLittleGame:
                    BattleStartLittleGameEvent.Trigger();
                    break;
                case NetEventType.EndLittleGame:
                    BattleEndLittleGameEvent.Trigger(context.msg);
                    break;
                case NetEventType.EndGame:
                    BattleEndGameEvent.Trigger(context.msg);
                    break;
            }
        }

        public bool IsHost()
        {
            return netType == NetType.Host;
        }

        #endregion

        public void EnterBattle()
        {
            if (IsHost())
            {
                SendMsg(NetEventType.EnterBattle,"");
            }
        }
    }
}