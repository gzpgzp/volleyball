using System.Collections.Generic;
using Battle;
using Manager;
using Net.NetRoom;
using Tools;

namespace Net
{
    public struct NetInitEvent
    {
        public NetType netType;
        public string address;
        public int port;
        
        public NetInitEvent(NetType netType,string address,int port)
        {
            this.netType = netType;
            this.address = address;
            this.port = port;
        }

        static NetInitEvent e;

        public static void Trigger(NetType netType,string address,int port)
        {
            e.netType = netType;
            e.address = address;
            e.port = port;
            MMEventManager.TriggerEvent(e);
        }
    }
    
    public struct NetAddPlayerEvent
    {
        public NetRoomContext roomContext;
        
        public NetAddPlayerEvent(NetRoomContext roomContext)
        {
            this.roomContext = roomContext;
        }

        static NetAddPlayerEvent e;

        public static void Trigger(NetRoomContext roomContext)
        {
            e.roomContext = roomContext;
            MMEventManager.TriggerEvent(e);
        }
    }
    
    public struct NetInitRoomEvent
    {
        public NetRoomContext roomContext;
        
        public NetInitRoomEvent(NetRoomContext roomContext)
        {
            this.roomContext = roomContext;
        }

        static NetInitRoomEvent e;

        public static void Trigger(NetRoomContext roomContext)
        {
            e.roomContext = roomContext;
            MMEventManager.TriggerEvent(e);
        }
    }
    
    public struct EnterBattleEvent
    {
        static EnterBattleEvent e;

        public static void Trigger()
        {
            MMEventManager.TriggerEvent(e);
        }
    }
}