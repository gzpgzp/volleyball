using System;
using Manager;
using Net;
using UnityEngine;

namespace DefaultNamespace
{
    public class ApplicationManager : MonoBehaviour
    {
        private void Awake()
        {
            Init();
            DontDestroyOnLoad(this);
        }

        private void Init()
        {
            ConfigManager.Instance.Init(); 
            UserManager.Instance.Init();
        }
    }
}