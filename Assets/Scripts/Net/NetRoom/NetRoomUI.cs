using System;
using System.Collections.Generic;
using System.Resources;
using Battle;
using DefaultNamespace;
using Manager;
using Net;
using ResourceManger;
using Tools;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Net.NetRoom
{
    public class NetRoomUI : MonoBehaviour,
        MMEventListener<NetAddPlayerEvent>,
        MMEventListener<EnterBattleEvent>
    {
        [Header("Room")] [SerializeField] private Text addressText;
        [FormerlySerializedAs("playerOneText")] [SerializeField] private List<Text> playerText;
        [SerializeField] private Button startBtn;
        
        private void Start()
        {
            this.MMEventStartListening<NetAddPlayerEvent>();
            this.MMEventStartListening<EnterBattleEvent>();
            startBtn.onClick.AddListener(OnStartBtnClick);

            if (!NetManager.Instance.IsHost())
            {
                startBtn.gameObject.SetActive(false);
            }
        }

        private void OnStartBtnClick()
        {
            NetManager.Instance.EnterBattle();
        }

        public void InitNetworkType(NetRoomContext context)
        {
            addressText.text = context.roomId;
            UpdatePlayerList(context.players);
        }

        private void UpdatePlayerList(List<PlayerContext> players)
        {
            int i = 0;
            foreach (var value in players)
            {
                playerText[i].text = value.name  + "_" + value.id;
                i++;
            }
        }

        private void EnterBattle()
        {
            MySceneManager.Instance.LoadScene(GameDefine.BattleScene, () =>
            {
                ResourcesManager.Instance.LoadAndInstantiate(Prefabs.BattleStartUp).GetComponent<BattleStartUp>().Init();
            });
        }

        public void OnMMEvent(NetAddPlayerEvent e)
        {
            UpdatePlayerList(e.roomContext.players);
        }

        public void OnMMEvent(EnterBattleEvent e)
        {
            EnterBattle();
        }
    }
}