using System;
using DG.Tweening;
// using Iso;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace Zocat
{
    public class CustomBehaviour : MonoBehaviour
    {
        public GameManager GameManager { get; set; }
        public EventManager EventManager { get; set; }
        public UIManager UiManager { get; set; }
        public LevelIndexManager LevelIndexManager { get; set; }
        public StreamingManager StreamingManager { get; set; }
        public AudioManager AudioManager { get; set; }
        public InputManager InputManager { get; set; }
        public Vector3 InitialPos { get; set; }
        public Vector3 InitialLocalPos { get; set; }

        public Vector3 InitialScale { get; set; }


        public bool IsEnabled { get; set; }

        public virtual void Initialize(GameManager _GameManager)
        {
            IsEnabled = true;
        }

        public virtual void Initialize()
        {
            Initialize(GameManager.Instance);
        }

        private RectTransform _RectTransform;

        public RectTransform RectTransform
        {
            get
            {
                if (_RectTransform == null)
                {
                    _RectTransform = GetComponent<RectTransform>();
                }

                return _RectTransform;
            }
        }

        protected Text _Text;

        public Text Text
        {
            get
            {
                if (_Text == null)
                {
                    _Text = GetComponent<Text>();
                }

                return _Text;
            }
        }

        private Image _Image;

        public Image Image
        {
            get
            {
                if (_Image == null)
                {
                    _Image = GetComponent<Image>();
                }

                return _Image;
            }
        }

        public virtual void Enable()
        {
            IsEnabled = true;
        }

        public virtual void Disable()
        {
            IsEnabled = false;
        }


        public int P1(int _Value = 0)
        {
            return _Value + 1;
        }

        public int Counter { get; set; }
        public Vector3 Position => transform.position;

        protected void ActOnCondition(bool condition, Action @true, Action @false)
        {
            Action Action = condition ? @true : @false;
            Action.Invoke();
        }

        public int PlusOne(int value)
        {
            return value + 1;
        }
    }
}