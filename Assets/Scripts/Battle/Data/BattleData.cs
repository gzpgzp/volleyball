using System.Collections.Generic;
using BEPUutilities;
using Hero;
using Manager;

namespace Battle
{
    public class BattlePlayerData
    {
        public PlayerContext info;
        public List<HeroData> heroes;
    }
    
    // 战场的所有数据
    public class BattleGameData
    {
        // 战斗人员数据
        public BattlePlayer me;
        public BattlePlayer other;
    }

    public class BattlePlayerFiled
    {
        public Vector3 heroOnePos;
        public Vector3 heroTwoPos;
    }

    public class BattleFiled
    {
        public BattlePlayerFiled playerOne;
        public BattlePlayerFiled playerTwo;
        public Vector3 midNetPos;
        public Vector3 leftWallPos;
        public Vector3 rightWallPos;
        public Vector3 leftGroundPos;
        public Vector3 rightGroundPos;
    }
}