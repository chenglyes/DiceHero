using DiceHero.Framework;
using System.Collections.Generic;


namespace DiceHero
{

    public class EnemyDiceState : GameState
    {
        public override void OnBegin()
        {
            Fight fight = FightManager.Instance.fight;
            List<Dice> dices = fight.enemy.dices;

            int faceindex1 = UnityEngine.Random.Range(0, dices[0].faces.Count);
            int faceindex2 = UnityEngine.Random.Range(0, dices[1].faces.Count);

            fight.enemy.diceResults.Clear();
            fight.enemy.diceResults.Add(faceindex1);
            fight.enemy.diceResults.Add(faceindex2);

            ChangeState(new EnemyTriggerState());
        }
    }

}
