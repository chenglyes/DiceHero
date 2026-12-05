using DG.Tweening;
using DiceHero.Framework;
using UnityEngine;
using UnityEngine.UI;


namespace DiceHero
{

    public class EnemySeatUI : UIBase
    {
        public Text UITextAbilityDesc;
        public GameObject UIObjectHighlight;


        public void PlayTriggertAnimation()
        {
            transform.DOShakeRotation(1.0f, 20);
        }
    }

}
