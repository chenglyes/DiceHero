using UnityEngine;


namespace DiceHero
{

    [RequireComponent(typeof(BoxCollider2D))]
    public class RadioButton : MonoBehaviour
    {
        public int Index = 0;
        public RadioGroup Group;


        private void OnMouseDown()
        {
            Group.Index = Index;
        }

    }

}
