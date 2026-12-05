using DiceHero.Framework;
using UnityEngine.UI;


namespace DiceHero
{

    public class PlayerUI : UIBase
    {
        public Text UITextHealth;
        public Text UITextMoney;
        //public Text UITextReRollCount;

        public void UpdateUI(Player player)
        {
            UITextHealth.text = player.health.ToString();
            UITextMoney.text = player.money.ToString();
        }
    }

}
