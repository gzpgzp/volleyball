using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using Hero;
using Net;
using Newtonsoft.Json;
using Tools;
using UnityEngine;
using UnityTimer;

namespace Battle
{
    public class BattleNetController :
        MMEventListener<SelectHeroEvent>
    {
        private Dictionary<string, List<HeroData>> playerHeroes = new Dictionary<string, List<HeroData>>();

        public void InitPlayer(List<string> playerIds)
        {
            this.MMEventStartListening<SelectHeroEvent>();

            var ctx = new PlayersSelectHero()
            {
                playersHeroes = new List<SelectHeroContext>()
            };
            foreach (var id in playerIds)
            {
                playerHeroes[id] = null;
                ctx.playersHeroes.Add(new SelectHeroContext()
                {
                    playerId = id,
                    heroes = ConfigManager.Instance.GetRandomHeroesId(4) // todo: 不要使用魔数
                });
            }

            if (NetManager.Instance.IsHost())
            {
                NetManager.Instance.SendMsg( NetEventType.InitBattlePreparation,JsonConvert.SerializeObject(ctx));
            }
        }

        #region 选择英雄

        private void OnPlayerSelected(SelectHeroContext ctx)
        {
            playerHeroes[ctx.playerId] = ctx.heroes.Select(hero => ConfigManager.Instance.GetHeroData(hero)).ToList();
            if (!CheckPlayerStatus()) return;

            var playerSelectedHeroes = new PlayersSelectHero() { playersHeroes = new List<SelectHeroContext>() };

            foreach (var kv in playerHeroes)
            {
                playerSelectedHeroes.playersHeroes.Add(new SelectHeroContext()
                    { playerId = kv.Key, heroes = kv.Value.Select(hero => hero.id).ToList() });
            }

            NetManager.Instance.SendMsg(NetEventType.InitBattle, JsonConvert.SerializeObject(playerSelectedHeroes));
        }

        private bool CheckPlayerStatus()
        {
            foreach (var kv in playerHeroes)
            {
                if (kv.Value == null)
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        public void OnMMEvent(SelectHeroEvent e)
        {
            OnPlayerSelected(e.ctx);
        }
    }
}