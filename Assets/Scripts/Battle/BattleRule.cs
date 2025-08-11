using System.Collections.Generic;

namespace Battle
{
    public struct BattleRuleContext
    {
        public Dictionary<string, int> playerScore;
        public int winScore;
    }

    public class BattleRule
    {
        public BattleRuleContext rule;

        public BattleRule(BattleRuleContext context)
        {
            rule = context;
        }

        public void PlayerGetGoal(string playerId)
        {
            if (rule.playerScore.TryGetValue(playerId, out var score))
            {
                rule.playerScore[playerId] = score + 1;
            }
        }

        public string CheckWinner()
        {
            foreach (var kv in rule.playerScore)
            {
                if (kv.Value >= rule.winScore)
                {
                    return kv.Key;
                }
            }

            return null;
        }

        public int GetPlayerScore(string playerId) => rule.playerScore[playerId];
    }
}