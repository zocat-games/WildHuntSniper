using System.Collections;
// using Unity.Cinemachine;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;


namespace Zocat
{
    using UnityEngine;

    public class CameraZoom : CameraBase
    {
        private float zoomSpeed = 100f;
        private float lerpSpeed = 10f;
        private float minY = 50;
        private float maxY = 500f;
        private float yInterval;
        private float targetY = 250;
        private float scrollNormal = .5f;

        private void Awake()
        {
            yInterval = maxY - minY;
        }

        /*--------------------------------------------------------------------------------------*/

        void Update()
        {
#if UNITY_EDITOR

            targetY = cameraManager.ScrollNormal * yInterval + minY;
#endif
            if (Input.touchCount == 2)
            {
                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);

                Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
                Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

                float prevMagnitude = (touch0PrevPos - touch1PrevPos).magnitude;
                float currentMagnitude = (touch0.position - touch1.position).magnitude;

                float difference = currentMagnitude - prevMagnitude;

                targetY -= difference * 0.1f; // hassasiyet
                targetY = Mathf.Clamp(targetY, minY, maxY);
            }

            camera.PosY(targetY);
        }
    }
}