using DiceHero.Framework;
using System.Collections.Generic;
using UnityEngine;


namespace DiceHero
{

    public class DiceUI : UIBase
    {
        [SerializeField] private int faceIndex;
        public List<GameObject> FaceUIObjectList;
        

        public int FaceIndex
        {
            get => faceIndex;
            set
            {
                faceIndex = value;

                for (int i = 0; i < FaceUIObjectList.Count; i++)
                {
                    FaceUIObjectList[i].SetActive(faceIndex == i);
                }
            }
        }

        private void Awake()
        {
            FaceIndex = 0;
        }

    }

}
