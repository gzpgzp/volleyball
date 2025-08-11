using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Battle.UI
{
    public class BattleUI : MonoBehaviour
    {
        [SerializeField] private Text playerOneText;
        [SerializeField] private Text playerTwoText;

        public void Init()
        {
            playerOneText.text = "0";
            playerTwoText.text = "0";
        }

        public void UpdatePlayerOneScore(int score)
        {
            playerOneText.text = score.ToString();
        }

        public void UpdatePlayerTwoScore(int score)
        {
            playerTwoText.text = score.ToString();
        }
    }
}