using System;
using System.Collections.Generic;
using UnityEngine;

namespace Net.FrameSync
{
    [Serializable]
    public class FrameData
    {
        public int frameId;
        public Dictionary<string, InputContent> playerInputs; // id -> input string
        public MatchState state;
    }

    public enum MatchState
    {
        None = 0,
        MatchStart,
        SetStart,
        BallRebirth,
        SetEnd,
        MatchEnd,
    }

    [Serializable]
    public class PlayerInput
    {
        public string playerId;
        public InputContent inputContent;
    }

    [Serializable]
    public class InputContent
    {
        public bool heroOneJump;
        public bool heroTwoJump;
    }

    [Serializable]
    public class FrameInput
    {
        public int frameId;
        public PlayerInput input;
    }
}