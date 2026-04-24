

using UnityEngine;

namespace SR_MXM
{
    public class ShardScript : MonoBehaviour
    {
        [SerializeField] private int value = 1;

        [Header("Referencias")]
        [SerializeField] private ShardPoolController _parentPoolController;

        private void OnTriggerEnter2D(Collider2D collision)
        {
        
            if (collision.GetComponentInParent<PlayerMovement>() != null)
            {
      
                GameManager._instance.AddShards(value);

       
                if (_parentPoolController != null)
                {
                    _parentPoolController.ReturnToPool();
                }
                else
                {
              
                    transform.parent.gameObject.SetActive(false);
                }
            }
        }
    }
}