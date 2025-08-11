using ResourceManger;
using UnityEngine;
using UnityEngine.U2D;

namespace Battle.View
{
    public class BattleViewManager
    {
        private static string BattleViewPath = "Atlas/BattleView";
        private static string BackGroundPic = "BackGround";
        private static string BackGroundPrefab = "Prefabs/Object/BackGround";
        
        private SpriteAtlas battleView;
        private Vector3 backGroundPos = Vector3.zero;
        
        
        public void Init()
        {
            // 使用图集载入图片
            // battleView = Resources.Load<SpriteAtlas>(BattleViewPath);

            var background = ResourcesManager.Instance.LoadAndInstantiate(BackGroundPrefab);
            background.transform.localScale = 1.5f * Vector3.one;

            backGroundPos.y = 1.1f;
            backGroundPos.z = 10f;
            background.transform.position = backGroundPos;
        }
    }
}