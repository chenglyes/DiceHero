using System;
using System.Collections.Generic;
using UnityEngine;


namespace DiceHero.Framework
{

    public class GameFramework : MonoSingleton<GameFramework>
    {
        public Transform UICanvasTransform;
        public Transform UICanvasDesignTransform;

        private GameState CurrentState = null;
        private Queue<GameState> NextGameStates = new();
        private Dictionary<string, UIBase> LoadedUIMap = new();


        public void InitGameState(GameState state)
        {
            CurrentState = state;
            CurrentState.OnBegin();
        }

        public bool IsState<T>() where T : GameState
        {
            return typeof(T) == CurrentState.GetType();
        }

        public void ChangeState(GameState newState)
        {
            if (CurrentState == null)
            {
                InitGameState(newState);
            }
            else if (newState != null)
            {
                NextGameStates.Enqueue(newState);
            }
        }

        public T GetUI<T>(string uiName) where T : UIBase
        {
            if (LoadedUIMap.TryGetValue(uiName, out UIBase ui))
                return ui as T;

            var uiObject = Instantiate(Resources.Load("UI/" + uiName), UICanvasTransform) as GameObject;
            if (uiObject != null)
            {
                T uiEntity = uiObject.GetComponent<T>();
                LoadedUIMap[uiName] = uiEntity;

                uiEntity.OnCreate();
                return uiEntity;
            }

            return null;
        }

        public void DestroyUI(string uiName)
        {
            if (LoadedUIMap.TryGetValue(uiName, out UIBase ui))
            {
                if (ui.IsShow())
                {
                    ui.Hide();
                }

                ui.OnClose();
                LoadedUIMap.Remove(uiName);
                Destroy(ui.gameObject);
            }
        }

        public void DispatchEvent<T>(T entity)
        {
            if (CurrentState != null)
            {
                CurrentState.OnEvent<T>(entity);
            }

            foreach (var pair in LoadedUIMap)
            {
                var ui = pair.Value;
                if (ui.IsShow())
                {
                    ui.OnEvent<T>(entity);
                }
            }
        }

        protected virtual void Start()
        {
            if (UICanvasDesignTransform != null)
            {
                UICanvasDesignTransform.gameObject.SetActive(false);
            }
        }

        protected virtual void Update()
        {
            if (CurrentState == null)
                return;

            CurrentState.OnUpdate();

            if (NextGameStates.TryDequeue(out var nextState))
            {
                CurrentState.OnEnd();

                CurrentState = nextState;
                CurrentState.OnBegin();
            }
        }

    }

}
