using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


namespace DiceHero
{

    [Serializable]
    public class Card
    {
        public int id;
        public int price;
        public int charge;
        public int parent;
        public bool active;

        public List<IAbility> activeAbilities = new();
        public List<IAbility> passiveAbilities = new();
    }

    [Serializable]
    public class Dice
    {
        public List<int> faces = new();

        public static Dice DefaultDice(int faceNum)
        {
            Dice dice = new Dice();
            for (int i = 0; i < faceNum; ++i)
            {
                dice.faces.Add(i + 1);
            }
            return dice;
        }
    }

    [Serializable]
    public class DiceResult
    {
        public List<int> numSet;
    }

    [Serializable]
    public class Seat
    {
        public int tag;

        public Card activeCard = null;
        public List<Card> passiveCards = new();
    }

    [Serializable]
    public class Player
    {
        public string name;
        public int health;
        public int money;
        public int buytimes = 1;
        public int interest; // 利息
        public List<int> freebuytimes = new(); // 免费购买牌次数
        public int rerolltimes; // 重骰骰子次数
        public int refreshtimes; //免费刷新次数
        public float critical_probability; // 暴击概率
        public float critical_multiple = 1; // 暴击倍数
        public int charge_times; // 充能次数
        public int add_attack; // 狂战士
        public int invincible_times; // 无敌次数

        public int buff_puncture_turns; // 穿刺效果持续时间;  
        public int buff_attack_multiple_turns; // 伤害翻倍持续时间;  
        public int buff_attack_multiple_times; // 伤害翻倍持续时间;  
        public int buff_hurt_reroll_turns; // 收到伤害增加重投次数持续时间;  
        public int buff_hurt_reroll_times; // 收到伤害增加重投次数持续时间;  
        public int buff_attack_add_turns; // 伤害翻倍持续时间;  
        public int buff_attack_add_times; // 伤害翻倍持续时间;  
        public int buff_hurt_critical_turns; // 伤害翻倍持续时间;  
        public int buff_hurt_critical_times; // 伤害翻倍持续时间;  

        public List<int> passive_buff = new();
        public List<Dice> dices = new();
        public List<Seat> seats = new();
        public List<int> diceResults = new();
        public bool chooseSum;
        public Queue<int> triggerSeatQueue = new();

        public void Init()
        {
            for (int i = 0; i < Configs.SeatNum; i++)
            {
                Seat seat = new Seat();
                seat.tag = i;
                seats.Add(seat);
            }

            for(int i = 0;i<12;i++)
            {
                passive_buff.Add(0);
            }

            money = 100;
        }

        public void AddCard(Card card)
        {
            CardDB carddb =  DBManager.Instance.cardDBSet.GetCardDB(card.id);
            int seat = carddb.seat - 1;
            if (seats[seat].activeCard == null)
            {
                seats[seat].activeCard = card;
            }
            else
            {
                Card temp = seats[seat].activeCard;
                seats[seat].activeCard = card;
                seats[seat].passiveCards.Add(temp);
            }
        }

        public void RandomRemoveCards(int type, int num)
        {
            if(type == 0)
            {
                //TO-Do移除主动牌

            }
            else if(type == 1) 
            {
                List<int> list = new List<int>();
                for(int i = 0;i<12;i++)
                {
                    list.Add(i);
                }
                while(num > 0)
                {
                    int result = UnityEngine.Random.Range(0, list.Count);
                    if (seats[result].passiveCards.Count <= 0)
                    {
                        list.Remove(result);
                        continue;
                    }
                    else
                    {
                        int removereuslt = UnityEngine.Random.Range(0, seats[result].passiveCards.Count);
                        seats[result].passiveCards.RemoveAt(removereuslt);
                        num--;
                    }

                    if(list.Count <= 0)
                    {
                        break;
                    }
                }
            }
        }
        public int CalculateHarm(int harm, int seat) 
        {
            int result;

            int pro = UnityEngine.Random.Range(0, 100);
            if (pro > critical_probability * 100)
            {
                result = (int)(harm * critical_multiple);
            }
            else
            {
                result = harm;
            }

            if (buff_attack_add_turns != 0)
            {
                result += buff_attack_add_times;
            }

            if (buff_attack_multiple_turns != 0)
            {
                result *= buff_attack_multiple_times;
            }
            return result + passive_buff[seat];
        }   

        public void BeHarmed(int harm)
        {
            if(invincible_times != 0)
            {
                invincible_times--;
                return;
            }
            if(buff_hurt_reroll_turns != 0)
            {
                rerolltimes+=buff_hurt_reroll_times;
            }
            if (buff_hurt_critical_turns != 0)
            {
                critical_probability += buff_hurt_critical_times;
            }
            health -= harm;
        }
    }

    [Serializable]
    public class Monster
    {
        public int attack;
        public int health;
        public int maxhealth;
    }

    public class Enemy
    {
        public int id;
        public int health;
        public int maxhealth;
        public int multiple; // 下一次翻倍倍数
        public int monster_level = 1; // 小怪等级

        public List<Dice> dices = new();
        public List<Monster> monsters = new();
        public List<int> diceResults = new();

        public List<List<IAbility>> abilitiesList = new();

        public void Init(EnemyDB enemydb)
        {
            id = enemydb.id;
            health = enemydb.blood;
            maxhealth = enemydb.blood;

            dices.Add(Dice.DefaultDice(6));
            dices.Add(Dice.DefaultDice(6));

            for (int i = 0; i < enemydb.AbilityList.Count; i++)
            {
                List<IAbility> tempList = new();
                for (int j = 0; j < enemydb.AbilityList[i].Abilities.Count; j++)
                {
                    var db = enemydb.AbilityList[i].Abilities[j];
                    tempList.Add(DBManager.Instance.GetAbility(db.type));
                }
                abilitiesList.Add(tempList);
            }
        }

        public void BeHarmed(int harm)
        {
            while(monsters.Count != 0)
            {
                foreach(Monster monster in monsters)
                {

                    int aharm = Math.Min(monster.health, harm);
                    monster.health -= aharm;
                    harm -= aharm;

                    if (monster.health <= 0)
                    {
                        monsters.Remove(monster);
                    }

                }

                if(harm <= 0)
                {
                    break;
                }
            }
            health -= harm;
        }


    }

    [Serializable]
    public class Shop
    {
        public Dictionary<int, List<Card>> cardsOnSell = new(); 
        public Dictionary<int, List<Card>> cardsWaitSell = new();
        public Dictionary<int, List<Card>> cardsGiveUp = new();

        public void RefreshCardList(int rarity)
        {
            if (!cardsGiveUp.TryGetValue(rarity, out var giveUpList))
            {
                cardsGiveUp[rarity] = new();
                giveUpList = cardsGiveUp[rarity];
            }

            if (cardsOnSell.TryGetValue(rarity, out var onSellList))
            {
                onSellList.ForEach(card => giveUpList.Add(card));
                onSellList.Clear();
            }
            else
            {
                cardsOnSell[rarity] = new();
                onSellList = cardsOnSell[rarity];
            }

            if (cardsWaitSell.TryGetValue(rarity, out var waitSellList))
            {
                for (int i = 0; i < 3 && waitSellList.Count > 0; ++i)
                {
                    onSellList.Add(waitSellList[0]);
                    waitSellList.RemoveAt(0);
                }
            }
        }

        public void RemoveCard(int rarity, int index)
        {
            Card removecard = cardsOnSell[rarity][index];
            cardsOnSell[rarity].RemoveAt(index);
            cardsGiveUp[rarity].Add(removecard);
        }

    }

    [Serializable]
    public class Fight
    {
        public Shop shop = new();
        public Player player = new();
        public Enemy enemy = new();
        public int turnCount;
        public bool isPlayerTurn;
    }

}
