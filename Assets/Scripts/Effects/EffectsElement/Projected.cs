using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace SR_MXM
{
    [Serializable]
    public class Projected : ElementEffect
    {
        [Header("Main config")]
        [SerializeField] private float freezeDuration = 1.0f;

        public override async Task Apply(IAttackable target)
        {
            if (target is not MonoBehaviour b) return;

            var animator = b.GetComponent<Animator>();
            var rb = b.GetComponent<Rigidbody2D>();
            var enemy = b.GetComponent<EnemyController>();
            var renderer = b.GetComponent<SpriteRenderer>();

            //guardamos el estado del principio
            float originalAnimSpeed = 1f;

            if (animator != null)
            {
                animator.speed = 0;
            }
            if (enemy != null) {
                enemy.ChangeSpeed(0); 
            }

            bool wasKinematic = false;
            //le ponempos para que visualmente se vea como más un papel o similar
            if(b.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Kinematic)
            {                
                b.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            }
            else
            {
                wasKinematic = true;
            }
            enemy.ChangeColor(new Color(0.7f, 0.8f, 1f, 0.8f));
            await Awaitable.WaitForSecondsAsync(freezeDuration);
            if (!wasKinematic)
            {
                b.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            }
            animator.speed = originalAnimSpeed;

            if (b == null) return; //por si acaso el enemigo ha muerto

            enemy.ReturnToNormalSpeed();
            enemy.ReturnColor();
        }
    }
}
