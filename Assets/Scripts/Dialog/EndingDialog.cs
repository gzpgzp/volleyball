using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Dialog
{
    public class EndingDialog : MonoBehaviour
    {
        [SerializeField] private Clickable clickable;
        [SerializeField] private Text showText;
        
        public void Show(string text)
        {
            showText.text = text;
            clickable.InitClickAction(QuitGame);
        }

        private void QuitGame()
        {
            MySceneManager.Instance.LoadScene(GameDefine.StartScene);
        }
    }
}
