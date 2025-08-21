using System;
using System.Collections;
using System.Reflection;
// using Iso;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;
using ObjectPool = Opsive.Shared.Game.ObjectPool;
using Opsive.Shared.Game;

namespace Zocat
{
    public class StreamingManager : MonoSingleton<StreamingManager>
    {
        private bool _isMovieBlocked { get; set; }

        public void Decide()
        {
            InputManager.Enabled = true;
            UiManager.ShowGamePlayUi();
        }


        /*--------------------------------------------------------------------------------------*/
    }
}