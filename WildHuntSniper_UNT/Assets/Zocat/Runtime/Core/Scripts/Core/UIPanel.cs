using System.Collections.Generic;
using System.Reflection;
using DG.Tweening;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Zocat
{
    [CreateAssetMenu(fileName = "UiPanel", menuName = "Zocat/UiPanel", order = 1)]
    public class UIPanel : InstanceBehaviour
    {
        private GameObject SubMain;

        public virtual void Initialize()
        {
            SubMain = transform.Find("SubMain").gameObject;
        }


        public virtual void Show()
        {
            SubMain.SetActive(true);
        }

        /*--------------------------------------------------------------------------------------*/
        public virtual void Hide()
        {
            SubMain.SetActive(false);
        }
    }
}