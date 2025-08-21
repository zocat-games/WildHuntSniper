using System.Collections;
using UnityEngine;

namespace Zocat
{
    public class FollowingCamera : InstanceBehaviour
    {
        private Transform target;

        private Vector3 offset;
        public float followSpeed = 5f;

        public void Initialize(Transform _target, Vector3 _offset)
        {
            target = _target;
            offset = _offset;
        }

        void Update()
        {
            if (target == null) return;
            Vector3 targetPosition = target.position + offset;
            Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.transform.position, targetPosition, .2f);
        }
    }
}