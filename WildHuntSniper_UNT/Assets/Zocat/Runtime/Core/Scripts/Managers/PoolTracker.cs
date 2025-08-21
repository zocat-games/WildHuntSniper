using System.Collections.Generic;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;
using ObjectPool = Opsive.Shared.Game.ObjectPool;


namespace Zocat
{
    public class PoolTracker : MonoSingleton<PoolTracker>
    {
        private List<GameObject> AllObjects = new();

        private void Awake()
        {
            EventHandler.RegisterEvent(EventManager.MapDestroyed, OnMapDestroyed);
        }

        private void OnMapDestroyed()
        {
            foreach (var item in AllObjects)
            {
                ObjectPool.Destroy(item);
            }

            AllObjects.Clear();
        }
        /*--------------------------------------------------------------------------------------*/


        public T Instantiate<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
        {
            T instance = ObjectPool.Instantiate(prefab, position, rotation);
            AddGameObject(instance.gameObject);
            return instance;
        }


        public T Instantiate<T>(T prefab) where T : Component
        {
            T instance = ObjectPool.Instantiate(prefab);
            AddGameObject(instance.gameObject);
            return instance;
        }

        public GameObject Instantiate(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            var instance = ObjectPool.Instantiate(prefab, position, rotation);
            AddGameObject(instance);
            return instance;
        }

        public GameObject Instantiate(GameObject prefab)
        {
            var instance = ObjectPool.Instantiate(prefab);
            AddGameObject(instance);
            return instance;
        }

        public void Destroy(GameObject gameObject)
        {
            ObjectPool.Destroy(gameObject);
        }

        /*--------------------------------------------------------------------------------------*/
        private void AddGameObject(GameObject coming)
        {
            if (!AllObjects.Contains(coming)) AllObjects.Add(coming);
        }
        /*--------------------------------------------------------------------------------------*/
    }
}