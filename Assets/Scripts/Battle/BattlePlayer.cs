using Battle.Entity;
using Battle.Hero;
using Net.FrameSync;

namespace Battle
{
    public class BattlePlayer
    {
        private BattlePlayerData data;
        private HeroEntity heroOne;
        private HeroEntity heroTwo;
        public string PlayerId => data.info.id;
        
        public BattlePlayer(BattlePlayerData battlePlayerInitData)
        {
            data = battlePlayerInitData;
        }

        public void AddHero(HeroEntity heroOne, HeroEntity heroTwo)
        {
            this.heroOne = heroOne;
            this.heroTwo = heroTwo;
        }

        public void InitHero(BattlePlayerFiled filed, bool needTurn)
        {
            heroOne.SetPos(filed.heroOnePos);
            heroOne.SetTurn(needTurn);
            heroTwo.SetPos(filed.heroTwoPos);
            heroTwo.SetTurn(needTurn);
        }

        public void GetInput()
        {
            
        }

        public void Action(InputContent content)
        {
            if (content.heroOneJump)
            {
                heroOne.Jump();
            }

            if (content.heroTwoJump)
            {
                heroTwo.Jump();
            }
        }
    }
}