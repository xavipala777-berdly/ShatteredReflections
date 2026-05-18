using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
namespace SR_MXM
{
    public class SoundManager : MonoBehaviour {
        public static SoundManager instance;

        IObjectPool<SoundEmitter> soundEmitterPool;
        readonly List<SoundEmitter> activeSoundEmitters = new();
        //public readonly Dictionary<SoundData, int> Counts = new(); old code

        public readonly Queue<SoundEmitter> FrequentSoundEmitters = new();

        [SerializeField] SoundEmitter soundEmitterPrefab;
        [SerializeField] bool collectionCheck = true;
        [SerializeField] int defaultCapacity = 10;
        [SerializeField] int maxPoolSize = 100;
        [SerializeField] int maxSoundInstances = 30;

        private void Awake()
        {
            
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                if (instance != this)
                {
                    Destroy(gameObject);
                }
            }
        }

        private void Start()
        {
            InitializePool();
        }

        public SoundBuilder CreateSound() => new SoundBuilder(this);

        //Un ejemplo para usarse el CreateSound seria (donde queramos spawnear el sonido):

        /*
         * SoundManager.instance.CreateSound()
         *      .WithSoundData(soundData)
         *      .WithPosition(fx.transform.position)
         *      .Play();
         */

        public bool CanPlaySound(SoundData data)
        {
            /* Old Codigo
            if(Counts.TryGetValue(data, out var count))
            {
                if(count >= maxSoundInstances)
                {
                    return false;
                }
            }
            return true;*/
            if (!data.frequentSound) return true;

            if(FrequentSoundEmitters.Count >= maxSoundInstances && FrequentSoundEmitters.TryDequeue(out var soundEmitter))
            {
                try
                {
                    soundEmitter.Stop();
                    return true;
                }
                catch
                {
                    Debug.Log("SoundEmitter ya ha sido released");
                }
                return false;
            }
            return true;
        }

        public SoundEmitter Get()
        {
            return soundEmitterPool.Get();
        }

        public void ReturnToPool(SoundEmitter soundEmitter)
        {
            soundEmitterPool.Release(soundEmitter);
        }

        void OnDestroyPoolObject(SoundEmitter soundEmitter)
        {
            Destroy(soundEmitter.gameObject);
        }

        public void OnReturnedToPool(SoundEmitter soundEmitter)
        {
            /*if(Counts.TryGetValue(soundEmitter.Data , out var count))
            {
                Counts[soundEmitter.Data] -= count > 0 ? 1 : 0;
            }*/
            soundEmitter.gameObject.SetActive(false);
            activeSoundEmitters.Remove(soundEmitter);
        }

        void OnTakeFromPool(SoundEmitter soundEmitter)
        {
            soundEmitter.gameObject.SetActive(true);
            activeSoundEmitters.Add(soundEmitter);
        }

        SoundEmitter CreateSoundEmitter()
        {
            var soundEmitter = Instantiate(soundEmitterPrefab);
            soundEmitter.gameObject.SetActive(false);
            return soundEmitter;
        }

        void InitializePool()
        {
            soundEmitterPool = new ObjectPool<SoundEmitter>(
                CreateSoundEmitter,
                OnTakeFromPool,
                OnReturnedToPool,
                OnDestroyPoolObject,
                collectionCheck,
                defaultCapacity,
                maxPoolSize
                );
        }
    }
}
