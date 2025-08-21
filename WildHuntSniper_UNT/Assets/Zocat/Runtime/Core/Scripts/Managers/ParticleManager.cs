using System.Collections.Generic;
using Opsive.Shared.Game;
using Sirenix.Utilities;
using UnityEngine;

namespace Zocat
{
    public class ParticleManager : MonoSingleton<ParticleManager>
    {
        public Dictionary<ParticleType, GameObject> ParticlesDic;
        public Trail Trail;

        /*-----------------------------PARTICLE---------------------------------------------------------*/
        private void Awake()
        {
            ParticlesDic.ForEach(particle => particle.Value.SetActive(false));
            // Trails.ForEach(trail => trail.SetActive(false));
        }

        public void PlayParticle(ParticleType particleType, Vector3 position, float duration)
        {
            var particle = PoolTracker.Instantiate(ParticlesDic[particleType], position, Quaternion.identity);
            particle.SetActive(true);
            Scheduler.Schedule(duration, () => PoolTracker.Destroy(particle));
        }

        /*------------------------------TRAIL--------------------------------------------------------*/
    }
}