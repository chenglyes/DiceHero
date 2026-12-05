using System;
using UnityEngine;


namespace DiceHero.Framework
{

    public class UIBase : MonoBehaviour
    {
        private EventListener Listener = new();


        public virtual void OnCreate() { }
        public virtual void OnClose() { }

        public virtual void OnShow() { }
        public virtual void OnHide() { }


        public bool IsShow()
        {
            return gameObject.activeInHierarchy;
        }

        public void Show()
        {
            gameObject.SetActive(true);
            OnShow();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            OnHide();
        }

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
        public T GetUI<T>(string uiName) where T : UIBase
        {
            return GameFramework.Instance.GetUI<T>(uiName);
        }
    }

}
