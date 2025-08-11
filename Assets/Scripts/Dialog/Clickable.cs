using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Dialog
{
    [RequireComponent(typeof(Image))]
    public class Clickable : MonoBehaviour ,IPointerDownHandler
    {
        private Action onClick;

        public void InitClickAction(Action onClick)
        {
            this.onClick = onClick;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            onClick?.Invoke();
        }
    }
}