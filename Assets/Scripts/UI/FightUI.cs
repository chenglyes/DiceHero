using DiceHero.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace DiceHero
{

    public class FightUI : UIBase
    {
        public Text UITextRound;
        public Button UIButtonDice;
        public Button UIButtonShop;

        public EnemyUI UIEnemy;
        public PlayerUI UIPlayer;

        public List<PlayerSeatUI> PlayerSeatUIList;
        public List<EnemySeatUI> EnemySeatUIList;
        public List<MonsterUI> MonsterUIList;


        IEnumerator TriggerPlayerActiveCards()
        {
            Fight fight = FightManager.Instance.fight;
            Player player = fight.player;
            var diceResult = player.diceResults;

            Queue<int> triggerSeatQueue = FightManager.Instance.fight.player.triggerSeatQueue;
            

            if (player.chooseSum)
            {
                int sum = 0;

                for (int i = 0; i < player.dices.Count; i++)
                {
                    sum += player.dices[i].faces[diceResult[i]];
                }

                triggerSeatQueue.Enqueue(sum - 1);
            }
            else
            {
                for (int i = 0; i < player.dices.Count; i++)
                {
                    triggerSeatQueue.Enqueue(player.dices[i].faces[diceResult[i]] - 1);
                }
            }

            while (triggerSeatQueue.TryDequeue(out int seat))
            {
                PlayerSeatUIList[seat].ForwardCardUI.PlayTriggertAnimation();
                yield return new WaitForSeconds(1.0f);

                Card card = player.seats[seat].activeCard;
                CardDB cardDB = DBManager.Instance.GetCard(card.id);

                for (int i = 0; i < card.activeAbilities.Count; ++i)
                {
                    IAbility ability = card.activeAbilities[i];
                    AbilityDB abilityDB = cardDB.activeAbilities[i];
                    ability.Trigger(abilityDB, seat, fight);
                }

                yield return new WaitForSeconds(0.5f);
            }

            DispatchEvent(new EventAnimationFinish());
        }

        IEnumerator TriggerPlayerPassiveCards()
        {
            Fight fight = FightManager.Instance.fight;
            Player player = fight.player;
            Enemy enemy = fight.enemy;
            var diceResult = enemy.diceResults;

            Queue<int> triggerSeatQueue = FightManager.Instance.fight.player.triggerSeatQueue;
            if (player.chooseSum)
            {
                int sum = 0;

                for (int i = 0; i < enemy.dices.Count; i++)
                {
                    sum += enemy.dices[i].faces[diceResult[i]];
                }

                triggerSeatQueue.Enqueue(sum - 1);
            }
            else
            {
                for (int i = 0; i < player.dices.Count; i++)
                {
                    triggerSeatQueue.Enqueue(enemy.dices[i].faces[diceResult[i]] - 1);
                }
            }

            while (triggerSeatQueue.TryDequeue(out int seat))
            {
                Seat playerSeat = player.seats[seat];

                for (int i = 0; i < playerSeat.passiveCards.Count; i++)
                {
                    Card card = playerSeat.passiveCards[i];
                    CardDB cardDB = DBManager.Instance.GetCard(card.id);

                    PlayerSeatUIList[seat].BackwardCardUIList[i].PlayTriggertAnimation();
                    yield return new WaitForSeconds(1.0f);

                    for (int j = 0; j < card.activeAbilities.Count; ++j)
                    {
                        IAbility ability = card.activeAbilities[j];
                        AbilityDB abilityDB = cardDB.activeAbilities[j];
                        ability.Trigger(abilityDB, seat, fight);
                    }

                    yield return new WaitForSeconds(0.5f);
                }

            }

            DispatchEvent(new EventAnimationFinish());
        }

        IEnumerator EnemyTriggerCard()
        {
            Fight fight = FightManager.Instance.fight;
            Enemy enemy = fight.enemy;
            EnemyDB enemyDb = DBManager.Instance.GetEnemy(enemy.id);
            var diceResult = enemy.diceResults;

            int sum = 0;
            for (int i = 0; i < enemy.dices.Count; ++i)
            {
                sum += enemy.dices[i].faces[diceResult[i]];
            }

            Queue<int> triggerSeatQueue = new();
            triggerSeatQueue.Enqueue(sum - 1);

            while (triggerSeatQueue.TryDequeue(out int seat))
            {
                EnemySeatUIList[seat - 1].PlayTriggertAnimation();
                yield return new WaitForSeconds(1.0f);

                for (int i = 0; i < enemy.abilitiesList[seat - 1].Count; ++i)
                {
                    AbilityDB abilityDB = enemyDb.AbilityList[seat - 1].Abilities[i];
                    IAbility ability = DBManager.Instance.GetAbility(abilityDB.type);
                    ability.Trigger(abilityDB, seat - 1, fight);
                }

                yield return new WaitForSeconds(0.5f);
            }

            DispatchEvent(new EventAnimationFinish());
        }

        public void TriggerPlayerCards()
        {
            if (FightManager.Instance.fight.isPlayerTurn)
            {
                StartCoroutine(TriggerPlayerActiveCards());
            }
            else
            {
                StartCoroutine(TriggerPlayerPassiveCards());
            }
        }

        public void TriggerEnemyEffect()
        {
            if (!FightManager.Instance.fight.isPlayerTurn)
            {
                StartCoroutine(EnemyTriggerCard());
            }
        }

        private void Update()
        {
            Fight fight = FightManager.Instance.fight;
            
            UITextRound.text = fight.turnCount.ToString();

            UIEnemy.UpdateUI(fight.enemy);
            UIPlayer.UpdateUI(fight.player);

            for (int i = 0; i < PlayerSeatUIList.Count; ++i)
            {
                PlayerSeatUIList[i].UpdateUI(fight.player.seats[i]);
            }

            // var enemyDB = DBManager.Instance.GetEnemy(fight.enemy.id);
            // for (int i = 0; i < EnemySeatUIList.Count; ++i)
            // {
            //     string desc = "";
            //     for (int k = 0; k < enemyDB.AbilityList[i].Abilities.Count; ++k)
            //     {
            //         var db = enemyDB.AbilityList[i].Abilities[k];
            //         desc += DBManager.Instance.GetDescriptionFromAbilityDb(db);
            //         if (k < enemyDB.AbilityList[i].Abilities.Count - 1)
            //         {
            //             desc += "，";
            //         }
            //     }
            // 
            //     EnemySeatUIList[i].UITextAbilityDesc.text = desc;
            // }

            for (int i = 0; i < MonsterUIList.Count; ++i)
            {
                if (i < fight.enemy.monsters.Count)
                {
                    MonsterUIList[i].Show();
                    MonsterUIList[i].UpdateUI(fight.enemy.monsters[i]);
                }
                else
                {
                    MonsterUIList[i].Hide();
                }
            }
        }


        public override void OnCreate()
        {
            UIButtonShop.onClick.AddListener(() =>
            {
                if(GameFramework.Instance.IsState<PlayerBuyCardState>())
                    GetUI<ShopUI>("Shop").Show();
            });

            UIButtonDice.onClick.AddListener(() =>
            {
                if(GameFramework.Instance.IsState<PlayerDiceState>() ||
                   GameFramework.Instance.IsState<PlayerSelectEnemyDiceState>())
                    GetUI<PlayerDiceUI>("PlayerDice").Show();
            });
        }
    }

}
