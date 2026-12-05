using UnityEngine;


namespace DiceHero
{

    public class Swing : MonoBehaviour
    {
        public float swingSpeed = 1.0f; // 摇摆速度
        public float swingMagnitude = 30.0f; // 摇摆幅度

        private float initialRotationZ;

        void Start()
        {
            initialRotationZ = transform.rotation.eulerAngles.z;
        }

        void Update()
        {
            float rotationAmount = Mathf.Sin(Time.time * swingSpeed) * swingMagnitude;
            float newRotationZ = initialRotationZ + rotationAmount;
            transform.rotation = Quaternion.Euler(0, 0, newRotationZ);
        }

    }

}
