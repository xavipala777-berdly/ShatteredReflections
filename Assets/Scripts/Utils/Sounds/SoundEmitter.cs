using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SR_MXM
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundEmitter : MonoBehaviour {
        
        AudioSource audioSource;
        Coroutine playingCoroutine;
        public SoundData Data { get; private set; }
        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if( audioSource == null ) audioSource = gameObject.AddComponent<AudioSource>();
        }


        public void Play()
        {
            if( playingCoroutine != null)
            {
                StopCoroutine(playingCoroutine);
            }


            audioSource.Play();
            playingCoroutine = StartCoroutine(WaitForSoundToEnd());
        }

        private IEnumerator WaitForSoundToEnd()
        {
            yield return new WaitWhile(() => audioSource.isPlaying);
            SoundManager.instance.OnReturnedToPool(this);
        }

        public void Stop()
        {
            if (playingCoroutine != null)
            {
                StopCoroutine(playingCoroutine);
                playingCoroutine = null;
            }

            audioSource.Stop();
            SoundManager.instance.OnReturnedToPool(this);
        }

        public void Initialize(SoundData data)
        {
            Data = data;
            audioSource.clip = data.clip;
            audioSource.outputAudioMixerGroup = data.mixerGroup;
            audioSource.loop = data.loop;
            audioSource.playOnAwake = data.playOnAwake;
        }

        public void WithRandomPitch(float min = -0.05f, float max = 0.05f)
        {
            audioSource.pitch += Random.Range(min, max);
        }
    }
}
