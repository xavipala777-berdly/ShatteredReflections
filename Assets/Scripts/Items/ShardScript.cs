

using UnityEngine;

namespace SR_MXM
{
    public class ShardScript : MonoBehaviour
    {
        [SerializeField] private int value = 1;

        [Header("Referencias")]
        [SerializeField] private ShardPoolController _parentPoolController;

        [Header("Sound")]
        [SerializeField] SoundData _elementalFragsSFX;

        private void OnTriggerEnter2D(Collider2D collision)
        {
        
            if (collision.GetComponentInParent<PlayerMovement>() != null)
            {
                SoundManager.instance.CreateSound().WithSoundData(_elementalFragsSFX).WithRandomPitch().Play();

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