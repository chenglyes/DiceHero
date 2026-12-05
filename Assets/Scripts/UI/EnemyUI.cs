using DiceHero.Framework;
using UnityEngine;
using UnityEngine.UI;


namespace DiceHero
{

    public class EnemyUI : UIBase
    {
        public Image UIImageHead;
        public Text UITextHealth;

        private int enemyId = 0; 

        public void UpdateUI(Enemy enemy)
        {
            UITextHealth.text = enemy.health.ToString();

            //if (enemyId != enemy.id)
            //{
            //    enemyId = enemy.id;
            //
            //    var db = DBManager.Instance.GetEnemy(enemy.id);
            //    var sprite = Resources.Load<Sprite>("Image/Enemy/" + db.resourceName);
            //    UIImageHead.sprite = sprite;
            //}
        }
    }

}
