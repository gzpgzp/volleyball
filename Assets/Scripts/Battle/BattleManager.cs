using System;
using System.Collections.Generic;
using System.Linq;
using AE_BEPUPhysics_Addition;
using Battle.Entity;
using Battle.UI;
using Battle.View;
using DefaultNamespace;
using Hero;
using Manager;
using Net;
using Net.FrameSync;
using ResourceManger;
using Tools;
using UnityEngine;
using UnityPhysics.MyEntities;
using UnityTimer;
using Timer = UnityTimer.Timer;
using Vector3 = BEPUutilities.Vector3;

namespace Battle
{
    public class BattleManager : MMEventListener<BattleStartLittleGameEvent>, MMEventListener<BattleEndLittleGameEvent>,
        MMEventListener<BattleStateChangeEvent>
    {
        private BattleGameData battleGameData;

        private Dictionary<string, BattlePlayer> players = new Dictionary<string, BattlePlayer>();
        private BattleFiled battleFiled;
        private EntityManager entityManager;
        private BattleViewManager battleViewManager;

        private BattleUI battleUI;

        private BattlePlayer playerOne;
        private BattlePlayer playerTwo;
        private Ball ball;
        private BattleRule rule;

        public Dictionary<string, BattlePlayer> GetBattlePlayers() => players;
        private Vector3 ballRebirthPos;

        public Vector3 ballPos
        {
            get
            {
                if (ball == null)
                {
                    return Vector3.Zero;
                }

                return ball.pos;
            }
        }

        // 初始化战场数据
        public void Init(List<SelectHeroContext> initCtx)
        {
            this.MMEventStartListening<BattleStartLittleGameEvent>();
            this.MMEventStartListening<BattleEndLittleGameEvent>();
            this.MMEventStartListening<BattleStateChangeEvent>();

            battleGameData = new BattleGameData();
            foreach (var selectHeroContext in initCtx)
            {
                players.Add(selectHeroContext.playerId, GetPlayer(selectHeroContext));
            }

            var playerList = GetBattlePlayers().Values.ToList();
            playerOne = playerList[0];
            playerTwo = playerList[1];

            rule = new BattleRule(new BattleRuleContext()
            {
                playerScore = new Dictionary<string, int>()
                {
                    { playerOne.PlayerId, 0 },
                    { playerTwo.PlayerId, 0 }
                },
                winScore = 8,
            });
            InitBattleFiledData();
            battleViewManager = new BattleViewManager();
            battleViewManager.Init();
        }

        private void InitBattleFiledData()
        {
            var leftPlayerFiled = new BattlePlayerFiled()
            {
                heroOnePos = new Vector3(-2.5f, -2f, 0f),
                heroTwoPos = new Vector3(-5.5f, -2f, 0f)
            };
            var rightPlayerFiled = new BattlePlayerFiled()
            {
                heroOnePos = new Vector3(2.5f, -2f, 0f),
                heroTwoPos = new Vector3(5.5f, -2f, 0f)
            };
            battleFiled = new BattleFiled();
            battleFiled.playerOne = leftPlayerFiled;
            battleFiled.playerTwo = rightPlayerFiled;
            battleFiled.leftWallPos = new Vector3(-10f, 0, 0);
            battleFiled.rightWallPos = new Vector3(10f, 0, 0);
            battleFiled.midNetPos = new Vector3(0, -3f, 0);
            battleFiled.leftGroundPos = new Vector3(-5f, -6f, -0);
            battleFiled.rightGroundPos = new Vector3(5f, -6f, 0);

            SetBallPos(leftPlayerFiled.heroOnePos);
        }

        public void InitAction(EntityManager entityManager)
        {
            this.entityManager = entityManager;
        }

        private BattlePlayer GetPlayer(SelectHeroContext ctx)
        {
            var playerData = new BattlePlayerData();
            playerData.info = NetManager.Instance.GetPlayerContext(ctx.playerId);
            playerData.heroes = new List<HeroData>();

            foreach (var heroId in ctx.heroes)
            {
                playerData.heroes.Add(ConfigManager.Instance.GetHeroData(heroId));
            }

            return new BattlePlayer(playerData);
        }

        private void ResetPlayerPos()
        {
            players[playerOne.PlayerId].InitHero(battleFiled.playerOne,true);
            players[playerTwo.PlayerId].InitHero(battleFiled.playerTwo,false);
        }

        public void StartGame()
        {
            InitBattleFiled(playerOne.PlayerId, playerTwo.PlayerId);
            InitBattleUI();

            BattleStateChangeQuest.Trigger(1, MatchState.SetStart);
        }

        private void InitBattleFiled(string playerOneId, string playerTwoId)
        {
            ResetPlayerPos();

            entityManager.CreateEntity<BoxEntity>(new BoxContext() { prefabPath = Prefabs.Wall, isStatic = true , bounceForce = 1f.ToFix64()})
                .SetPos(battleFiled.leftWallPos);
            entityManager.CreateEntity<BoxEntity>(new BoxContext() { prefabPath = Prefabs.Wall, isStatic = true , bounceForce = 1f.ToFix64()})
                .SetPos(battleFiled.rightWallPos);
            entityManager.CreateEntity<BoxEntity>(new BoxContext() { prefabPath = Prefabs.MidNet, isStatic = true , bounceForce = 1f.ToFix64()})
                .SetPos(battleFiled.midNetPos);

            entityManager.CreateEntity<Ground>(new GroundContext()
                    { prefabPath = Prefabs.Ground, ownerId = playerOneId, isStatic = true , bounceForce = 1f.ToFix64()})
                .SetPos(battleFiled.leftGroundPos);

            entityManager.CreateEntity<Ground>(new GroundContext()
                    { prefabPath = Prefabs.Ground, ownerId = playerTwoId, isStatic = true , bounceForce = 1f.ToFix64()})
                .SetPos(battleFiled.rightGroundPos);
        }

        private void InitBattleUI()
        {
            battleUI = ResourcesManager.Instance.LoadAndInstantiate(Dialogs.BattleUI, DialogManager.Instance.DialogTr)
                .GetComponent<BattleUI>();
            battleUI.Init();
        }

        private void StartLittleGame()
        {
            BattleStateChangeQuest.Trigger(10, MatchState.BallRebirth);
        }

        private void InitBall()
        {
            ball = entityManager.CreateEntity<VolleyBall>(new BallContext()
            {
                prefabPath = Prefabs.Ball,
                mass = 1f.ToFix64(),
                bounceForce = 1f.ToFix64(),
            });

            ball.SetActive(true);
            ball.SetPos(ballRebirthPos);
        }

        public void EndLittleGame(string loser)
        {
            ResetPlayerPos();
            entityManager.DestroyEntity(ball);

            if (playerOne.PlayerId == loser)
            {
                rule.PlayerGetGoal(playerTwo.PlayerId);
                battleUI.UpdatePlayerTwoScore(rule.GetPlayerScore(playerTwo.PlayerId));
                SetBallPos(battleFiled.playerTwo.heroOnePos);
            }
            else
            {
                rule.PlayerGetGoal(playerOne.PlayerId);
                battleUI.UpdatePlayerOneScore(rule.GetPlayerScore(playerOne.PlayerId));
                SetBallPos(battleFiled.playerOne.heroOnePos);
            }

            CheckBattleOver();
        }

        public void EndGame(string loser)
        {
            if (UserManager.Instance.IsUser(loser))
            {
            }
        }

        private void SetBallPos(Vector3 pos)
        {
            ballRebirthPos = pos;
            ballRebirthPos.Y += 6;
            Debug.Log($"ball pos is {pos}");
        }

        private void CheckBattleOver()
        {
            var winner = rule.CheckWinner();
            if (winner == null)
            {
                BattleStateChangeQuest.Trigger(1, MatchState.SetStart);
            }
            else
            {
                EndGame(winner);
            }
        }

        private void SwitchBattleState(MatchState state)
        {
            switch (state)
            {
                case MatchState.MatchStart:
                    break;
                case MatchState.MatchEnd:
                    break;
                case MatchState.SetStart:
                    StartLittleGame();
                    break;
                case MatchState.BallRebirth:
                    InitBall();
                    break;
            }
        }

        public void OnMMEvent(BattleStartLittleGameEvent e)
        {
            StartLittleGame();
        }

        public void OnMMEvent(BattleEndLittleGameEvent e)
        {
            EndLittleGame(e.loser);
        }

        public void OnMMEvent(BattleStateChangeEvent e)
        {
            SwitchBattleState(e.state);
        }
    }
}