using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


namespace SR_MXM
{
    public class ShatterScreen : MonoBehaviour
    {
        [SerializeField] private List<Rigidbody2D> ll;

        private void Awake()
        {
            Vector2 explosion = new Vector3(0,0);
            foreach (Rigidbody2D fragment in ll)
            {
                Vector2 diff = (fragment.position - explosion).normalized;
                fragment.AddForceAtPosition(diff, explosion, ForceMode2D.Impulse);
            }
        }
    }
}
