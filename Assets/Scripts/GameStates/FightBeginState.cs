using DiceHero.Framework;


namespace DiceHero
{

    public class FightBeginState : GameState
    {
        public override void OnBegin()
        {
            GetUI("Fight_1").Show();

            ChangeState(new PlayerTurnBeginState());


        }
    }

}
