using System.Collections.Generic;


namespace DiceHero
{

    public struct EventEnterGame
    {
        public string playerName;
    }

    public struct EventQuitGame { }

    public struct EventPlayerChooseProfession
    {
        public int professionId;
    }

    public struct EventAnimationFinish { }

    public struct EventEnemyAnimationFinish { }

    public struct EventPlayerDiceResult
    {
        public List<int> result;
        public bool sum;
    }

    public struct EventPlayerReRoll { }

    public struct EventFinishBuyCard { }

}
