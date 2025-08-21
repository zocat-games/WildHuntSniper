using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
// using Iso;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace Zocat
{
    public class CustomButton : InstanceBehaviour, IPointerUpHandler, IPointerDownHandler, IPointerExitHandler, IPointerEnterHandler, IPointerClickHandler
    {
        // protected GameManager GameManager => GameManager.instance;

        #region Initialize

        public virtual void InitializeClick(Action onClick)
        {
            Initialize();
            _OnClick = onClick;
        }

        public virtual void InitializeEnter(Action<PointerEventData> onPointerEnter)
        {
            Initialize();
            _OnPointerEnter = onPointerEnter;
        }

        public virtual void InitializeDown(Action<PointerEventData> onPointerDown)
        {
            Initialize();
            _OnPointerDown = onPointerDown;
        }

        public virtual void InitializeUp(Action<PointerEventData> onPointerUp)
        {
            Initialize();
            _OnPointerUp = onPointerUp;
        }

        public virtual void InitializeExit(Action<PointerEventData> onPointerExit)
        {
            Initialize();
            _OnPointerExit = onPointerExit;
        }

        #endregion

        /*--------------------------------------------------------------------------------------*/


        private event Action _OnClick;
        private event Action<PointerEventData> _OnPointerEnter;
        private event Action<PointerEventData> _OnPointerDown;
        private event Action<PointerEventData> _OnPointerUp;
        private event Action<PointerEventData> _OnPointerExit;

        /*--------------------------------------------------------------------------------------*/
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsEnabled) return;
            _OnClick?.Invoke();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!IsEnabled) return;
            _OnPointerEnter?.Invoke(eventData);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!IsEnabled) return;
            _OnPointerDown?.Invoke(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!IsEnabled) return;
            _OnPointerUp?.Invoke(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!IsEnabled) return;
            _OnPointerExit?.Invoke(eventData);
        }

        /*--------------------------------------------------------------------------------------*/
        private void Initialize()
        {
            IsEnabled = true;
        }

        /*--------------------------------------------------------------------------------------*/
        public bool IsEnabled { get; set; }

        protected void Animate()
        {
            transform.DOKill(true);
            transform.DOScale(new Vector3(.9f, .9f, .9f), .1f).SetLoops(2, LoopType.Yoyo).SetAutoKill(true).Play();
        }
    }
}