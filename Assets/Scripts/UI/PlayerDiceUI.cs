using DiceHero.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace DiceHero
{

    public class PlayerDiceUI : UIBase
    {
        public DiceUI DiceUI1;
        public DiceUI DiceUI2;

        public DiceUI DiceUITemp1_1;
        public DiceUI DiceUITemp1_2;
        public DiceUI DiceUITemp2_1;
        public DiceUI DiceUITemp2_2;

        public Button UIButtonReRoll;
        public Text UITextReRollCount;

        public Button UIButtonConfirm1;
        public Button UIButtonConfirm2;

        public Button UIButtonClose;

        private int finalFace1Index = 0;
        private int finalFace2Index = 0;
        private bool isDicing = false;


        IEnumerator RandomDiceAnimation()
        {
            float time = 1.0f;

            for (int i = 0; i < 10; ++i)
            {
                RandomDiceIndex(out int face1Index, out int face2Index);
                DiceUI1.FaceIndex = face1Index;
                DiceUI2.FaceIndex = face2Index;

                yield return new WaitForSeconds(time);
                time /= 1.5f;
            }

            DiceUI1.FaceIndex = finalFace1Index;
            DiceUI2.FaceIndex = finalFace2Index;
            isDicing = false;
        }

        public void ShowForPlayerDice()
        {
            Show();

            isDicing = true;
            RandomDiceIndex(out finalFace1Index, out finalFace2Index);

            DiceUITemp1_1.FaceIndex = finalFace1Index;
            DiceUITemp1_2.FaceIndex = finalFace2Index;
            DiceUITemp2_1.FaceIndex = finalFace1Index;
            DiceUITemp2_2.FaceIndex = finalFace2Index;

            StartCoroutine(RandomDiceAnimation());
        }

        public void ShowForEnemyDice()
        {
            Show();

            Fight fight = FightManager.Instance.fight;
            Enemy enemy = fight.enemy;

            finalFace1Index = enemy.diceResults[0];
            finalFace2Index = enemy.diceResults[1];
            
            DiceUI1.FaceIndex = finalFace1Index;
            DiceUI2.FaceIndex = finalFace2Index;

            DiceUITemp1_1.FaceIndex = finalFace1Index;
            DiceUITemp1_2.FaceIndex = finalFace2Index;
            DiceUITemp2_1.FaceIndex = finalFace1Index;
            DiceUITemp2_2.FaceIndex = finalFace2Index;
        }

        private void RandomDiceIndex(out int face1Index, out int face2Index)
        {
            Fight fight = FightManager.Instance.fight;
            List<Dice> dices = null;

            if (fight.isPlayerTurn)
            {
                dices = fight.player.dices;
            }
            else
            {
                dices = fight.enemy.dices;
            }

            face1Index = Random.Range(0, dices[0].faces.Count);
            face2Index = Random.Range(0, dices[1].faces.Count);
        }

        public override void OnCreate()
        {
            UIButtonReRoll.onClick.AddListener(() =>
            {
                DispatchEvent(new EventPlayerReRoll());
            });

            UIButtonConfirm1.onClick.AddListener(() =>
            {
                EventPlayerDiceResult e = new();
                e.result = new() { finalFace1Index, finalFace2Index };
                e.sum = false;
                DispatchEvent(e);
            });

            UIButtonConfirm2.onClick.AddListener(() =>
            {
                EventPlayerDiceResult e = new();
                e.result = new() { finalFace1Index, finalFace2Index };
                e.sum = true;
                DispatchEvent(e);
            });

            UIButtonClose.onClick.AddListener(() =>
            {
                Hide();
            });
        }

        private void Update()
        {
            Fight fight = FightManager.Instance.fight;
            Player player = fight.player;
            UITextReRollCount.text = player.rerolltimes.ToString();
            UIButtonReRoll.enabled = fight.isPlayerTurn && player.rerolltimes > 0 && !isDicing;

            DiceUITemp1_1.gameObject.SetActive(!isDicing);
            DiceUITemp1_2.gameObject.SetActive(!isDicing);
            DiceUITemp2_1.gameObject.SetActive(!isDicing);
            DiceUITemp2_2.gameObject.SetActive(!isDicing);

            UIButtonConfirm1.gameObject.SetActive(!isDicing);
            UIButtonConfirm2.gameObject.SetActive(!isDicing);

            UIButtonClose.enabled = !isDicing;
        }

    }

}
