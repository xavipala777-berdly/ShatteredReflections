using UnityEngine;
using UnityEngine.VFX;

namespace SR_MXM
{
    public class VFXManager : MonoBehaviour
    {
        public static VFXManager Instance;

        public Pool vfxPool;
        [SerializeField] private GameObject vfxPrefab;
        [SerializeField] private Transform vfxStorage;


        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            vfxPool = new Pool(vfxPrefab, 50, true, vfxStorage);
        }

        public VisualEffect GetVfx()
        {
            return vfxPool.Get().GetComponent<VisualEffect>();
        }

        public void ReturnVFX(VisualEffect v)
        {
            if (v.TryGetComponent<PooledVFX>(out PooledVFX m))
            {
                Debug.Log("Entra");
                vfxPool.Return(m);
            }
        }



        
         
    }
}
