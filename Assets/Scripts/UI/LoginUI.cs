using UnityEngine.UI;

namespace DiceHero.Framework
{
    public class LoginUI : UIBase
    {
        public Button UIButtonEnter;
        public Button UIButtonQuit;

        public override void OnCreate()
        {
            UIButtonEnter.onClick.AddListener(() =>
            {
                DispatchEvent(new EventEnterGame { playerName = "Dice Hero" });
            });

            UIButtonQuit.onClick.AddListener(() =>
            {
                DispatchEvent(new EventQuitGame());
            });
        }

    }

}
