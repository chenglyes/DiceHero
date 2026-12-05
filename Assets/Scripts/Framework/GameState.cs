using System;
using UnityEngine;


namespace DiceHero.Framework
{

    public abstract class GameState
    {
        private EventListener Listener = new();

        public virtual void OnBegin() { }
        public virtual void OnEnd() { }
        public virtual void OnUpdate() { }


        protected T GetGame<T>() where T : GameFramework
        {
            return GameFramework.Instance as T;
        }

        protected void RegisterEvent<T>(Action<T> action)
        {
            Listener.RegisterEvent<T>(action);
        }

        public void OnEvent<T>(T entity)
        {
            Listener.OnEvent(entity);
        }

        public void DispatchEvent<T>(T entity)
        {
            GameFramework.Instance.DispatchEvent<T>(entity);
        }

        protected void ChangeState(GameState newState)
        {
            GameFramework.Instance.ChangeState(newState);
        }

        protected UIBase GetUI(string uiName)
        {
            return GameFramework.Instance.GetUI<UIBase>(uiName);
        }

        protected T GetUI<T>(string uiName) where T : UIBase
        {
            return GameFramework.Instance.GetUI<T>(uiName);
        }

        protected void CloseUI(string uiname)
        {
            GameFramework.Instance.DestroyUI(uiname);
        }

    }

}
