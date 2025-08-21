using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Zocat
{
    public class GameManager : MonoSingleton<GameManager>
    {
        // public List<GameObject> Cars;
        public Color Color;

        public List<int> liste;

        private void Start()
        {
            // ES3.DeleteFile("SaveFile.es3");
            Application.targetFrameRate = 60;
            UiManager.Initialize();

            StartCoroutine(StartIE());

            IEnumerator StartIE()
            {
                yield return new WaitForSeconds(1);
                StreamingManager.Decide();
            }
        }
    }
}
//  Oyunu build etmeden önce LevelManager MapAmount Set
//  MapManager'da SetMapSoFields çalıştır.
//  Build'den Map üzerindeki Set All Ids çalıştır.
//  UpgradePoints'in miktarı TableWithChair gibi tiplerin sayısınca olmalı.
// ES3.Load ciddi performans sorunu yarattı.

// Command + F12    =>  SO
// Command + F11    =>  Panel
// Command + F10    =>  ClassGenerator

// Ctrl + F12    =>  Assembly
// Ctrl + F11    =>  ClearAll

/*--------------------------------------------------------------------------------------*/