using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
// using Iso;
using Sirenix.OdinInspector;
using UnityEngine;
using EventHandler = Opsive.Shared.Events.EventHandler;


namespace Zocat
{
    public class AudioManager : MonoSingleton<AudioManager>
    {
        [InfoBox(
            "Please add your gui audios to /Zocat/Runtime/Core/GUI/Resources/Audio/Sfx. Then use EnumGenerator to generate enum. Using Example: GameManager.AudioManager.PlayOneShotForSfx(SfxEnum.ANY_AUDIO).")]
        public AudioSource[] SfxAudioSources;
        public AudioSource MusicAudioSource;
        private const string _SfxPath = "Audio/Sfx/";

        /*--------------------------------------------------------------------------------------*/
        public AudioClip[] MusicClips;

        private void Awake()
        {
            EventHandler.RegisterEvent(ToggleType.ToggleAudio.ToString(), SetMusic);
        }

        private void AfterCreateMap()
        {
        }
        /*--------------------------------------------------------------------------------------*/

        private void Start()
        {
            // SetMusic();
        }

        private void SetMusic()
        {
            var audioEnabled = ES3.Load(ToggleType.ToggleAudio.ToString(), true);
            if (audioEnabled)
            {
                MusicAudioSource.clip = MusicClips.RandomElement();
                MusicAudioSource.Play();
            }
            else
            {
                MusicAudioSource.Pause();
            }
        }

        /*--------------------------------------------------------------------------------------*/
        public void PlaySfx(SfxEnum _SfxEnum)
        {
            // if (!UiManager.SettingsPanel.AudioToggleGroup.IsToggleEnabled) return;
            var _Clip = Resources.Load<AudioClip>(_SfxPath + _SfxEnum);
            var _AvailableAudioSource = GetAvailableAudioSourceForSfx;
            _AvailableAudioSource.PlayOneShot(_Clip);
        }

        public void PlayOneShot(AudioClip _Clip)
        {
            var _AvailableAudioSource = GetAvailableAudioSourceForSfx;
            _AvailableAudioSource.PlayOneShot(_Clip);
        }

        /*--------------------------------------------------------------------------------------*/

        private AudioSource GetAvailableAudioSourceForSfx
        {
            get
            {
                AudioSource audioSource = SfxAudioSources.FirstOrDefault(x => !x.isPlaying);
                if (audioSource == null)
                {
                    audioSource = SfxAudioSources[0];
                }

                return audioSource;
            }
        }

        /*--------------------------------------------------------------------------------------*/
        public void StopAllSfx()
        {
            foreach (var _item in SfxAudioSources)
            {
                _item.Stop();
                _item.loop = false;
                _item.clip = null;
            }
        }

#if UNITY_EDITOR
        [Button(ButtonSizes.Large), GUIColor(0.4f, 0.8f, 1)]
        public void GenerateEnum()
        {
            EnumGenerator.Create("Sfx");
        }
#endif
    }
}