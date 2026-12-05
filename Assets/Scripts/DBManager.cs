using DiceHero.Framework;
using UnityEngine;


namespace DiceHero
{

    public class DBManager : Singleton<DBManager>
    {
        public CardDBSet cardDBSet = new();
        public EnemyDBSet enemyDBSet = new();
        public AbilityMap abilityMap = new();
        public ProfessionDBSet professionDBSet = new();


        public CardDB GetCard(int id) => cardDBSet.GetCardDB(id);

        public EnemyDB GetEnemy(int id) => enemyDBSet.GetEnemyDB(id);

        public ProfessionDB GetProfession(int id) => professionDBSet.GetProfessionDB(id);

        public IAbility GetAbility(string name) => abilityMap.GetAbility(name);

        public bool LoadDB()
        {
            var file = Resources.Load<TextAsset>("CardDB");
            if (file == null)
                return false;
            cardDBSet = JsonUtility.FromJson<CardDBSet>(file.text);
            cardDBSet.BuildMap();

            file = Resources.Load<TextAsset>("EnemyDB");
            if (file == null)
                return false;
            enemyDBSet = JsonUtility.FromJson<EnemyDBSet>(file.text);
            enemyDBSet.BuildMap();

            file = Resources.Load<TextAsset>("ProfessionDB");
            if (file == null)
                return false;
            professionDBSet = JsonUtility.FromJson<ProfessionDBSet>(file.text);
            professionDBSet.BuildMap();

            abilityMap.BuildMap();
            return true;
        }

        public string GetDescriptionFromAbilityDb(AbilityDB abilitydb)
        {
            string result;
            string dbtype = abilitydb.type;
            if(dbtype == "money")
            {
                result = string.Format("获得{0}金钱", abilitydb.param0);
            }
            else if (dbtype == "attack")
            {
                result = string.Format("造成{0}伤害", abilitydb.param0);
            }
            else if (dbtype == "straightattack")
            {
                result = string.Format("直接造成{0}伤害", abilitydb.param0);
            }
            else if (dbtype == "heal")
            {
                result = string.Format("治疗{0}", abilitydb.param0);
            }
            else if (dbtype == "interest")
            {
                result = string.Format("利息{0}", abilitydb.param0);
            }
            else if (dbtype == "refresh")
            {
                result = string.Format("增加{0}次刷新次数", abilitydb.param0);
            }
            else if (dbtype == "reroll")
            {
                result = string.Format("增加{0}次重投次数", abilitydb.param0);
            }
            else if (dbtype == "swap")
            {
                result = string.Format("交换扇区{0}和扇区{1}", abilitydb.param0, abilitydb.param1);
            }
            else if (dbtype == "buylevel")
            {
                result = string.Format("免费买{0}张等级{1}的卡", abilitydb.param0, abilitydb.param1);
            }
            else if (dbtype == "obtainlevel")
            {
                result = string.Format("随机获得{0}张等级{1}的卡", abilitydb.param0, abilitydb.param1);
            }
            else if (dbtype == "arrow")
            {
                string temp = "";
                if (abilitydb.param0 == 0)
                    temp = "左边";
                if (abilitydb.param0 == 1)
                    temp = "右边";
                if (abilitydb.param0 == 2)
                    temp = "两边";
                result = string.Format("触发{0}扇区", temp);
            }
            else if (dbtype == "critical_probability")
            {
                result = string.Format("暴击概率{0}", abilitydb.param0);
            }
            else if (dbtype == "critical_multiple")
            {
                result = string.Format("暴击倍数{0}", abilitydb.param0);
            }
            else if (dbtype == "invincible_times")
            {
                result = string.Format("无敌盾{0}", abilitydb.param0);
            }
            else if (dbtype == "passive_attack_buff")
            {
                result = string.Format("增加{0}层被动伤害buff{1}", abilitydb.param0, abilitydb.param1);
            }
            else if (dbtype == "buff_puncture")
            {
                result = string.Format("{0}层穿刺buff", abilitydb.param0);
            }
            else if (dbtype == "buff_attack_multiple")
            {
                result = string.Format("{0}层收到伤害增加暴击倍数{1}", abilitydb.param0, abilitydb.param0);
            }
            else if (dbtype == "buff_hurt_reroll")
            {
                result = string.Format("{0}层收到伤害增加重投次数{1}", abilitydb.param0, abilitydb.param0);
            }
            else if (dbtype == "buff_attack")
            {
                result = string.Format("{0}层收到伤害增加{1}", abilitydb.param0, abilitydb.param0);
            }
            else if (dbtype == "buff_hurt_critical")
            {
                result = string.Format("{0}层收到伤害增加暴击概率{1}", abilitydb.param0, abilitydb.param0);
            }


            // 敌人能力
            else if (dbtype == "enemy_healall")
            {
                result = string.Format("治疗所有小兵及BOSS%d滴血", abilitydb.param0);
            }
            else if (dbtype == "enemy_harm")
            {
                result = string.Format("直接对玩家造成%d点伤害", abilitydb.param0);
            }
            else if (dbtype == "steal_money")
            {
                result = string.Format("随机偷取玩家{0}到{1}枚金币，并给玩家造成等额伤害", abilitydb.param0, abilitydb.param1);
            }
            else if (dbtype == "soldier_attack")
            {
                result = string.Format("所有小兵发动攻击");
            }
            else if (dbtype == "generate_soldier")
            {
                result = string.Format("召唤{0}个小兵", abilitydb.param0);
            }
            else if (dbtype == "Abandon_playercards")
            {
                string temp = abilitydb.param1 == 1 ? "主动卡" : "被动卡";
                result = string.Format("随机弃掉玩家{0}张",abilitydb.param0) + temp;
            }
            else
            {
                result = "";
            }
            return result;
        }

    }

}
