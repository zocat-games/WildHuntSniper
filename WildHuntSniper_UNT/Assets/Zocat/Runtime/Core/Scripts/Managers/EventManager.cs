using System;
using UnityEngine;

// using Iso;


namespace Zocat
{
    public class EventManager : MonoSingleton<EventManager>
    {
        public const string AfterCreateMap = "AfterCreateMap";
        public const string AfterCompleteLevel = "AfterCompleteLevel";
        public const string FinishLevel = "CompleteLevel";
        public const string SetLocalazation = "SetLocalazation";
        public const string LevelComplete = "LevelComplete";
        public const string MovieBlocked = "MovieBlocked";
        public const string StartMovie = "StartMovie";
        public const string DragControl = "DragControl";
        public const string UserInput = "UserInput";
        public const string BuildingUpgraded = "BuildingUpgraded";
        public const string BuildingUpgradeGlobal = "BuildingUpgradeGlobal";
        public const string BuildingConstructed = "BuildingConstructed";
        public const string MoneyAmountChanged = "MoneyAmountChanged";
        public const string MapDestroyed = "MapDestroyed";


        /*--------------------------------------------------------------------------------------*/

        public static bool ApplicationQuit;


        private void OnApplicationQuit()
        {
            ApplicationQuit = true;
        }
    }
}