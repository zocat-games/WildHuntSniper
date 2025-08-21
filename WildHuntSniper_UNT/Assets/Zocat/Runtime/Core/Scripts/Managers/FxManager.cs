using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Zocat
{
    public class FxManager : InstanceBehaviour
    {
        public GameObject Camera;
        public GameObject Particle;

        public void ShowConfetti()
        {
            Camera.SetActive(true);

            StartAs();

            async Task StartAs()
            {
                Particle.SetActive(true);
                await Task.Delay(TimeSpan.FromSeconds(1));
                Particle.SetActive(false);
                Camera.SetActive(false);
            }
        }
    }
}