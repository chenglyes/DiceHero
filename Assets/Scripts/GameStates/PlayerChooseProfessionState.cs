using DiceHero.Framework;


namespace DiceHero
{

    public class PlayerChooseProfessionState : GameState
    {
        private void OnEventPlayerChooseProfession(EventPlayerChooseProfession e)
        {
            Player player = FightManager.Instance.fight.player;

            var professionDB = DBManager.Instance.GetProfession(e.professionId);
            player.health = professionDB.health;
            player.critical_probability = professionDB.critical_probability;
            player.critical_multiple = professionDB.critical_multiple;
            player.charge_times = professionDB.charge_times;
            player.add_attack = professionDB.add_attack;

            player.dices.Add(Dice.DefaultDice(6));
            player.dices.Add(Dice.DefaultDice(6));

            ChangeState(new FightBeginState());
        }

        public override void OnBegin()
        {
            RegisterEvent<EventPlayerChooseProfession>(OnEventPlayerChooseProfession);

            GetUI("JobChoose").Show();
        }

        public override void OnEnd()
        {
            CloseUI("JobChoose");
        }

    }

}
