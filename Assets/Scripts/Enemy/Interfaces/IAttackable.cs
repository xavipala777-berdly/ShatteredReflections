using UnityEngine;

namespace SR_MXM
{
    
    public interface IAttackable
    {
        public void TakeDMG(int dmg);
        public void Die();
        public void TakeContinuousDMG(int times, float timeBetween, int dmg);
        public void ApplyEffect(ElementEffect effect);

    }


}
