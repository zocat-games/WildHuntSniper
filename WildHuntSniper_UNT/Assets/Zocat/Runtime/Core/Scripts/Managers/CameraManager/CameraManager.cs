using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
// using Iso;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;

namespace Zocat
{
    public class CameraManager : MonoSingleton<CameraManager>
    {
   
        /*--------------------------------------------------------------------------------------*/
        private float lerpSpeed => 10;
        private float scrollMult = .5f;
        private float sum;
        private float plus;
        public float ScrollNormal;

        /*--------------------------------------------------------------------------------------*/
        private void Update()
        {
            var scroll = -Input.GetAxis("Mouse ScrollWheel");

            if (scroll != 0f)
            {
                sum = scroll * scrollMult + plus;
            }

            plus = Mathf.Lerp(plus, sum, Time.deltaTime * lerpSpeed);
            plus = Mathf.Clamp(plus, -.5f, .5f);
            ScrollNormal = plus + .5f;
        }
    }
}