using System;
using Battle;
using ResourceManger;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hero
{
    public class HeroCard : MonoBehaviour
    {
        [SerializeField] private Image heroImage;
        [SerializeField] private Text nameText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private GameObject selectAbleBg;
        [SerializeField] private GameObject mask;

        public int HeroID
        {
            get => data.id;
        }

        private HeroData data;
        private Action<int> clickAction;
        private bool isMyHero = false;

        public void Init(HeroData data, bool isMe)
        {
            data.isAlive = true;
            data.isHide = true;
            Init(data);
            mask.SetActive(!isMe);
            isMyHero = isMe;
        }

        public void Init(HeroData data)
        {
            this.data = data;
            heroImage.sprite = ResourcesManager.Instance.Load<Sprite>($"Sprites/Hero/{data.name}");
            nameText.text = data.name == "" ? $"card_{data.id}" : data.name;
            descriptionText.text = data.description;
        }

        public void Show()
        {
            // todo 展示翻牌动作
            mask.SetActive(false);
        }

        private void OnClickHero()
        {
            clickAction?.Invoke(data.id);
        }
    }
}