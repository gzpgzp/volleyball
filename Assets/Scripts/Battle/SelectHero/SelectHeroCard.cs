using System;
using Hero;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Battle
{
    // TODO: 好像多余了，可以通过不同的selectaction来执行不同场合的适用
    public class SelectHeroCard : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private HeroCard heroCard;
        [SerializeField] private GameObject selectBg;

        private bool isSelected;
        private Func<int, bool, bool> selectAction;
        private HeroData heroData;

        public void Init(HeroData heroData, Func<int, bool, bool> selectAction)
        {
            isSelected = false;
            this.heroData = heroData;
            this.selectAction = selectAction;
            heroCard.Init(heroData);
        }

        private void OnClickCard()
        {
            bool isSelect = selectAction.Invoke(heroData.id, !isSelected);
            if (isSelect)
            {
                selectBg.SetActive(!isSelected);
                isSelected = !isSelected;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnClickCard();
        }
    }
}