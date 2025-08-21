using System;
using System.Collections;
using System.Collections.Generic;
// using Iso;
// using ControlFreak2;
using UnityEngine;


namespace Zocat
{
    public class InputManager : MonoSingleton<InputManager>
    {
        public bool IsMobile => Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;

        public bool Enabled { get; set; }
    }
}