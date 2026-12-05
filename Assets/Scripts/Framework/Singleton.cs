namespace DiceHero.Framework
{
    
    public class Singleton<T> where T : Singleton<T>, new()
    {
        private static T instance = null;
        public static T Instance
        {
            get
            {
                instance ??= new T();
                return instance;
            }
        }
    }

}
