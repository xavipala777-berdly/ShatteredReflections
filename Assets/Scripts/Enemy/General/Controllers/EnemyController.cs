using UnityEngine;

namespace SR_MXM
{
    public class EnemyController : MonoBehaviour, IAttackable
    {
        [Header("Movement Settings")]
        public float patrolSpeed = 2f;
        public float chaseSpeed = 4f;
        public float jumpForce = 8f;

        [Header("Detection & Raycasts")]
        public float visionRange = 6f;
        public float attackRange = 1.2f;
        public float wallDetectionDistance = 0.6f;
        public float groundDetectionDistance = 1f;

        public LayerMask mapLayer;
        public LayerMask visionLayer;

        [Header("References")]
        public Transform player;
        public Transform groundCheck;
        public Transform wallCheck;


        public Rigidbody2D rb { get; private set; }
        private FiniteStateMachine _fsm;

        private Animator _anim;

        public int facingDirection = 1;
        public bool isGrounded;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            _anim = GetComponent<Animator>();

            if (player == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    player = playerObj.transform;
                }
            }

            SetupFSM();
        }

        private void SetupFSM()
        {
            _fsm = new FiniteStateMachine();

            PatrolState patrol = new PatrolState(this);
            ChaseState chase = new ChaseState(this);
            AttackState attack = new AttackState(this, 1f);


            _fsm.AddTransitionWithCondition(patrol, chase, CanSeePlayer);


            _fsm.AddTransitionWithCondition(chase, attack, IsInAttackRange);
            // _fsm.AddTransitionWithCondition(chase, patrol, CannotSeePlayer);

            _fsm.AddTransitionWithCondition(attack, chase, attack.IsFinished);

            _fsm.SetState(patrol);
        }

        private void Update()
        {
            _fsm.Update();

            // Suelo sueloso?
            RaycastHit2D hitSuelo = Physics2D.Raycast(transform.position, Vector2.down, 1.2f, mapLayer);
            if (hitSuelo.collider != null)
            {
                isGrounded = true;
            }
            else
            {
                isGrounded = false;
            }
        }

        private void FixedUpdate()
        {
            _fsm.FixedUpdate();
        }


        //facilidad pq si no el animator tendria que ser publico y cada estado acceder a él
        public void SetAnimBool(string name, bool value)
        {
            if (_anim != null) _anim.SetBool(name, value);
        }

        public void SetAnimTrigger(string name)
        {
            if (_anim != null) _anim.SetTrigger(name);
        }

        // ==========================================
        // FUNCIONES DE LÓGICA (Devuelven bool para la FSM)
        // ==========================================

        public bool CanSeePlayer()
        {
            if (player == null) return false;


            float distToPlayer = Vector2.Distance(transform.position, player.position);

            if (distToPlayer <= visionRange)
            {

                bool estaDelante = false;
                if (facingDirection == 1 && player.position.x > transform.position.x) estaDelante = true;
                if (facingDirection == -1 && player.position.x < transform.position.x) estaDelante = true;

                if (estaDelante)
                {

                    Vector2 directionToPlayer = (player.position - transform.position).normalized;


                    RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToPlayer, visionRange, visionLayer);

                    if (hit.collider != null && hit.collider.CompareTag("Player"))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Auxiliar para ver si ya no puede verte
        public bool CannotSeePlayer()
        {
            bool veAlJugador = CanSeePlayer();

            if (veAlJugador == true)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool IsObstacleAhead()
        {
            Vector2 direction = Vector2.right * facingDirection;
            RaycastHit2D hit = Physics2D.Raycast(wallCheck.position, direction, wallDetectionDistance, mapLayer);

            if (hit.collider != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsGroundAhead()
        {
            RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundDetectionDistance, mapLayer);

            if (hit.collider != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsInAttackRange()
        {
            if (player == null)
            {
                return false;
            }

            float distance = Vector2.Distance(transform.position, player.position);

            if (distance <= attackRange)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // ==========================================
        // FUNCIONES DE ACCIÓN (Descomprimidas, sin =>)
        // ==========================================

        public void Move(float speed)
        {
            rb.linearVelocity = new Vector2(speed * facingDirection, rb.linearVelocity.y);
        }

        public void StopMoving()
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        public void Jump()
        {
            if (isGrounded == true)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }

        public void Flip()
        {
            facingDirection = facingDirection * -1;
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }

        public void FacePlayer()
        {
            if (player == null)
            {
                return;
            }

            if (player.position.x > transform.position.x && facingDirection == -1)
            {
                Flip();
            }
            else if (player.position.x < transform.position.x && facingDirection == 1)
            {
                Flip();
            }
        }

        private void OnDrawGizmos()
        {
            if (wallCheck == null || groundCheck == null)
            {
                return;
            }

            Gizmos.color = Color.red;
            Gizmos.DrawRay(wallCheck.position, Vector2.right * facingDirection * wallDetectionDistance);

            Gizmos.color = Color.blue;
            Gizmos.DrawRay(groundCheck.position, Vector2.down * groundDetectionDistance);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, visionRange);
        }

        public void TakeDMG(int dmg)
        {
            throw new System.NotImplementedException();
        }

        public void Die()
        {
            throw new System.NotImplementedException();
        }

        public void TakeContinuousDMG(int times, float timeBetween, int dmg)
        {
            throw new System.NotImplementedException();
        }

        public void ApplyEffect(ElementEffect effect)
        {
            throw new System.NotImplementedException();
        }
    }
}
   