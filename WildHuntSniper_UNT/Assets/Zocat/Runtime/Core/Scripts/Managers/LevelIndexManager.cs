using Sirenix.OdinInspector;
using UnityEngine;

namespace Zocat
{
    public class LevelIndexManager : MonoSingleton<LevelIndexManager>
    {
        public int MapAmount;
        public SaveInt SaveInt;
        public int TempIndex;
        /*--------------------------------------------------------------------------------------*/

        private int _index;
        public int CurrentIndexPlus => CurrentIndex + 1;

        public int CurrentIndex
        {
            get => SaveInt.Value;
            // get => TempIndex;
            private set
            {
                MathTools.Clamp(ref value, 0, MapAmount - 1);
                SaveInt.Value = value;
            }
        }

        public void IncreaseCurrentIndex()
        {
            CurrentIndex++;
        }


        public bool LastMap => CurrentIndex == MapAmount - 1;

        [Button(ButtonSizes.Medium)]
        public void SetLevelAmount()
        {
            MapAmount = Resources.LoadAll("Levels").Length;
        }
    }
}

// liste elemanının sırası:             Index
// Toplanmakta olan miktar:             Counter
// Belli bir nesnenin sayılan değeri:   No
// Önceden belli olan miktar:           Amount