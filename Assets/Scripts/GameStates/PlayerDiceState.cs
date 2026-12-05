using DiceHero.Framework;


namespace DiceHero
{

    public class PlayerDiceState : GameState
    {

        private void OnEventPlayerReRoll(EventPlayerReRoll e)
        {
            Player player = FightManager.Instance.fight.player;

            if (player.rerolltimes > 0)
            {
                player.rerolltimes--;
                ChangeState(new PlayerDiceState());
            }
        }

        private void OnEventPlayerDiceResult(EventPlayerDiceResult e)
        {
            Player player = FightManager.Instance.fight.player;
            player.diceResults.Clear();
            e.result.ForEach(i => player.diceResults.Add(i));
            player.chooseSum = e.sum;

            ChangeState(new PlayerTriggerState());
        }

        public override void OnBegin()
        {
            RegisterEvent<EventPlayerReRoll>(OnEventPlayerReRoll);
            RegisterEvent<EventPlayerDiceResult>(OnEventPlayerDiceResult);

            if(FightManager.Instance.fight.isPlayerTurn)
            {
                GetUI<PlayerDiceUI>("PlayerDice").ShowForPlayerDice();
            }
            else
            {
                GetUI<PlayerDiceUI>("PlayerDice").ShowForEnemyDice();
            }
            
        }

        public override void OnEnd()
        {
            GetUI("PlayerDice").Hide();
        }
    }

}
