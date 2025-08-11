using System;
using System.Collections.Generic;
using Manager;

namespace Net.NetRoom
{
    [Serializable]
    public class NetRoomContext
    {
        public string roomId;
        public string roomName;
        public List<PlayerContext> players;
    }
}