using DiceHero.Framework;


namespace DiceHero
{

    public class EnemyTriggerState : GameState
    {
        public override void OnBegin()
        {
            RegisterEvent<EventAnimationFinish>((e) =>
            {
                ChangeState(new PlayerSelectEnemyDiceState());
            });

            GetUI<FightUI>("Fight_1").TriggerEnemyEffect();
        }
    }

}
