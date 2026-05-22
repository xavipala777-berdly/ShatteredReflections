using System;
using UnityEngine;
using UnityEngine.Audio;

namespace SR_MXM
{
    [Serializable]
    public class SoundData
    {
        public AudioClip clip;
        public AudioMixerGroup mixerGroup;
        public bool loop;
        public bool playOnAwake;
        public bool frequentSound;
        [Range(0f, 1f)] public float volume = 1f;
    }
}
