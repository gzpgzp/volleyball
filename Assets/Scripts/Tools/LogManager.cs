using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
    public class LogManager : MonoBehaviour
    {
        [SerializeField] private Button switchBtn;
        [SerializeField] private Text logText;
        [SerializeField] private ScrollRect scrollRect;
        private Queue<string> logs = new Queue<string>();
        private const int maxLines = 100;
        
        private void Start()
        {
            Application.logMessageReceived += HandleLog;
            scrollRect.gameObject.SetActive(false);
            switchBtn.onClick.AddListener(SwitchBtnClicked);
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= HandleLog;
        }

        private void HandleLog(string logString, string stackTrace, LogType type)
        {
            string message = $"[{type}] {logString}";
            logs.Enqueue(message);

            if (logs.Count > maxLines)
                logs.Dequeue();

            logText.text = string.Join("\n", logs);
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 0; // 滚动到底部
        }

        private void SwitchBtnClicked()
        {
            scrollRect.gameObject.SetActive(!scrollRect.gameObject.activeSelf);
        }
    }
}