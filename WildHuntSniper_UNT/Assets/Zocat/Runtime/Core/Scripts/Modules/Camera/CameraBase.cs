using System.Collections;
using UnityEngine;

namespace Zocat
{
    public class CameraBase : InstanceBehaviour
    {
        protected CameraManager cameraManager => CameraManager.Instance;
        protected Transform camera => Camera.main.transform;

        // protected void Awake()
        // {
        //     _cameraManager = CameraManager.Instance;
        // }
    }
}