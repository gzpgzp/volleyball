using System.Collections.Generic;
using DefaultNamespace;
using Dialog;
using Manager;
using Net;
using Net.FrameSync;
using ResourceManger;
using Tools;
using UnityEngine;
using CameraType = Manager.CameraType;

namespace Battle
{
    public class BattleStartUp : MonoBehaviour,
        MMEventListener<InitBattlePreparationEvent>,
        MMEventListener<BattleInitEvent>
    {
        [SerializeField] private Canvas uiCanvas;
        private BattleNetController battleNetController;
        private TipDialog tipdialog;

        private bool isSelectHeroStats;

        private void Awake()
        {
            uiCanvas.worldCamera = CameraManager.Instance.GetCamera(CameraType.UI);
        }

        public void Init() // todo: 后续传入游戏模式数据以初始化
        {
            this.MMEventStartListening<InitBattlePreparationEvent>();
            this.MMEventStartListening<BattleInitEvent>();

            InitManager();
            // 加载中，分配英雄
        }

        private void ShowSelectHeroPage(PlayersSelectHero ctx)
        {
            isSelectHeroStats = true;
            var selectHeroPage = ResourcesManager.Instance
                .LoadAndInstantiate(Prefabs.SelectHeroPage, uiCanvas.transform)
                .GetComponent<SelectHeroPage>();
            selectHeroPage.InitHeroCards(ctx.playersHeroes, 2, ShowWaitingPage); // todo: 后续修改限制数量写死问题
        }

        private void ShowWaitingPage()
        {
            if (isSelectHeroStats)
            {
                tipdialog = ResourcesManager.Instance.LoadAndInstantiate(Dialogs.TipsDialog).GetComponent<TipDialog>();
                tipdialog.Show("等待对方选择角色...", -1);
            }

            isSelectHeroStats = false;
        }

        private void InitManager()
        {
            battleNetController = new BattleNetController();
            battleNetController.InitPlayer(NetManager.Instance.GetRoomPlayerIds());
        }

        // 初始化战斗场地
        private void InitBattleFiled(BattleInitContext ctx)
        {
            var simulator = ResourcesManager.Instance.LoadAndInstantiate(Prefabs.Simulator).GetComponent<Simulator>();
            simulator.Init(ctx);
        }

        public void OnMMEvent(InitBattlePreparationEvent e)
        {
            ShowSelectHeroPage(e.ctx);
        }

        public void OnMMEvent(BattleInitEvent e)
        {
            if (!isSelectHeroStats && tipdialog != null)
            {
                Destroy(tipdialog.gameObject);
            }
            else
            {
                isSelectHeroStats = false;
            }

            InitBattleFiled(e.ctxs);
        }
    }
}