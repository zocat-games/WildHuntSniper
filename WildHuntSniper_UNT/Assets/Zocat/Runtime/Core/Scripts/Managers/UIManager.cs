using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

namespace Zocat
{
    public class UIManager : MonoSingleton<UIManager>
    {
        public CurrencyPanel CurrencyPanel;
        // public AdsPanel AdsPanel;
        // public SettingsPanel SettingsPanel;
        // public WinPanel WinPanel;
        // public OnboardingPanel OnboardingPanel;
        private List<UIPanel> _UiPanels;

        /*--------------------------------------------------------------------------------------*/
        public void Initialize()
        {
            _UiPanels = new List<UIPanel>
            {
                CurrencyPanel
            };

            _UiPanels.ForEach(_UiPanel =>
            {
                _UiPanel.SetActive(true);
                _UiPanel.Initialize();
                _UiPanel.Hide();
            });
        }

        private void HideAll()
        {
            _UiPanels.ForEach(_ => _.Hide());
        }
        /*--------------------------------------------------------------------------------------*/

        public void ShowGamePlayUi()
        {
            HideAll();
        }
    }
}