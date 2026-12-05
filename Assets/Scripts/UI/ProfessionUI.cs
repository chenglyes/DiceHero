using UnityEngine;
using UnityEngine.UI;


namespace DiceHero
{

    public class ProfessionUI : MonoBehaviour
    {
        public Image UIImageHead;
        public Text UITextName;
        public Text UITextDescription;

        private int professionId;
        public int ProfessionId => professionId;


        public void UpdateUI(int professionId)
        {
            if (this.professionId == professionId)
                return;

            this.professionId = professionId;
            var db = DBManager.Instance.GetProfession(professionId);

            // Sprite sprite = Resources.Load<Sprite>("Image/Profession/" + db.resouceName);
            // UIImageHead.sprite = sprite;

            UITextName.text = db.name;
            UITextDescription.text = db.description;
        }

    }

}
