using NUnit.Framework.Internal;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Playables;
using UnityEngine;


namespace DiceHero
{

    public static class EditorExtend
    {

        [MenuItem("DB工具/导出 卡牌Json 模板文件")]
        static void ExportCardDBJsonTemplate()
        {
            string title = "选择导出目录";
            string folder = Application.dataPath;
            string path = EditorUtility.OpenFolderPanel(title, folder, "");

            string fileName = path + "/CardDB.json";
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }

            using (FileStream file = File.Open(fileName, FileMode.CreateNew, FileAccess.Write))
            {
                using (StreamWriter writer = new StreamWriter(file))
                {

                    /* string text = "//money:n(金钱加n）";
                     writer.WriteLine(text);
                     text = "//attack:n(伤害加n）";
                     writer.WriteLine(text);
                     text = "//interest:n(利息加n）";
                     writer.WriteLine(text);
                     text = "//giveup:n(弃牌加n）";
                     writer.WriteLine(text);
                     text = "//addup:n(加和加1-n）";
                     writer.WriteLine(text);
                     text = "//swap:(x,y)(交换x半区和y半区的所有卡牌）";
                     writer.WriteLine(text);
                     text = "//buy:n(免费买n张牌）";
                     writer.WriteLine(text);
                     text = "//buylevel:(n,level)(免费买对应level的n张牌）";
                     writer.WriteLine(text);
                     text = "//obtain:n(随机获得n张牌）";
                     writer.WriteLine(text);
                     text = "//obtainlevel:(n,level)(随机获得对应level的n张牌）";
                     writer.WriteLine(text);
                    text = "//arrow:(type)(随机获得对应level的n张牌）";
                     writer.WriteLine(text);*/

                    CardDBSet set = new();

                    CardDB card = new();
                    // 生成新手套牌
                    for (int i = 1; i <= 6; i++)
                    {
                        card = new();
                        card.id = i;
                        card.name = "新手套牌" + i.ToString();
                        card.description = "Description.";
                        card.type = 1;
                        card.seat = i;
                        card.price = 5;
                        AbilityDB abilitydb = new();
                        abilitydb.param0 = 1;
                        abilitydb.type = "money";
                        card.activeAbilities.Add(abilitydb);
                        card.passiveAbilities.Add(abilitydb);
                        set.cardList.Add(card);
                    }

                    for (int i = 7; i <= 8; i++)
                    {
                        card = new();
                        card.id = i;
                        card.name = "新手套牌" + i.ToString();
                        card.description = "Description.";
                        card.type = 1;
                        card.seat = i;
                        card.price = 5;
                        AbilityDB abilitydb1 = new();
                        AbilityDB abilitydb2 = new();
                        abilitydb1.param0 = 3;
                        abilitydb1.type = "money";
                        card.activeAbilities.Add(abilitydb1);
                        abilitydb2.param0 = 2;
                        abilitydb2.type = "money";
                        card.passiveAbilities.Add(abilitydb2);
                        set.cardList.Add(card);
                    }


                    for (int i = 9; i <= 12; i++)
                    {
                        card = new();
                        card.id = i;
                        card.name = "新手套牌" + i.ToString();
                        card.description = "Description.";
                        card.type = 1;
                        card.seat = i;
                        card.price = 5;
                        AbilityDB abilitydb1 = new();
                        AbilityDB abilitydb2 = new();
                        abilitydb1.param0 = 1;
                        abilitydb1.type = "interest";
                        card.activeAbilities.Add(abilitydb1);
                        abilitydb2.param0 = i - 6;
                        abilitydb2.type = "money";
                        card.passiveAbilities.Add(abilitydb2);
                        set.cardList.Add(card);
                    }

                    for (int i = 1; i <= 6; i++)
                    {
                        card = new();
                        card.id = i;
                        card.name = "新手套牌" + i.ToString();
                        card.description = "Description.";
                        card.type = 1;
                        card.seat = i;
                        card.price = 5;
                        AbilityDB abilitydb = new();
                        abilitydb.param0 = 1;
                        abilitydb.type = "money";
                        card.activeAbilities.Add(abilitydb);
                        card.passiveAbilities.Add(abilitydb);
                        set.cardList.Add(card);
                    }

                    // 生成addup卡牌
                    for (int i = 1;i<=6;i++)
                    {
                        card = new();
                        card.id = i + 12;
                        card.name = "Addup" + i.ToString();
                        card.description = "Description.";
                        card.type = 0;
                        card.seat = i;
                        card.price = 5;
                        AbilityDB abilitydb1 = new();
                        AbilityDB abilitydb2 = new();
                        abilitydb1.param0 = 1;
                        abilitydb1.type = "addup";
                        card.activeAbilities.Add(abilitydb1);
                        abilitydb2.type = "addup";
                        abilitydb2.param0 = 1;
                        abilitydb2.charge = 2;
                        card.passiveAbilities.Add(abilitydb2);
                        set.cardList.Add(card);
                    }

                    // 生成addup2卡牌
                    for (int i = 1; i <= 6; i++)
                    {
                        card = new();
                        card.id = i + 18;
                        card.name = "Addup" + i.ToString();
                        card.description = "Description.";
                        card.type = 0;
                        card.seat = i;
                        card.rarity = 1;
                        card.price = 9;
                        AbilityDB abilitydb1 = new();
                        AbilityDB abilitydb2 = new();
                        abilitydb1.param0 = 2;
                        abilitydb1.type = "addup";
                        card.activeAbilities.Add(abilitydb1);
                        abilitydb2.type = "addup";
                        abilitydb2.charge = 2;
                        abilitydb2.param0 = 2;
                        card.passiveAbilities.Add(abilitydb2);
                        set.cardList.Add(card);
                    }

                    // 生成arrow卡牌
                    for (int i = 1; i <= 6; i++)
                    {
                        card = new();
                        card.id = i + 24;
                        card.name = "Arrow" + i.ToString();
                        card.description = "Description.";
                        card.type = 0;
                        card.seat = i;
                        card.rarity = 1;
                        card.price = 5;
                        AbilityDB abilitydb = new();
                        abilitydb.type = "arrow";
                        card.activeAbilities.Add(abilitydb);
                        card.passiveAbilities.Add(abilitydb);
                        set.cardList.Add(card);
                    }

                    // 生成小伤害卡牌
                    for (int i = 1; i <= 6; i++)
                    {
                        card = new();
                        card.id = i + 30;
                        card.name = "伤害" + i.ToString();
                        card.description = "Description.";
                        card.type = 0;
                        card.seat = i;
                        card.rarity = 1;
                        card.price = 3;
                        AbilityDB abilitydb1 = new();
                        AbilityDB abilitydb2 = new();
                        abilitydb1.type = "attack";
                        abilitydb1.param0 = 1;
                        card.activeAbilities.Add(abilitydb1);
                        abilitydb2.type = "money";
                        abilitydb2.param0 = 1;
                        card.passiveAbilities.Add(abilitydb2);
                        set.cardList.Add(card);
                    }

                    string text = JsonUtility.ToJson(set, true);
                    
                    writer.WriteLine(text);

                    EditorUtility.DisplayDialog("DB工具", "导出成功！已导出到文件：" + fileName, "确定");
                    
                }
            }
            AssetDatabase.Refresh();
        }


        [MenuItem("DB工具/导出 敌人Json 模板文件")]
        static void ExportDBEnemyJsonTemplate()
        {
            string title = "选择导出目录";
            string folder = Application.dataPath;
            string path = EditorUtility.OpenFolderPanel(title, folder, "");

            string fileName = path + "/EnemyDB.json";
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }

            using (FileStream file = File.Open(fileName, FileMode.CreateNew, FileAccess.Write))
            {
                using (StreamWriter writer = new StreamWriter(file))
                {
                    EnemyDBSet set = new();

                    EnemyDB enemy = new();
                    enemy.id = 1;
                    enemy.name = "EnemyName1";
                    enemy.description = "Description.";
                    for (int i = 0; i < 12;i++)
                    {
                        Ability temp = new();
                        temp.Abilities.Add(new AbilityDB());
                        enemy.AbilityList.Add(temp);
                    }
                    set.enemyList.Add(enemy);

                    string text = JsonUtility.ToJson(set, true);
                    writer.WriteLine(text);

                    EditorUtility.DisplayDialog("DB工具", "导出成功！已导出到文件：" + fileName, "确定");
                    
                }
            }
            AssetDatabase.Refresh();
        }

        [MenuItem("DB工具/导出 职业Json 模板文件")]
        static void ExportDBProfessionJsonTemplate()
        {
            string title = "选择导出目录";
            string folder = Application.dataPath;
            string path = EditorUtility.OpenFolderPanel(title, folder, "");

            string fileName = path + "/ProfessionDB.json";
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }

            using (FileStream file = File.Open(fileName, FileMode.CreateNew, FileAccess.Write))
            {
                using (StreamWriter writer = new StreamWriter(file))
                {
                    ProfessionDBSet set = new();

                    ProfessionDB profession = new();
                    profession.id = 1;
                    profession.name = "刺客";
                    profession.description = "Description.";
                    set.professionList.Add(profession);

                    string text = JsonUtility.ToJson(set, true);
                    writer.WriteLine(text);

                    EditorUtility.DisplayDialog("DB工具", "导出成功！已导出到文件：" + fileName, "确定");

                }
            }
            AssetDatabase.Refresh();
        }
    }


    
}
