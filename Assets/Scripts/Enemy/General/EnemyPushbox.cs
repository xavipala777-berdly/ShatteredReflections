using UnityEngine;

namespace SR_MXM
{
    public class EnemyPushbox : MonoBehaviour
    {
        public EnemyController parent { get; private set; }

        private void Awake()
        {
            parent = this.GetComponentInParent<EnemyController>();
        }

    }
}
