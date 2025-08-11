using System;
using System.Collections.Generic;
using DefaultNamespace;
using Hero;
using Manager;
using Net;
using Newtonsoft.Json;
using ResourceManger;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Battle
{
    [Serializable]
    public class SelectHeroContext
    {
        public string playerId;
        public List<int> heroes;
    }

    [Serializable]
    public class PlayersSelectHero
    {
        public List<SelectHeroContext> playersHeroes;
    }

    public struct SelectHeroEvent
    {
        public SelectHeroContext ctx;

        public SelectHeroEvent(SelectHeroContext ctx)
        {
            this.ctx = ctx;
        }

        static SelectHeroEvent e;

        public static void Trigger(SelectHeroContext ctx)
        {
            e.ctx = ctx;
            MMEventManager.TriggerEvent(e);
        }
    }
    
    public class SelectHeroPage : MonoBehaviour
    {
        [SerializeField] private Transform cardsTr;
        [SerializeField] private Button startBtn;
        
        private List<int> selectedHero =new List<int>();
        private int selectHeroLimit;
        private Action onSelectHeroOver;
        
        private void Start()
        {
            startBtn.onClick.AddListener(OnStartButtonClick);
        }

        public void InitHeroCards(List<SelectHeroContext> heroDatas, int selectHeroLimit,Action onSelectHeroOver)
        {
            this.selectHeroLimit = selectHeroLimit;
            this.onSelectHeroOver = onSelectHeroOver;

            var selectableHero = new SelectHeroContext();
            foreach (var data in heroDatas)
            {
                if (data.playerId == UserManager.Instance.playerContext.id)
                {
                    selectableHero = data;
                    break;
                }
            }

            foreach (var heroId in selectableHero.heroes)
            {
                var card = ResourcesManager.Instance.LoadAndInstantiate(Prefabs.SelectHeroCard, cardsTr)
                    .GetComponent<SelectHeroCard>();
                var data = ConfigManager.Instance.GetHeroData(heroId);
                card.Init(data, OnCardSelected);
                
                if (GameDefine.IsDebug)
                {
                    OnCardSelected(heroId, true);   
                }
            }
        }

        private bool OnCardSelected(int id, bool isSelect)
        {
            if (isSelect)
            {
                if (selectedHero.Count >= selectHeroLimit)
                {
                    return false;
                }

                selectedHero.Add(id);
            }
            else
            {
                selectedHero.Remove(id);
            }

            return true;
        }

        private void OnStartButtonClick()
        {
            if (selectedHero.Count == selectHeroLimit)
            {
                var selectHeroCtx = new SelectHeroContext()
                {
                    playerId = UserManager.Instance.playerContext.id,
                    heroes = selectedHero,
                };
                
                NetManager.Instance.SendMsg(NetEventType.SelectHeroOver, JsonConvert.SerializeObject(selectHeroCtx));
                onSelectHeroOver?.Invoke();
                Destroy(gameObject);
            }
            else
            {
                DialogManager.Instance.ShowTips("选择的英雄不足");
                Debug.Log("选择的英雄不足");
            }
        }
    }
}