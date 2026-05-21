using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace SR_MXM
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager instance;

        IObjectPool<SoundEmitter> soundEmitterPool;
        readonly List<SoundEmitter> activeSoundEmitters = new();
        public readonly Queue<SoundEmitter> FrequentSoundEmitters = new();

        [SerializeField] SoundEmitter soundEmitterPrefab;
        [SerializeField] bool collectionCheck = true;
        [SerializeField] int defaultCapacity = 15;
        [SerializeField] int maxPoolSize = 100;
        [SerializeField] int maxSoundInstances = 45; // Subido ligeramente para dar aire a ráfagas de disparos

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

        public bool CanPlaySound(SoundData data)
        {
            if (!data.frequentSound) return true;

            // SOLUCIÓN DEFINITIVA 2: Gestión e higienización de la cola de descarte
            while (FrequentSoundEmitters.Count >= maxSoundInstances)
            {
                if (FrequentSoundEmitters.TryDequeue(out var emitter))
                {
                    // Si el emisor ya está apagado o es nulo, avanzamos al siguiente sin romper nada
                    if (emitter == null || !emitter.gameObject.activeSelf)
                    {
                        continue;
                    }

                    // ESCUDO TOTAL: Si es música o un loop, jamás lo apagamos para dar espacio a un sonido corto
                    if (emitter.Data != null && emitter.Data.loop)
                    {
                        continue;
                    }

                    try
                    {
                        emitter.Stop();
                        break; // Logramos liberar un espacio real, salimos del bucle de limpieza
                    }
                    catch
                    {
                        Debug.LogWarning("Fallo controlado al liberar un SoundEmitter");
                    }
                }
                else
                {
                    break;
                }
            }

            return true; // Permitimos que el disparo o sonido nuevo ocurra siempre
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

        public void StopSound(SoundData data)
        {
            for (int i = activeSoundEmitters.Count - 1; i >= 0; i--)
            {
                if (activeSoundEmitters[i].Data == data)
                {
                    activeSoundEmitters[i].Stop();
                }
            }
        }
    }
}