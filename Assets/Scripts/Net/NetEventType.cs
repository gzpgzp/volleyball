namespace Net
{
    public enum NetEventType
    {
        FrameSync = 0, // 帧同步
        InitRoom = 1,
        AddRoom = 2,
        EnterBattle = 3,// 开始游戏，进入战斗状态
        
        InitBattlePreparation = 10,
        SelectHeroOver = 11,
        InitBattle = 12,
        
        UserInput = 20,
        StartLittleGame = 21,
        EndLittleGame = 22,
        EndGame = 23,
    }
}