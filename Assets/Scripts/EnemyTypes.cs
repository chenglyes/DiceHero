using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine.UIElements;


namespace DiceHero
{


    [Serializable]
    public class EnemyDB
    {
        public int id;                  // 唯一标识

        public int blood;               // 血量
        public int attack;              // 初始攻击力
        public string name;             // 名称
        public string description;      // 描述文字
        public string resourceName;     // 资源名

        public List<Ability> AbilityList = new();   // 主动效果

        public EnemyDB Clone()
        {
            EnemyDB obj = new();
            obj.id = id;
            obj.name = name;
            obj.description = description;
            AbilityList.ForEach(e => obj.AbilityList.Add(e));

            return obj;
        }
    }

    [Serializable]
    public class EnemyDBSet
    {
        public List<EnemyDB> enemyList = new();
        public Dictionary<int, int> enemyIndexMap = new();

        public void BuildMap()
        {
            enemyIndexMap.Clear();

            for (int i = 0; i < enemyList.Count; ++i)
            {
                enemyIndexMap[enemyList[i].id] = i;
            }
        }

        public EnemyDB GetEnemyDB(int id)
        {
            if (enemyIndexMap.TryGetValue(id, out int index))
            {
                return enemyList[index].Clone();
            }

            return new EnemyDB();
        }
    }

}
