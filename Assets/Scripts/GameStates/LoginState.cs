using DiceHero.Framework;


namespace DiceHero
{

    public class LoginState : GameState
    {
        private void OnEventEnterGame(EventEnterGame entity)
        {
            FightManager.Instance.InitFight();
            FightManager.Instance.fight.player.name = entity.playerName;

            ChangeState(new PlayerChooseProfessionState());
        }

        private void OnEventQuitGame(EventQuitGame entity)
        {
            ChangeState(new QuitGameState());
        }

        public override void OnBegin()
        {
            RegisterEvent<EventEnterGame>(OnEventEnterGame);
            RegisterEvent<EventQuitGame>(OnEventQuitGame);

            GetUI("Login").Show();
        }

        public override void OnEnd()
        {
            CloseUI("Login");
        }

    }

}
