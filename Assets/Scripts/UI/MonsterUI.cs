using DiceHero.Framework;
using UnityEngine.UI;


namespace DiceHero
{

    public class MonsterUI : UIBase
    {
        public Text UITextAttack;
        public Text UITextHealth;


        public void UpdateUI(Monster monster)
        {
            UITextAttack.text = monster.attack.ToString();
            UITextHealth.text = monster.health.ToString();
        }

    }

}
