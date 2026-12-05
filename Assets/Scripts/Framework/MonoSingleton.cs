using UnityEngine;


namespace DiceHero.Framework
{

    public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        private static T instance = null;
        public static T Instance => instance;


        protected virtual void Awake()
        {
            instance = this as T;
            // DontDestroyOnLoad(gameObject);
        }
    }

}
