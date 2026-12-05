using System;
using System.Collections.Generic;


namespace DiceHero
{

    [Serializable]
    public class AbilityDB
    {
        public int charge;              // 需要充能次数
        public String type;             // 能力类型
        public int param0;              // 参数 0
        public int param1;              // 参数 1

    }


    [Serializable]
    public class Ability
    {
        public List<AbilityDB> Abilities = new();   // 主动效果

    }

    [Serializable]
    public class CardDB
    {
        public int id;                  // 唯一标识
        public int seat;                // 可以放到几号场地
        public int price;               // 购买价格
        public int rarity;              // 稀有度
        public int type;                // 卡牌类型(0为商店卡牌，1为起始套牌，2为boss奖励）

        public string name;             // 名称
        public string description;      // 描述文字
        public string resourceName;     // 资源名

        public List<AbilityDB> activeAbilities = new();   // 主动效果
        public List<AbilityDB> passiveAbilities = new();  // 被动效果
    }

    [Serializable]
    public class CardDBSet
    {
        public List<CardDB> cardList = new();
        public Dictionary<int, int> cardIndexMap = new();

        public void BuildMap()
        {
            cardIndexMap.Clear();

            for (int i = 0; i < cardList.Count; ++i)
            {
                cardIndexMap[cardList[i].id] = i;
            }
        }

        public CardDB GetCardDB(int id)
        {
            if (cardIndexMap.TryGetValue(id, out int index))
            {
                return cardList[index];
            }

            return new CardDB();
        }
    }

}
