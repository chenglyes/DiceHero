using DiceHero.Framework;
using System;
using System.Collections.Generic;
using UnityEngine.UI;


namespace DiceHero
{

    public class ShopUI : UIBase
    {
        public Text UITextMoney;
        public Button UIButtonClose;

        public Button UIButtonRefresh1;
        public Button UIButtonRefresh2;
        public Button UIButtonRefresh3;

        public List<CardUI> CardUIList1;
        public List<CardUI> CardUIList2;
        public List<CardUI> CardUIList3;

        // public List<List<PassiveCardUI>> PassivceCardUIList;

        public override void OnCreate()
        {
            UIButtonClose.onClick.AddListener(Hide);

            UIButtonRefresh1.onClick.AddListener(() =>
            {
                if(FightManager.Instance.fight.player.money > 1)
                {
                    FightManager.Instance.fight.shop.RefreshCardList(0);
                    FightManager.Instance.fight.player.money--;
                }

            });

            UIButtonRefresh2.onClick.AddListener(() =>
            {
                if (FightManager.Instance.fight.player.money > 1)
                {
                    FightManager.Instance.fight.shop.RefreshCardList(1);
                    FightManager.Instance.fight.player.money--;
                }
            });

            UIButtonRefresh3.onClick.AddListener(() =>
            {
                if (FightManager.Instance.fight.player.money > 1)
                {
                    FightManager.Instance.fight.shop.RefreshCardList(2);
                    FightManager.Instance.fight.player.money--;
                }
            });

        }

        private void Update()
        {
            Fight fight = FightManager.Instance.fight;
            
            UITextMoney.text = fight.player.money.ToString();

            UpdateCard(fight.shop);
        }

       private void UpdateCard(Shop shop)
        {
            for(int i = 0; i < shop.cardsOnSell[0].Count;i++)
            {
                CardUIList1[i].UpdateUI(shop.cardsOnSell[0][i], i);
            }
            for(int i = shop.cardsOnSell[0].Count; i<3;i++)
            {
                CardUIList1[i].Hide();
            }
            for (int i = 0; i < shop.cardsOnSell[1].Count; i++)
            {
                CardUIList2[i].UpdateUI(shop.cardsOnSell[1][i], i);
            }
            for (int i = shop.cardsOnSell[1].Count; i < 3; i++)
            {
                CardUIList2[i].Hide();
            }
            for (int i = 0; i < shop.cardsOnSell[2].Count; i++)
            {
                CardUIList3[i].UpdateUI(shop.cardsOnSell[2][i], i);
            }
            for (int i = shop.cardsOnSell[2].Count; i < 3; i++)
            {
                CardUIList3[i].Hide();
            }
        }
    }
}