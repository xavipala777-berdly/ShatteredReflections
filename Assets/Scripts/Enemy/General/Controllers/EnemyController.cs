using UnityEngine;

namespace SR_MXM
{
    public class EnemyController : MonoBehaviour, IAttackable
    {
        [SerializeField]
        private normalEnemy_SO enemy_attributes;

    
        private float patrolSpeed;

        private float chaseSpeed;
        private float jumpForce;

        private float health;



        private float visionRange;
        private float attackRange;
        private float wallDetectionDistance;
        private float groundDetectionDistance;

        

        public LayerMask mapLayer;
        public LayerMask visionLayer;

     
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
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player"); //esto mejor diferente
                if (playerObj != null)
                {
                    player = playerObj.transform;
                }
            }



            

            SetupFSM();
        }

        public void Init()
        {
           

        }

        private void Start()
        {
            patrolSpeed = enemy_attributes.patrolSpeed;
            chaseSpeed = enemy_attributes.chaseSpeed;
            jumpForce = enemy_attributes.jumpForce;
            health = enemy_attributes.health;

            visionRange = enemy_attributes.visionRange;
            attackRange = enemy_attributes.attackRange;
            wallDetectionDistance = enemy_attributes.wallDetectionDistance;
            groundDetectionDistance = enemy_attributes.groundDetectionDistance;
        }

        private void SetupFSM()
        {
            _fsm = new FiniteStateMachine();

            PatrolState patrol = new PatrolState(this, enemy_attributes);
            ChaseState chase = new ChaseState(this, enemy_attributes);
            AttackState attack = new AttackState(this, 1f, enemy_attributes);


            _fsm.AddTransitionWithCondition(patrol, chase, CanSeePlayer);

            _fsm.AddTransitionWithCondition(chase, attack, IsInAttackRange);
            // _fsm.AddTransitionWithCondition(chase, patrol, CannotSeePlayer);

            _fsm.AddTransitionWithCondition(attack, chase, attack.IsFinished);

            /*if (enemyType == EnemyType.Cabreado)
            {
                AttackState attack = new AttackState(this, 1f, enemy_attributes);
                _fsm.AddTransitionWithCondition(attack, Ataque1, attack.IsFinished);
                _fsm.AddTransitionWithCondition(Ataque1, attack, attack.IsFinished);


            }*/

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

   
        public bool CanSeePlayer()
        {
            if (player == null) return false;


            float distToPlayer = Vector2.Distance(transform.position, player.position);

            Debug.Log(distToPlayer + " de" + visionRange);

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
                Debug.Log("ME PICAN LOS COCOSSS");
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
            this.health -= dmg;
            checkIsDead();
        }

        public void Die()
        {
            Destroy(this.gameObject);
        }

        public void TakeContinuousDMG(int times, float timeBetween, int dmg)
        {
            throw new System.NotImplementedException();
        }

        public void ApplyEffect(ElementEffect effect)
        {
            throw new System.NotImplementedException();
        }

        private void checkIsDead()
        {
            if (health <= 0)
            {
                health = 0;
                Die();
            }
        }
    }
}
   