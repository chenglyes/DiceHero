using System;
using System.Collections.Generic;
using UnityEngine.SocialPlatforms;
using UnityEngine;
using Unity.VisualScripting;
using static UnityEngine.EventSystems.EventTrigger;

namespace DiceHero
{
   
    public interface IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight);
    }


    public class AbilityMap
    {
        private Dictionary<string, IAbility> abilityMap = new();

        public void BuildMap()
        {
            abilityMap["money"] = new AbilityGetMoney();
            abilityMap["attack"] = new AbilityAttack();
            abilityMap["straightattack"] = new AbilityStraightAttack();
            abilityMap["heal"] = new AbilityHeal();
            abilityMap["interest"] = new AbilityAddInterest();
            abilityMap["refresh"] = new AbilityRefresh();
            abilityMap["reroll"] = new AbilityReroll();
            abilityMap["swap"] = new AbilitySwapCards(); // 填两个交换的扇区数字
            abilityMap["buylevel"] = new AbilityBuyLevelCard();// param0是能买几张，param1是rarity
            abilityMap["obtainlevel"] = new AbilityObtainLevelCard();// param0是能买几张，param1是rarity
            abilityMap["arrow"] = new AbilityArrow(); // 0是触发左边，1是右边，2是两边都触发
            abilityMap["critical_probability"] = new AbilityCriticalProbability();
            abilityMap["critical_multiple"] = new AbilityCriticalMultiple();
            abilityMap["invincible_times"] = new AbilityInvincebleTimes();
            abilityMap["passive_attack_buff"] = new AbilityPassiveAttackBuff(); // param0是buff数值，param1是seat
            abilityMap["buff_puncture"] = new AbilityBuffPuncture();
            abilityMap["buff_attack_multiple"] = new AbilityBuffAttackMultiple();
            abilityMap["buff_hurt_reroll"] = new AbilityBuffHurnReroll();
            abilityMap["buff_attack"] = new AbilityBuffAttack();
            abilityMap["buff_hurt_critical"] = new AbilityBuffHurnCritical();

            // 敌人能力
            abilityMap["move_soldier"] = new AbilityMoveSoldier();
            abilityMap["enemy_heal"] = new AbilityEnemyHeal();
            abilityMap["enemy_harm"] = new AbilityEnemyHarm();
            abilityMap["enemy_healall"] = new AbilityEnemyHealAll();
            abilityMap["upgrade_soldier"] = new AbilityUpgradeSoldier();
            abilityMap["generate_soldier"] = new AbilityGenerateSoldier();
            abilityMap["Abandon_shopcards"] = new AbilityAbandonShopCards();
            abilityMap["Abandon_playercards"] = new AbilityAbandonPlayerCards();
            abilityMap["Add_soldier_attack"] = new AbilityAddSoldierAttack();
            abilityMap["minus_interest"] = new AbilityMinusInterest();
            abilityMap["soldier_attack"] = new AbilitySoldierAttack();
            abilityMap["steal_money"] = new AbilityStealMoney();
            abilityMap["multiple"] = new AbilityMultiple();
        }

        public IAbility GetAbility(string name)
        {
            abilityMap.TryGetValue(name, out IAbility ability);
            return ability;
        }
    }


    public class AbilityGetMoney : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.money += db.param0;
        }
    }

    public class AbilityAttack : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            int harm = fight.player.CalculateHarm(db.param0, seat);
            if (fight.player.buff_puncture_turns != 0)
            {
                fight.enemy.health -= harm;
            }
            else
            {
                fight.enemy.BeHarmed(harm);
            }

        }

    }

    public class AbilityStraightAttack : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            int harm = fight.player.CalculateHarm(db.param0, seat);
            fight.enemy.health -= harm;
        }
    }

    public class AbilityHeal : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.health += db.param0;
        }
    }

    public class AbilityAddInterest : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.interest += db.param0;
        }
    }

    public class AbilityRefresh : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.refreshtimes += db.param0;
        }
    }

    public class AbilityReroll : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.rerolltimes += db.param0;
        }
    }

    public class AbilitySwapCards : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            Seat temp = new();
            temp = fight.player.seats[db.param0];
            fight.player.seats[db.param0] = fight.player.seats[db.param1];
            fight.player.seats[db.param1] = temp;
        }
    }

    public class AbilityBuyLevelCard : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.freebuytimes[db.param1] += db.param0;
        }
    }

    //TO-DO
    public class AbilityObtainLevelCard : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            
        }
    }

    //TO-DO
    public class AbilityArrow : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            // TO-DO会有死循环
            Queue<int> triggerSeatQueue = FightManager.Instance.fight.player.triggerSeatQueue;
            if (db.param0 == 0 && seat!=0)
            {
                triggerSeatQueue.Enqueue(seat - 1);
            }

            if (db.param0 == 1 && seat != 11)
            {
                triggerSeatQueue.Enqueue(seat + 1);
            }

            if (db.param0 == 2)
            {
                if (db.param0 != 0)
                    triggerSeatQueue.Enqueue(seat - 1);
                if (db.param0 != 11)
                    triggerSeatQueue.Enqueue(seat + 1);
            }

        }
    }

    public class AbilityCriticalProbability : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.critical_probability += db.param0;
        }
    }

    public class AbilityCriticalMultiple : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.critical_multiple += db.param0;
        }
    }

    public class AbilityStraightHarm : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            int harm = fight.player.CalculateHarm(db.param0, seat);
            fight.enemy.health -= harm;
        }
    }

    public class AbilityInvincebleTimes : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.invincible_times += db.param0; 
        }
    }

    public class AbilityPassiveAttackBuff : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.passive_buff[db.param1] += db.param0;
        }
    }

    public class AbilityBuffPuncture : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.buff_puncture_turns = db.param0;
        }
    }

    public class AbilityBuffAttackMultiple : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.buff_attack_multiple_turns = db.param0;
            fight.player.buff_attack_multiple_times = db.param1;
        }
    }

    public class AbilityBuffHurnReroll : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.buff_hurt_reroll_turns = db.param0;
            fight.player.buff_hurt_reroll_times = db.param1;
        }
    }

    public class AbilityBuffAttack : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.buff_attack_add_turns = db.param0;
            fight.player.buff_attack_add_times = db.param1;
        }
    }

    public class AbilityBuffHurnCritical: IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.buff_hurt_critical_turns = db.param0;
            fight.player.buff_hurt_critical_times = db.param1;
        }
    }



    public class AbilityMoveSoldier : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {

        }
    }

    public class AbilityEnemyHeal : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.enemy.health += db.param0;
            fight.enemy.health = Math.Min(fight.enemy.health, fight.enemy.maxhealth);
        }
    }

    public class AbilityEnemyHarm : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.BeHarmed(db.param0);
        }
    }

    public class AbilityEnemyHealAll : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.enemy.health += db.param0;
            fight.enemy.health = Math.Min(fight.enemy.health, fight.enemy.maxhealth);
            foreach (Monster m in fight.enemy.monsters)
            {
                m.health += db.param0;
                m.health = Math.Min(m.health, m.maxhealth);
            }
        }
    }

    public class AbilityUpgradeSoldier : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.enemy.monster_level++;
        }
    }

    public class AbilityGenerateSoldier : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            Monster newMonster = new();
            newMonster.health = fight.enemy.monster_level;
            newMonster.maxhealth = fight.enemy.monster_level;
            newMonster.attack = fight.enemy.monster_level;
            fight.enemy.monsters.Add(newMonster);
        }
    }

    public class AbilityAbandonShopCards : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            int rarity= UnityEngine.Random.Range(0, 2);
            fight.shop.RemoveCard(rarity, db.param0);
        }
    }

    public class AbilityAbandonPlayerCards : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.RandomRemoveCards(db.param1, db.param0);
        }
    }

    public class AbilityAddSoldierAttack : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            foreach (Monster m in fight.enemy.monsters)
            {
                m.attack += db.param0;
            }
        }
    }

    public class AbilityMinusInterest : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.player.interest -= db.param0;
        }
    }

    public class AbilitySoldierAttack : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            foreach(Monster monster in fight.enemy.monsters)
            {
                fight.player.health -= monster.attack;
            }
        }
    }

    public class AbilityStealMoney : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            int result = UnityEngine.Random.Range(1, db.param0);
            fight.player.money -= result;
            fight.player.health -= result;
        }
    }

    public class AbilityMultiple : IAbility
    {
        public void Trigger(AbilityDB db, int seat, Fight fight)
        {
            fight.enemy.multiple = db.param0;
        }
    }

}
