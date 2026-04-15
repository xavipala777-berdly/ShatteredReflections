using System;
using Unity.VisualScripting;
using UnityEngine;

namespace SR_MXM
{
    public class EnemyController : MonoBehaviour, IAttackable
    {
        

        [SerializeField]
        private normalEnemy_SO enemy_attributes;

    
        private float jumpForce;

        private float health;

        private float speedMultiplier = 1;

        private bool dead = false;

        private Color initialColor;

        [SerializeField] 
        private GameObject hitboxHijo;

        private Collider2D hurtbox;

        [SerializeField]
        private EnemyType enemyType;

        [SerializeField]
        private GameObject evilProjectilePrefab;
      



        private float visionRange;
        private float attackRange;
        private float wallDetectionDistance;
        private float groundDetectionDistance;

        private SpriteRenderer spriteRenderer;

        [SerializeField]
        private LayerMask mapLayer;

        [SerializeField]
        private LayerMask detectionLayer;

        [SerializeField]
        private LayerMask visionLayer;


        private Transform player;

        [SerializeField]
        private Transform groundCheck;

       
        public Transform wallCheck;


        private Rigidbody2D rb;
        private FiniteStateMachine _fsm;

        private Animator _anim;

        private int facingDirection = 1;
        private bool isGrounded;

        private Pool _projectilePool;

        

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            rb = GetComponent<Rigidbody2D>();
            _anim = GetComponent<Animator>();
            hurtbox = GetComponent<Collider2D>();

            if (player == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player"); //esto mejor diferente
                if (playerObj != null)
                {
                    player = playerObj.transform;
                }
            }

            if (enemyType == EnemyType.EVILMAGE)
            {
                _projectilePool = new Pool(evilProjectilePrefab, 15, expandable: true);
            }
            
            

            SetupFSM();
        }

        public int getFacing()
        {
            return facingDirection;
        }

        public bool getGrounded()
        {
            return isGrounded;
        }

        public float getSightRange()
        {
            return enemy_attributes.visionRange;
        }

        public void ChangeSpeed(float speedMulti)
        {
            speedMultiplier = speedMulti;
            
 
        }



        public void ChangeColor(Color col)
        {
         
            spriteRenderer.color += col;

        }

        public Transform GetPlayerTransform()
        {
            return player;
        }

        public void ReturnColor()
        {
            spriteRenderer.color = initialColor;
        }
        public void ReturnToNormalSpeed()
        {
            speedMultiplier = 1;
   
        }

        public void SetPlayer(Transform t)
        {
            player = t;
        }

        private void Start()
        {
            initialColor = spriteRenderer.color;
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

            if (enemyType != EnemyType.EVILMAGE)
            {
                AttackState attack = new AttackState(this, 1f, enemy_attributes);
                _fsm.AddTransitionWithCondition(attack, chase, attack.IsFinished);
                _fsm.AddTransitionWithCondition(chase, attack, IsInAttackRange);
            }
            

            _fsm.AddTransitionWithCondition(patrol, chase, CanSeePlayer);
           // _fsm.AddTransitionWithCondition(chase, patrol, CannotSeePlayer);


            if (enemyType == EnemyType.EVILMAGE)
            {
                AttackShootState attackShoot = new AttackShootState(this, 1f, enemy_attributes, this.transform, player, _projectilePool);

        
                _fsm.AddTransitionWithCondition(chase, attackShoot, IsInAttackRange);

              
                _fsm.AddTransitionWithCondition(attackShoot, chase, () => !IsInAttackRange());
            }

            _fsm.SetState(patrol);
        }

        private void Update()
        {
            _fsm.Update();

            // Suelo sueloso?
            RaycastHit2D hitSuelo = Physics2D.Raycast(transform.position, Vector2.down, enemy_attributes.groundDetectionDistance, mapLayer);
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
            if (_anim != null)
            {
                _anim.SetBool(name, value);
            }
        }

        public void SetAnimTrigger(string name)
        {
            if (_anim != null)
            {
                _anim.SetTrigger(name);
            }
        }


        public bool CanSeePlayer()
        {
            Collider2D col = Physics2D.OverlapCircle(transform.position, visionRange, visionLayer);

            if (col != null && col.TryGetComponent<PlayerMovement>(out PlayerMovement playerFound))
            {
                float playerX = col.transform.position.x;
                float enemyX = transform.position.x;

                bool estaDelante = (facingDirection == 1 && playerX > enemyX) ||
                                   (facingDirection == -1 && playerX < enemyX);

                if (estaDelante)
                {
                    // Usamos Linecast: traza una línea directa desde el enemigo hasta el jugador.
                    // Si choca con mapLayer en ese trayecto, devuelve el golpe.
                    // ¡Nos ahorramos calcular Vector2.Distance y .normalized!
                    RaycastHit2D hit = Physics2D.Linecast(transform.position, col.transform.position, mapLayer);

                    // Si es null, no hay pared de por medio
                    if (hit.collider == null)
                    {
                        player = col.transform;
                        return true;
                    }
                }
            }

            // Si llegamos hasta aquí, es porque está fuera de rango, detrás nuestro, o hay una pared.
            player = null;
            return false;
        }

        public bool CannotSeePlayer()
        {
            return !CanSeePlayer();
        }

       

        public void ClearPlayer()
        {
            player = null;
        }

      

        public bool IsObstacleAhead()
        {
            if (this == null || wallCheck == null || groundCheck == null)
            {
                return false;
            }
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
            if (Physics2D.Raycast(groundCheck.position, Vector2.down, groundDetectionDistance, mapLayer)){
                return true;
            }
            else
            {
               
                return false;
            }


               
            
        }

        public bool IsInAttackRange()
        {
          
            if ((Physics2D.OverlapCircle(transform.position, attackRange, visionLayer)) != null)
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
            if (!dead)
            {
                rb.linearVelocity = new Vector2((speed * speedMultiplier) * facingDirection, rb.linearVelocity.y);
            }
            

   
        }

        public void StopMoving()
        {
            rb.linearVelocity = new Vector2(0, 0);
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

          //  Gizmos.color = Color.yellow;
           // Gizmos.DrawWireSphere(transform.position, visionRange);
        }

        public void TakeDMG(int dmg)
        {

            this.health -= dmg;
            SetAnimTrigger("hurt");
            checkIsDead();
        }

        public void Die()
        {
            dead = true;
       
            StopMoving();
            hurtbox.enabled = false;
            ReturnColor();
            SetAnimTrigger("die");
            
            
            hitboxHijo.SetActive(false);
            Destroy(this.gameObject, enemy_attributes.deathAnimDelay);
        }

      

        public void ApplyEffect(ElementEffect effect)
        {
            effect.Apply(this);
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
    public enum EnemyType
        {
            DAVID,
            CAVEBENT,
            EVILMAGE
        }
}
   