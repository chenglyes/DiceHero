using DiceHero.Framework;
using System.Collections.Generic;
using UnityEngine;


namespace DiceHero
{

    public class FightManager : Singleton<FightManager>
    {
        public Fight fight = null;

        public void InitFight()
        {
            fight = new Fight();

            InitShop();
            InitPlayer();
            InitEnemy();
        }

        public void BeginPlayerTurn()
        {
            fight.turnCount++;
            fight.isPlayerTurn = true;

            fight.player.buytimes = 1;

            for(int i = 0; i < 3 ; i++)
            {
                fight.shop.RefreshCardList(i);
            }
        }

        public void BeginEnemyTurn()
        {
            fight.isPlayerTurn = false;
        }


        public void BuyCard(int rarity, int index)
        {
            Card buycard = fight.shop.cardsOnSell[rarity][index];
            fight.shop.cardsOnSell[rarity].Remove(buycard);
            fight.player.AddCard(buycard);
            fight.player.money -= buycard.price;
            fight.player.buytimes--;
        }

        private Card CreateCardFromDB(CardDB cardDB)
        {
            Card card = new();
            card.id = cardDB.id;
            card.price = cardDB.price;

            foreach (var abilityDB in cardDB.activeAbilities)
            {
                var ability = DBManager.Instance.GetAbility(abilityDB.type);
                card.activeAbilities.Add(ability);
            }

            foreach (var abilityDB in cardDB.passiveAbilities)
            {
                var ability = DBManager.Instance.GetAbility(abilityDB.type);
                card.passiveAbilities.Add(ability);
            }

            return card;
        }

        private Enemy CreateEnemyFromDB(EnemyDB enemyDB)
        {
            Enemy enemy = new();
            enemy.id = enemyDB.id;
            enemy.health = enemyDB.blood;
            enemy.maxhealth = enemyDB.blood;
            enemy.multiple = 1;
            enemy.monster_level = 1;

            foreach (Ability ability in enemyDB.AbilityList)
            {
                List<IAbility> temp = new();
                foreach (var abilityDB in ability.Abilities)
                {
                    temp.Add(DBManager.Instance.GetAbility(abilityDB.type));
                }
                enemy.abilitiesList.Add(temp);
            }


            return enemy;
        }

        private Player CreatePlayerFromDB(ProfessionDB professionDB)
        {
            Player player = new();
            player.health = professionDB.health;
            player.add_attack = professionDB.add_attack;
            player.charge_times = professionDB.charge_times;
            player.critical_probability = professionDB.critical_probability;
            player.critical_multiple = professionDB.critical_multiple;

            return player;
        }

        private void InitShop()
        {
            Shop shop = fight.shop;

            foreach (var cardDB in DBManager.Instance.cardDBSet.cardList)
            {
                if (cardDB.type != 0)
                    continue;

                Card card = CreateCardFromDB(cardDB);

                if (shop.cardsWaitSell.ContainsKey(cardDB.rarity))
                {
                    int index = UnityEngine.Random.Range(0, shop.cardsWaitSell[cardDB.rarity].Count - 1);
                    shop.cardsWaitSell[cardDB.rarity].Insert(index, card);
                }
                else
                {
                    shop.cardsWaitSell[cardDB.rarity] = new();
                    // shop.cardsOnSell[cardDB.rarity] = new();
                    // shop.cardsGiveUp[cardDB.rarity] = new();
                    shop.cardsWaitSell[cardDB.rarity].Add(card);
                }
            }
            for(int i = 0; i < 3; i++)
            {
                shop.RefreshCardList(i);
            }
            
        }

        private void InitPlayer()
        {
            Player player = fight.player;
            player.Init();
            foreach (var cardDB in DBManager.Instance.cardDBSet.cardList)
            {
                if (cardDB.type != 1)
                    continue;

                Card card = CreateCardFromDB(cardDB);
                player.AddCard(CreateCardFromDB(cardDB));
            }
            player.rerolltimes = 1;
        }

        private void InitEnemy()
        {
            int result = Random.Range(0, DBManager.Instance.enemyDBSet.enemyList.Count);
            result = 1;
            fight.enemy.Init(DBManager.Instance.enemyDBSet.enemyList[result]);
        }

    }

}
