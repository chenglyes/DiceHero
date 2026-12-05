using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace DiceHero
{

    public class PlayerSeatUI : MonoBehaviour
    {
        public Text UITextTag;
        public CardUI ForwardCardUI;
        public List<CardUI> BackwardCardUIList;

        public void UpdateUI(Seat seat)
        {
            UITextTag.text = (seat.tag + 1).ToString();

            if (seat.activeCard == null)
            {
                ForwardCardUI.Hide();
            }
            else
            {
                ForwardCardUI.Show();
                ForwardCardUI.UpdateUI(seat.activeCard);
            }

            for (int i = 0; i < BackwardCardUIList.Count; i++)
            {
                if (i < seat.passiveCards.Count)
                {
                    BackwardCardUIList[i].Show();
                    BackwardCardUIList[i].UpdateUI(seat.passiveCards[i]);
                }
                else
                {
                    BackwardCardUIList[i].Hide();
                }
            }
        }
    }

}
