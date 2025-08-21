using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Zocat
{
    [ExecuteInEditMode]
    public class CustomSlider : MonoBehaviour
    {
        public Image ValueDisplay;
        public TextMeshProUGUI Text;
        public float MaxValue;
        public ValueType ValueType;

        [PropertyRange(0, "MaxValue"), PropertyOrder(3)]
        public float Dynamic;


        public void SetValue(float value)
        {
            ValueDisplay.DOFillAmount(value / MaxValue, InventoryConstants.SliderTweenDuration).SetEase(InventoryConstants.EaseOutCubic);
            if (ValueType == ValueType.INT) Text.text = value.ToString();
            else Text.text = value.ToString();
        }

        private void OnGUI()
        {
            // SetValue(Dynamic);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SetValue(Random.Range(0, 100));
            }
        }
    }

    public enum ValueType
    {
        INT,
        FLOAT
    }
}