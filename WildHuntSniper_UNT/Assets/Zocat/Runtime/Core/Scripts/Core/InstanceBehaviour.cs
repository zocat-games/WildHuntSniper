using Sirenix.OdinInspector;
using UnityEngine;

namespace Zocat
{
    public class InstanceBehaviour : MonoBehaviour
    {
        /*--------------------------------------------------------------------------------------*/
        protected int _Counter;
        protected float _Timer;

        /*--------------------------------------------------------------------------------------*/

        public GameManager GameManager => GameManager.Instance;
        public UIManager UiManager => UIManager.Instance;
        public EventManager EventManager => EventManager.Instance;
        public LevelIndexManager LevelIndexManager => LevelIndexManager.Instance;
        public StreamingManager StreamingManager => StreamingManager.Instance;
        public AudioManager AudioManager => AudioManager.Instance;
        public CameraManager CameraManager => CameraManager.Instance;
        public InputManager InputManager => InputManager.Instance;
        public DepotManager DepotManager => DepotManager.Instance;
        public CurrencyManager CurrencyManager => CurrencyManager.Instance;
        public PoolTracker PoolTracker => PoolTracker.Instance;
        public ParticleManager ParticleManager => ParticleManager.Instance;
    }
}