using System;
using Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Net.NetRoom
{
    public class MainMenu : MonoBehaviour, MMEventListener<NetInitRoomEvent>
    {
        [SerializeField] private GameObject mainMenu;

        [Header("Name")] [SerializeField] private NetRoomUI room;
        [SerializeField] private InputField nameInput;
        [SerializeField] private Button nameBtn;

        [Header("Menu")] [SerializeField] private Button createRoom;
        [SerializeField] private Button joinRoom;
        [SerializeField] private InputField joinAddress;
        [SerializeField] private InputField portInput;

        [SerializeField] private Button quitButton;


        private void Start()
        {
            createRoom.onClick.AddListener(OnClickCreateRoom);
            joinRoom.onClick.AddListener(OnClickJoinRoom);
            nameBtn.onClick.AddListener(OnClickSaveName);
            quitButton.onClick.AddListener(OnClickQuitBtn);

            portInput.text = "9999";
            joinAddress.text = NetManager.Instance.GetLocalIPAddress();

            this.MMEventStartListening();

            nameInput.text = UserManager.Instance.playerContext.name;
        }

        private void OnClickQuitBtn()
        {
            Application.Quit();
        }

        private void OnClickCreateRoom()
        {
            if (Int32.TryParse(portInput.text, out var port))
            {
                NetInitEvent.Trigger(NetType.Host, joinAddress.text, port);
            }
            else
            {
                Debug.LogWarning("Port is invalid");
            }
        }

        private void OnClickJoinRoom()
        {
            if (Int32.TryParse(portInput.text, out var port))
            {
                NetInitEvent.Trigger(NetType.Guest, joinAddress.text, port);
            }
            else
            {
                Debug.LogWarning("Port is invalid");
            }
        }

        private void OnClickSaveName()
        {
            UserManager.Instance.ChangePlayerName(nameInput.text);
        }

        public void OnMMEvent(NetInitRoomEvent e)
        {
            mainMenu.SetActive(false);
            room.gameObject.SetActive(true);
            room.InitNetworkType(e.roomContext);
        }
    }
}