using Dialog;
using ResourceManger;
using Tools;
using UnityEngine;

namespace DefaultNamespace
{
    public class DialogManager : MMSingleton<DialogManager>
    {
        [SerializeField] private Transform dialogTr;
        
        public Transform DialogTr => dialogTr;
        public void ShowTips(string tips,float showDuration = 1f)
        {
            var dialog = ResourcesManager.Instance.LoadAndInstantiate(Dialogs.TipsDialog,dialogTr).GetComponent<TipDialog>();
            dialog.Show(tips,showDuration);
        }

        public void ShowEndingDialog(string endingTxt)
        {
            var dialog = ResourcesManager.Instance.LoadAndInstantiate(Dialogs.EndingDialog,dialogTr).GetComponent<EndingDialog>();
            dialog.Show(endingTxt);
        }
    }
}