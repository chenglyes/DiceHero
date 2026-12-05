using DiceHero.Framework;
using UnityEngine;


namespace DiceHero
{

    public class DiceHeroGame : GameFramework
    {

        protected override void Start()
        {
            base.Start();

            if (!DBManager.Instance.LoadDB())
            {
                Debug.Log("Failed to load game db!");
                return;
            }

            InitGameState(new LoginState());
        }

    }

}
