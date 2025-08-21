using System;
using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
// using HighlightPlus;
using UnityEngine;


namespace Zocat
{
    public static class TweenTools
    {
        public static void ScaleTween(this Transform tr, float value, float duration)
        {
            tr.DOScale(value, duration).SetEase(Ease.OutCubic);
        }

        public static Tween CountValue(TextMeshProUGUI tmp, int fromValue, int endValue, float duration = 1, Action onComplete = null)
        {
            return DOTween.To(() => fromValue, x =>
                {
                    fromValue = x;
                    tmp.text = fromValue.ToStringTr();
                }, endValue, 1)
                .SetEase(Ease.OutSine)
                .OnComplete(() => onComplete());
        }

        public static void GoToTransformLocalPosition(this Transform transform, Transform target, Vector3 localPosition, float duration, Action onComplete = null)
        {
            var t = DOTween.To(
                () => transform.position - target.transform.position, // Value getter
                x => transform.position = x + target.transform.position, // Value setter
                localPosition,
                duration);
            t.SetTarget(transform).OnComplete(() => onComplete?.Invoke());
        }

        public static void GoToTransformPosition(this Transform transform, Transform target, float duration, Action onComplete = null)
        {
            var t = DOTween.To(
                () => transform.position - target.transform.position, // Value getter
                x => transform.position = x + target.transform.position, // Value setter
                Vector3.zero,
                duration);
            t.SetTarget(transform).OnComplete(() => onComplete?.Invoke());
        }


        // public static void ScaleHighLightOutline(HighlightEffect highlightEffect, float duration)
        // {
        //     highlightEffect.outlineWidth = 0;
        //     var y = 0f;
        //     DOTween.To(() => y, k => y = k, 2, duration).OnStart(() => y = 0).OnUpdate(() => highlightEffect.outlineWidth = y);
        // }

        // public static Tween ali(float fl, float endValue, float duration, Action<float> onUpdate)
        // {
        //     var ali = 0f;
        //     return DOTween.To(() => fl, x => { fl = x; }, endValue, duration).OnUpdate(() => onUpdate(ali));
        // }

        public static Tween TweenVector3(Vector3 from, Vector3 to, float duration, Action<Vector3> onUpdate)
        {
            Vector3 current = from;
            return DOTween.To(() => current, x =>
            {
                from = x;
                onUpdate(x);
            }, to, duration);
        }

        public static Tween TweenFloat(float startValue, float endValue, float duration, Action<float> onUpdate)
        {
            float current = startValue;

            return DOTween.To(() => current, x =>
            {
                current = x;
                onUpdate(x);
            }, endValue, duration);
        }


// quaternion
        // var rot = Npc.UltimateCharacterLocomotion.Rotation;
        // DOTween.To(() => rot, x => rot = x, Station.Value.WorkingPoint.eulerAngles, 1).OnUpdate(() => { Npc.UltimateCharacterLocomotion.SetRotation(rot); });
    }
}