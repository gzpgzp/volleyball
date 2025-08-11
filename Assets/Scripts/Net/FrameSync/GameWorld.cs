using System.Collections.Generic;
using System.Text;
using AE_BEPUPhysics_Addition;
using Battle;
using BEPUphysics;
using BEPUutilities;
using FixMath.NET;

namespace Net.FrameSync
{
    public class GameWorld
    {
        private BattleManager battleManager;
        private EntityManager entityManager;
        private Space space;
        private Fix64 stepTime = (1f / 30f).ToFix64();

        private List<string> frameLog = new List<string>();

        public void InitWorld(BattleInitContext ctx)
        {
            space = new Space();
            space.ForceUpdater.Gravity = new Vector3(0, (-9.8f).ToFix64(), 0);

            battleManager = new BattleManager();
            entityManager = new EntityManager(space);

            InitManager(ctx);
        }

        private void InitManager(BattleInitContext ctx)
        {
            battleManager.Init(ctx.playersHeroes);

            entityManager.Init(battleManager.GetBattlePlayers());
            foreach (var selectHeroContext in ctx.playersHeroes)
            {
                entityManager.InitPlayerHero(selectHeroContext.playerId, selectHeroContext.heroes[0],
                    selectHeroContext.heroes[1]); // todo: 后面再来调整
            }

            battleManager.InitAction(entityManager);
            battleManager.StartGame();
        }

        public void FrameUpdate(FrameData frameData)
        {
            var frame = frameData.frameId;
            var inputs = frameData.playerInputs;


            var inputLog = new StringBuilder();
            foreach (var input in inputs)
            {
                inputLog.Append(
                    $"playerId: {input.Key}, heroOneJump: {input.Value.heroOneJump}, heroTwoJump: {input.Value.heroTwoJump}");
            }

            var entityLog = new StringBuilder();
            foreach (var kv in entityManager.HeroEntities)
            {
                entityLog.Append($", entityId: {kv.Key}, position: {kv.Value.Pos}");
            }
            
            var ballLog = new StringBuilder();
            ballLog.Append($"ballPos:{battleManager.ballPos}");
            frameLog.Add($"FrameId: {frame}, {inputLog.ToString()},{ballLog}, {entityLog}");

            if (frameData.state != MatchState.None)
            {
                BattleStateChangeEvent.Trigger(frameData.state);
            }
            
            // 更新位置
            entityManager.ParseInput(inputs);
            
            space.Update(stepTime);
            entityManager.Update();
        }

        public List<string> GetFrameLog()
        {
            return frameLog;
        }
    }
}