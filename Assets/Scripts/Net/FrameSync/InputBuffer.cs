using System;
using System.Collections.Generic;
using Manager;
using Newtonsoft.Json;
using Tools;
using Unity.VisualScripting;
using UnityEngine;

namespace Net.FrameSync
{
    public struct LocalPlayerInputEvent
    {
        public int frameId;
        public InputContent inputContent; // 修改

        public LocalPlayerInputEvent(InputContent inputContent, int frameId)
        {
            this.inputContent = inputContent;
            this.frameId = frameId;
        }

        static LocalPlayerInputEvent e;

        public static void Trigger(InputContent inputContent, int frameId)
        {
            e.frameId = frameId;
            e.inputContent = inputContent;
            MMEventManager.TriggerEvent(e);
        }
    }

    public struct AddPlayerInputEvent
    {
        public FrameInput input; // 修改

        public AddPlayerInputEvent(FrameInput input)
        {
            this.input = input;
        }

        static AddPlayerInputEvent e;

        public static void Trigger(FrameInput input)
        {
            e.input = input;
            MMEventManager.TriggerEvent(e);
        }
    }

    public class InputBuffer : MMEventListener<LocalPlayerInputEvent>,
        MMEventListener<AddPlayerInputEvent>
    {
        private Dictionary<int, List<PlayerInput>> frameInputs = new Dictionary<int, List<PlayerInput>>();

        private FrameInput tmpFrameLocalInput = new FrameInput();
        private Dictionary<string, InputContent> tmpInputs = new Dictionary<string, InputContent>();
        
        public void Init()
        {
            this.MMEventStartListening<LocalPlayerInputEvent>();
            this.MMEventStartListening<AddPlayerInputEvent>();
        }

        private void AddInput(FrameInput input)
        {
            var frame = input.frameId;
            if (!frameInputs.ContainsKey(input.frameId))
                frameInputs[frame] = new List<PlayerInput>();
            frameInputs[frame].Add(input.input);
        }

        public Dictionary<string, InputContent> GetInputs(int frame)
        {
            tmpInputs.Clear();
            var playersInput = frameInputs.TryGetValue(frame, out var inputs) ? inputs : new List<PlayerInput>();
            frameInputs.Remove(frame);

            foreach (var playerLocalInput in playersInput)
            {
                tmpInputs[playerLocalInput.playerId] = playerLocalInput.inputContent;
            }

            return tmpInputs;
        }

        public void LocalInput(InputContent inputContent, int frameId)
        {
            tmpFrameLocalInput.frameId = frameId;
            tmpFrameLocalInput.input = new PlayerInput()
            {
                playerId = UserManager.Instance.playerContext.id,
                inputContent = inputContent,
            };
            if (!NetManager.Instance.IsHost())
            {
                NetManager.Instance.SendMsg(NetEventType.UserInput, JsonConvert.SerializeObject(tmpFrameLocalInput));
            }
            else
            {
                AddInput(new FrameInput()
                {
                    frameId = frameId,
                    input = tmpFrameLocalInput.input,
                });
            }
        }

        public void OnMMEvent(LocalPlayerInputEvent e)
        {
            LocalInput(e.inputContent, e.frameId);
        }

        public void OnMMEvent(AddPlayerInputEvent e)
        {
            AddInput(e.input);
        }
    }
}