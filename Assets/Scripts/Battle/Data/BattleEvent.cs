using System;
using System.Collections.Generic;
using Net.FrameSync;
using Tools;
using UnityEngine.Serialization;

namespace Battle
{
    public struct InitBattlePreparationEvent
    {
        public PlayersSelectHero ctx;

        public InitBattlePreparationEvent(PlayersSelectHero ctx)
        {
            this.ctx = ctx;
        }

        static InitBattlePreparationEvent e;

        public static void Trigger(PlayersSelectHero ctx)
        {
            e.ctx = ctx;
            MMEventManager.TriggerEvent(e);
        }
    }

    [Serializable]
    public class BattleInitContext
    {
        public List<SelectHeroContext> playersHeroes;
    }

    // 战场初始化
    public struct BattleInitEvent
    {
        public BattleInitContext ctxs;

        public BattleInitEvent(BattleInitContext ctxs)
        {
            this.ctxs = ctxs;
        }

        static BattleInitEvent e;

        public static void Trigger(BattleInitContext ctx)
        {
            e.ctxs = ctx;
            MMEventManager.TriggerEvent(e);
        }
    }

    // 战场初始化
    public struct BattleStartLittleGameEvent
    {
        static BattleStartLittleGameEvent e;

        public static void Trigger()
        {
            MMEventManager.TriggerEvent(e);
        }
    }

    public struct BattleEndLittleGameEvent
    {
        public string loser;

        static BattleEndLittleGameEvent e;

        public static void Trigger(string loser)
        {
            e.loser = loser;
            MMEventManager.TriggerEvent(e);
        }
    }

    public struct BattleStateChangeQuest
    {
        public int frameCnt; // 需要多少帧去触发
        public MatchState state;
        
        private static BattleStateChangeQuest e;

        public static void Trigger(int frameCnt,MatchState state)
        {
            e.frameCnt = frameCnt;
            e.state = state;
            MMEventManager.TriggerEvent(e);
        }
    }

    public struct BattleStateChangeEvent
    {
        public MatchState state;

        private static BattleStateChangeEvent e;

        public static void Trigger(MatchState state)
        {
            e.state = state;
            MMEventManager.TriggerEvent(e);
        }
    }

    public struct BattleEndGameEvent
    {
        public string loser;

        static BattleEndGameEvent e;

        public static void Trigger(string loser)
        {
            e.loser = loser;
            MMEventManager.TriggerEvent(e);
        }
    }
}