using DiceHero.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace DiceHero
{

    public class ChooseProfessionUI : UIBase
    {
        public List<GameObject> HighlightObjectUIList;
        public List<ProfessionUI> ProfessionUIList;
        public RadioGroup radioGroup;
        public Button UIButtonConfirm;


        public override void OnCreate()
        {
            UIButtonConfirm.onClick.AddListener(() =>
            {
                int index = radioGroup.Index;
                int professionId = ProfessionUIList[index].ProfessionId;
                DispatchEvent(new EventPlayerChooseProfession { professionId = professionId });
            });
        }

        public override void OnShow()
        {
            var dbList = DBManager.Instance.professionDBSet.professionList;

            for (int i = 0; i < ProfessionUIList.Count; i++)
            {
                if (i < dbList.Count)
                {
                    ProfessionUIList[i].UpdateUI(dbList[i].id);
                    ProfessionUIList[i].gameObject.SetActive(true);
                }
                else
                {
                    ProfessionUIList[i].gameObject.SetActive(false);
                }
            }
        }

        private void Update()
        {
            for (int i =0; i < HighlightObjectUIList.Count;i++)
            {
                HighlightObjectUIList[i].gameObject.SetActive(i == radioGroup.Index);
            }
        }

    }

}
