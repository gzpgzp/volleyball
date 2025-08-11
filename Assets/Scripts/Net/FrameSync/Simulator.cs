using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using AE_BEPUPhysics_Addition;
using Battle;
using FixMath.NET;
using Manager;
using Newtonsoft.Json;
using Tools;
using UnityEngine;

namespace Net.FrameSync
{
    public struct FrameSyncEvent
    {
        public FrameData data;

        public FrameSyncEvent(FrameData data)
        {
            this.data = data;
        }

        static FrameSyncEvent e;

        public static void Trigger(FrameData data)
        {
            e.data = data;
            MMEventManager.TriggerEvent(e);
        }
    }

    public class Simulator : MonoBehaviour, MMEventListener<FrameSyncEvent>, MMEventListener<BattleStateChangeQuest>
    {
        private Fix64 logicDelta = (1f / 30f).ToFix64();
        private Fix64 logicTimer;
        private int frame = -1;
        
        private FrameData tmpFrameData = new FrameData();
        
        private GameWorld gameWorld;
        private InputBuffer inputBuffer;

        private InputContent myInput = new InputContent();
        private bool isSendInput = false;
        private Dictionary<MatchState,int> statesAction = new Dictionary<MatchState, int>();
        
        private Dictionary<int, FrameData> frameDataBuffer = new Dictionary<int, FrameData>();

        public void Init(BattleInitContext ctx)
        {
            this.MMEventStartListening<FrameSyncEvent>();
            this.MMEventStartListening<BattleStateChangeQuest>();

            frame = NetManager.Instance.IsHost() ? 0 : -1;
            inputBuffer = new InputBuffer();
            inputBuffer.Init();

            gameWorld = new GameWorld();
            gameWorld.InitWorld(ctx);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                myInput.heroOneJump = true;
                isSendInput = true;
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                myInput.heroTwoJump = true;
                isSendInput = true;
            }

            if (isSendInput)
            {
                LocalPlayerInputEvent.Trigger(new InputContent()
                {
                    heroOneJump = myInput.heroOneJump,
                    heroTwoJump = myInput.heroTwoJump,
                }, frame + 1);
                myInput.heroOneJump = false;
                myInput.heroTwoJump = false;
                isSendInput = false;
            }
        }

        // todo: 这个应该需要区分主机和客机的运行
        public void FixedUpdate()
        {
            if (NetManager.Instance.IsHost())
            {
                logicTimer += Time.fixedDeltaTime;

                while (logicTimer >= logicDelta)
                {
                    logicTimer -= logicDelta;
                    var inputs = inputBuffer.GetInputs(frame);
                    
                    tmpFrameData.frameId = frame;
                    tmpFrameData.playerInputs = inputs;
                    tmpFrameData.state = GetMatchState();
                    
                    NetManager.Instance.SendMsg(NetEventType.FrameSync, JsonConvert.SerializeObject(tmpFrameData));
                    frame++;
                }
            }
        }

        private void FrameUpdate(FrameData frameData)
        {
            if (!NetManager.Instance.IsHost())
            {
                if (frame == frameData.frameId - 1)
                {
                    frame = frameData.frameId;
                    gameWorld.FrameUpdate(frameData);
                    
                    if (frameDataBuffer.ContainsKey(frame + 1))
                    {
                        FrameUpdate(frameDataBuffer[frame + 1]);
                        frameDataBuffer.Remove(frame + 1);
                    }
                }
                else
                {
                    frameDataBuffer.Add(frameData.frameId, frameData);
                }
            }
            else
            {
                gameWorld.FrameUpdate(frameData);
            }
        }

        private MatchState GetMatchState()
        {
            if (statesAction.Count == 0)
            {
                return MatchState.None;
            }

            MatchState matchState = MatchState.None;
            foreach (var kv in statesAction)
            {
                if (kv.Value == frame)
                {
                    matchState = kv.Key;
                }
            }

            statesAction.Remove(matchState);

            return matchState;
        }

        public void OnMMEvent(FrameSyncEvent e)
        {
            FrameUpdate(e.data);
        }

        public void OnApplicationQuit()
        {
            string host = NetManager.Instance.IsHost() ? "host" : "client";
            string path = Path.Combine(Application.persistentDataPath, $"saved_list_{host}.txt");

            try
            {
                File.WriteAllLines(path, gameWorld.GetFrameLog());
                Debug.Log("已保存 List<string> 到: " + path);
            }
            catch (System.Exception ex)
            {
                Debug.LogError("保存失败: " + ex.Message);
            }
        }

        public void OnMMEvent(BattleStateChangeQuest e)
        {
            if (NetManager.Instance.IsHost())
            {
                statesAction[e.state] = frame + e.frameCnt;
            }
        }
    }
}