using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityTimer;

namespace Dialog
{
    public class TipDialog : MonoBehaviour
    {
        [SerializeField] private Text resultText;

        public void Show(string text,float showDuration = 1f)
        {
            resultText.text = text;
            transform.DOScale(1, 0.5f);
            Timer.Register(showDuration, () => { Destroy(gameObject); });
        }
    }
}