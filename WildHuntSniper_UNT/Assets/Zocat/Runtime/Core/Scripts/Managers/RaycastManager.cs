using System;
using System.Collections;
using System.Reflection;
using Nomnom.RaycastVisualization;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;
using ObjectPool = Opsive.Shared.Game.ObjectPool;
using Opsive.Shared.Game;
using UnityEngine.EventSystems;

namespace Zocat
{
    public class RaycastManager : MonoSingleton<RaycastManager>
    {
        public LayerMask layerMask;
        private Vector2 screenPosition;

        private void Start()
        {
            EventHandler.RegisterEvent<Vector2>(EventManager.UserInput, OnInput);
        }

        private void OnInput(Vector2 _screenPosition)
        {
            screenPosition = _screenPosition;
            if (RaycastObject != null)
            {
                RaycastObject.GetCachedComponent<RayTriggerBase>()?.OnTriggered();
            }
        }

        private GameObject RaycastObject
        {
            get
            {
                Ray ray = Camera.main.ScreenPointToRay(screenPosition);
                if (!InputManager.IsMobile)
                {
                    if (Physics.Raycast(ray, out RaycastHit hit, 1000, layerMask))
                    {
                        return hit.collider.gameObject;
                    }
                }
                else
                {
                    if (Physics.Raycast(ray, out RaycastHit hit, 1000, layerMask))
                    {
                        return hit.collider.gameObject;
                    }
                }

                return null;
            }
        }
    }
}