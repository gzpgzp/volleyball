namespace DefaultNamespace
{
    public class GameDefine
    {
        public const bool IsDebug = false; // TODO: 改成不用手动修改的
        
        public const string StartScene = "Start";
        public const string BattleScene = "Battle";
    }

    public class SpritePath
    {
        public const string BasePath = "Sprites/";
        public const string BattleCardBack = "BattleCaardBack";
        public const string HeroCardBack = "HeroCardBack";
    }

    public class Prefabs
    {
        private const string PrePath = "Prefabs/";
        public const string BattleStartUp = PrePath + "BattleStartUp";
        public const string SelectHeroPage = PrePath + "SelectHeroPage";
        public const string SelectHeroCard = PrePath + "SelectHeroCard";
        
        private const string TrueSyncPath = PrePath + "TrueSync/";
        public const string Simulator = TrueSyncPath + "Simulator";
        public const string TrueSyncManager = TrueSyncPath + "TrueSyncManager";
        public const string Circle2D = TrueSyncPath + "Circle2D";
        public const string Square2D = TrueSyncPath + "Square2D";
        
        public const string HeroPath = PrePath + "Hero/Hero_";
        public const string ObjectPath = PrePath + "Object/";
        public const string Wall = ObjectPath + "Wall";
        public const string MidNet = ObjectPath + "MidNet";
        public const string Ground = ObjectPath + "Ground";
        public const string Ball = ObjectPath + "Ball";
    }

    public class Dialogs
    {
        private const string PrePath = "Prefabs/Dialogs/";
        public const string EndingDialog = PrePath + "EndingDialog";
        public const string TipsDialog = PrePath + "TipsDialog";
        public const string BattleUI = PrePath + "BattleUI";
    }
}