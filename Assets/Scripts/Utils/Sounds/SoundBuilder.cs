using UnityEngine;


namespace SR_MXM
{
    public class SoundBuilder
    {
        readonly SoundManager soundManager;
        SoundData soundData;
        Vector3 position = Vector3.zero;
        bool randomPitch;
       
        public SoundBuilder (SoundManager soundManager)
        {
            this.soundManager = soundManager;
        }

        public SoundBuilder WithSoundData(SoundData soundData)
        {
            this.soundData = soundData;
            return this;
        }
        public SoundBuilder WithPosition(Vector3 position)
        {
            this.position = position;
            return this;
        }
        public SoundBuilder WithRandomPitch()
        {
            this.randomPitch = true;
            return this;
        }

        public void Play()
        {
            if (!soundManager.CanPlaySound(soundData)) return;

            SoundEmitter soundEmitter = soundManager.Get();

  
            soundEmitter.transform.position = position;
            soundEmitter.transform.parent = SoundManager.instance.transform;

            
            soundEmitter.gameObject.SetActive(true);

          
            soundEmitter.Initialize(soundData);

            if (randomPitch)
            {
                soundEmitter.WithRandomPitch();
            }

            if (soundData.frequentSound && !soundData.loop)
            {
                soundManager.FrequentSoundEmitters.Enqueue(soundEmitter);
            }
            soundEmitter.Play();
        }

    }
}
