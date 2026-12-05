using DiceHero.Framework;


namespace DiceHero
{

    public class PlayerTriggerState : GameState
    {

        public override void OnBegin()
        {
            RegisterEvent<EventAnimationFinish>((e) =>
            {
                if(FightManager.Instance.fight.isPlayerTurn)
                    ChangeState(new PlayerBuyCardState());
                else
                    ChangeState(new PlayerTurnBeginState());
            });

            GetUI<FightUI>("Fight_1").TriggerPlayerCards();
        }

    }

}
