using UnityEngine;

namespace SR_MXM
{
    [CreateAssetMenu(fileName = "SO_David", menuName = "Scriptable Objects/Enemies/Normal Enemy")]
    public class normalEnemy_SO : ScriptableObject
    {
        
        [SerializeField] private float _patrolSpeed;
        public float patrolSpeed => _patrolSpeed;

        [SerializeField] private float _chaseSpeed;
        public float chaseSpeed => _chaseSpeed;

        [SerializeField] private float _jumpForce;
        public float jumpForce => _jumpForce;

        [SerializeField] private int _health;
        public int health => _health;

        [SerializeField] private int _damage;
        public int damage => _damage;

        [SerializeField] private float _visionRange;
        public float visionRange => _visionRange;

        [SerializeField] private float _attackRange;
        public float attackRange => _attackRange;

        [SerializeField] private float _wallDetectionDistance;
        public float wallDetectionDistance => _wallDetectionDistance;

        [SerializeField] private float _groundDetectionDistance;
        public float groundDetectionDistance => _groundDetectionDistance;

        [SerializeField] private float _deathAnimDelay;
        public float deathAnimDelay => _deathAnimDelay;

        [SerializeField] private float _maxShardsToDrop;
        public float maxShardsToDrop => _maxShardsToDrop;

        [SerializeField] private float _minShardsToDrop;
        public float minShardsToDrop => _minShardsToDrop;

        [SerializeField] private float _abilityDelayMin;
        public float abilityDelayMin => _abilityDelayMin;

        [SerializeField] private float _abilityDelayMax;
        public float abilityDelayMax => _abilityDelayMax;

        [SerializeField] private float _attackProb;
        public float attackProb => _attackProb;












    }
}

