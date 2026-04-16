using System;
using UnityEngine;

namespace SR_MXM
{
    public class ShardScript : MonoBehaviour
    {
        private int value = 1;
        


        private void OnTriggerEnter2D(Collider2D collision)
        {

            if (collision.GetComponentInParent<PlayerMovement>() != null)
            {
                GameManager._instance.AddShards(value);
                Destroy(this.gameObject);
            }
            
        }


    }
}

