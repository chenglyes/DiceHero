using DiceHero.Framework;


namespace DiceHero
{

    public class EnemyTurnBeginState : GameState
    {

        public override void OnBegin()
        {
            RegisterEvent<EventAnimationFinish>((e) =>
            {
                GetUI("TurnChangeTip").Hide();

                ChangeState(new EnemyDiceState());
            });

            FightManager.Instance.BeginEnemyTurn();

            GetUI("TurnChangeTip").Show();
        }
    }

}
