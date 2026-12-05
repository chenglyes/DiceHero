using DiceHero.Framework;


namespace DiceHero
{

    public class PlayerSelectEnemyDiceState : GameState
    {

        public override void OnBegin()
        {
            RegisterEvent<EventPlayerDiceResult>((e) =>
            {
                Fight fight = FightManager.Instance.fight;
                Player player = fight.player;
                Enemy enemy = fight.enemy;

                enemy.diceResults.Clear();
                e.result.ForEach(i => enemy.diceResults.Add(i));
                player.chooseSum = e.sum;

                ChangeState(new PlayerTriggerState());
            });

            GetUI<PlayerDiceUI>("PlayerDice").ShowForEnemyDice();
        }

        public override void OnEnd()
        {
            GetUI("PlayerDice").Hide();
        }

    }

}
