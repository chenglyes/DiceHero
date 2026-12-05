using System;
using System.Collections.Generic;


namespace DiceHero
{


    [Serializable]
    public class ProfessionDB
    {
        public int id;                  // 唯一标识
        public string name;
        public string resouceName;
        public string description;

        public int health;               // 血量
        public int critical_probability; // 暴击概率
        public int critical_multiple; // 暴击倍数
        public int charge_times; // 充能回合数
        public int add_attack; // 狂战士
    }

    [Serializable]
    public class ProfessionDBSet
    {
        public List<ProfessionDB> professionList = new();
        public Dictionary<int, int> professionIndexMap = new();

        public void BuildMap()
        {
            professionIndexMap.Clear();

            for (int i = 0; i < professionList.Count; ++i)
            {
                professionIndexMap[professionList[i].id] = i;
            }
        }

        public ProfessionDB GetProfessionDB(int id)
        {
            if (professionIndexMap.TryGetValue(id, out int index))
            {
                return professionList[index];
            }

            return new ProfessionDB();
        }
    }

}
