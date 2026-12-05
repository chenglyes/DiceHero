using System;
using System.Collections.Generic;

namespace DiceHero.Framework
{

    public class EventListener
    {
        private Dictionary<Type, object> ActionMap = new();

        public void RegisterEvent<T>(Action<T> action)
        {
            if (action !=  null)
            {
                ActionMap[typeof(T)] = action;
            }
        }

        public void OnEvent<T>(T entity)
        {
            if (ActionMap.TryGetValue(typeof(T), out var o))
            {
                var action = o as Action<T>;
                action(entity);
            }
        }

    }

}
