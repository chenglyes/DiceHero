using DiceHero.Framework;
using UnityEngine;


namespace DiceHero
{

    public class QuitGameState : GameState
    {
        public override void OnBegin()
        {
            // TODO: 保存一些数据

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

}
