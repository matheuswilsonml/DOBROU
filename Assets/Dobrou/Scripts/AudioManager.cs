using System.Collections.Generic;
using UnityEngine;

namespace Dobrou
{
    /// <summary>
    /// Central de audio: trilha em loop + efeitos sonoros carregados de
    /// Assets/Dobrou/Resources/Audio. Sobrevive a troca de cenas.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _music;
        private AudioSource _sfx;
        private readonly Dictionary<string, AudioClip> _cache = new Dictionary<string, AudioClip>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _music = gameObject.AddComponent<AudioSource>();
            _music.loop = true;
            _music.volume = 0.32f;
            _music.playOnAwake = false;

            _sfx = gameObject.AddComponent<AudioSource>();
            _sfx.volume = 0.9f;
            _sfx.playOnAwake = false;

            AudioClip clip = Load("music");
            if (clip != null)
            {
                _music.clip = clip;
                _music.Play();
            }
        }

        private AudioClip Load(string clipName)
        {
            if (_cache.TryGetValue(clipName, out AudioClip cached))
                return cached;

            AudioClip clip = Resources.Load<AudioClip>("Audio/" + clipName);
            _cache[clipName] = clip;
            return clip;
        }

        public static void Play(string clipName, float volume = 1f)
        {
            if (Instance == null)
                return;

            AudioClip clip = Instance.Load(clipName);
            if (clip != null)
                Instance._sfx.PlayOneShot(clip, volume);
        }
    }
}
