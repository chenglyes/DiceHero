using DiceHero.Framework;


namespace DiceHero
{

    public class PlayerBuyCardState : GameState
    {
        private void OnEventFinishBuyCard(EventFinishBuyCard entity)
        {
            ChangeState(new EnemyTurnBeginState());
        }

        public override void OnBegin()
        {
            RegisterEvent<EventFinishBuyCard>(OnEventFinishBuyCard);

            GetUI("Shop").Show();
        }

        public override void OnEnd()
        {
            GetUI("Shop").Hide();
        }

        public override void OnUpdate()
        {
            if(FightManager.Instance.fight.player.buytimes <= 0)
                ChangeState(new EnemyTurnBeginState());
        }

    }

}
