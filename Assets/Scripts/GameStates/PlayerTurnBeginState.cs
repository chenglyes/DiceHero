using DiceHero.Framework;


namespace DiceHero
{

    public class PlayerTurnBeginState : GameState
    {

        public override void OnBegin()
        {
            RegisterEvent<EventAnimationFinish>((e) =>
            {
                GetUI("TurnChangeTip").Hide();

                ChangeState(new PlayerDiceState());
            });

            FightManager.Instance.BeginPlayerTurn();

            GetUI("TurnChangeTip").Show();
        }

    }

}
