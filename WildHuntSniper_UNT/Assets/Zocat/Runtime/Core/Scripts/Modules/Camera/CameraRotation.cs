using System.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Zocat
{
    public class CameraRotation : CameraBase

    {
        private int minY = 30;
        private int maxY = 70;
        private int interval;

        private void Awake()
        {
            interval = maxY - minY;
        }

        private void Update()
        {
            var yNormal = cameraManager.ScrollNormal;
            var targetX = yNormal * interval + minY;
            var calcX = Mathf.Lerp(camera.eulerAngles.x, targetX, Time.deltaTime * 10);
            camera.RotX(targetX);
        }
    }
}