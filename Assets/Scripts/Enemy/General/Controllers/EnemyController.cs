using NaughtyAttributes;
using PrimeTween;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace SR_MXM
{
    public class EnemyController : MonoBehaviour, IAttackable, ICulleable
    {
        public static List<int> killedIds = new();
        public static int nextId = 0;
        public int id;


        [SerializeField]
        private normalEnemy_SO enemy_attributes;

        [ShowIf("isNotBoss")]
        [SerializeField]
        private EnemyAttackHit _attackHitbox;

        [ShowIf("isNotBoss")]
        [SerializeField]
        private Vector2 wallCheckSize = new Vector2(0.2f, 1f);


        private float health;

        private float speedMultiplier = 1;

        private bool dead = false;

        private Color initialColor;

        [ShowIf("isNotBoss")]
        [SerializeField]
        private GameObject hitboxHijo;

        private Collider2D hurtbox;

        [SerializeField]
        private EnemyType enemyType;

        [ShowIf("enemyType", EnemyType.EVILMAGE)]
        [SerializeField] private GameObject evilProjectilePrefab;


        private SpriteRenderer spriteRenderer;

        [ShowIf("isNotBoss")]
        [SerializeField]
        private LayerMask groundLayer;

        [ShowIf("isNotBoss")]
        [SerializeField]
        private LayerMask wallLayer;


        [SerializeField]
        private LayerMask playerLayer;


        private Transform player;
        private PlayerMovement pjMove;

        [ShowIf("isNotBoss")]
        [SerializeField]
        private Transform groundCheck;

        [ShowIf("isNotBoss")]
        [SerializeField]
        private Transform wallCheck;

        private bool isPerformingAttack = false;

        [Header("Boss Settings")]
        [ShowIf("isBoss")]
        public Vector2 bossAreaCenter;
        [ShowIf("isBoss")]
        public Vector2 bossAreaSize = new Vector2(20f, 10f);
        [ShowIf("isBoss")]
        [SerializeField] private GameObject portalPrefab;

        [ShowIf("isBoss")]
        [SerializeField] private GameObject laserPrefab;
        [ShowIf("isBoss")]
        [SerializeField] private GameObject rotationLaserPrefab;
        [ShowIf("isBoss")]
        [SerializeField] private GameObject giantLaserPrefab;

        [SerializeField]
        private DoorTrigger dTrigger;
        [SerializeField]
        private Transform phase1SpawnPoint;

        [Header("Sound")]
        [SerializeField] private SoundData _hurtSFX;

        [ShowIf("enemyType", EnemyType.DAVID)]
        [SerializeField] private SoundData _davidAttackSFX;

        [ShowIf("enemyType", EnemyType.CAVEBENT)]
        [SerializeField] private SoundData _cavebentAttackSFX;

        [ShowIf("enemyType", EnemyType.HELLHOUND)]
        [SerializeField] private SoundData _hellhoundAttackSFX;

        [ShowIf("enemyType", EnemyType.PHANTOM)]
        [SerializeField] private SoundData _phantomSpawnSFX;
        [ShowIf("enemyType", EnemyType.PHANTOM)]
        [SerializeField] private SoundData _phantomDespawnSFX;
        [ShowIf("enemyType", EnemyType.PHANTOM)]
        [SerializeField] private SoundData _phantomAttackSFX;

        [ShowIf("enemyType", EnemyType.EVILMAGE)]
        [SerializeField] private SoundData _mageShootSFX;

        [ShowIf("isBoss")]
        [SerializeField] private SoundData _stompSFX;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _chargeGiantBeamSFX;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _giantBeamSFX;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _rotatingBeamSFX;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _smallBeamSFX;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _mirrorSFX;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _tpSFX;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _bossFase1Music;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _bossFase2Music;
        [ShowIf("isBoss")]
        [SerializeField] private SoundData _secondPhaseSFX;

        [Header("Debug Controls")]
        [ShowIf("isBoss")]
        [SerializeField] private bool debugTriggerPhase2;

        private bool doubleDmg = false;

        private bool _bossStarted = false; // primer Trigger/fase
        private bool _phase2Activated = false; // segundo Trigger/fase 
        private bool _hasReachedHalfHealth = false;

        private Rigidbody2D rb;
        private FiniteStateMachine _fsm;

        private Animator _anim;

        private int facingDirection = 1;
        private bool isGrounded;

        private Pool _projectilePool;

        private float habilityCooldownTimer = 0f;

        private float defaultGravity;

        private bool _phase2IntroDone = false;

        private bool isCulled;

        private bool canUseAbilityCached = false;

        private BossAttackType _lastAttack;

        private BossAttackType currentAttack;

        [ShowIf("isNotBoss")]
        public Transform PoolShards;


        public static event Action<float, int> updateBossHp;

        private bool _halfHealthResetDone = false;

        [SerializeField] private ParticleSystem _particlesShattered;

        [ColorUsage(true, true)]
        public Color hitColor;


        [Header("Background Event Settings")]
        [ShowIf("isBoss")]
        [SerializeField] private float backgroundChangeInterval = 20f;
        private float _bgChangeTimer;


        private Tween _hitColorTween;
        private Tween _hitScaleTween;

        [ShowIf("isBoss")]
        [SerializeField] private MissatgeGlobal _eventFase2;
        [ShowIf("isBoss")]
        [SerializeField] private MissatgeGlobal _eventChangeBackground;
        [ShowIf("isBoss")]
        [SerializeField] private Vector2 spawnPoint2ndPhase;

        [Header("Boss Phase Data")]
        [ShowIf("isBoss")]
        [SerializeField] private BossPhase_SO phase1Data;
        [ShowIf("isBoss")]
        [SerializeField] private BossPhase_SO phase2Data;

        [ShowIf("isBoss")]
        [SerializeField] private MissatgeGlobal _eventEndBoss;

        private BossPhase_SO _currentPhaseSO;

        private float _nextFlipTime;
        [SerializeField] private float flipCooldown = 0.25f;

        public bool IsChainActive = false;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            rb = GetComponent<Rigidbody2D>();
            _anim = GetComponent<Animator>();
            hurtbox = GetComponent<Collider2D>();

            if (enemyType == EnemyType.EVILMAGE)
            {
                _projectilePool = new Pool(evilProjectilePrefab, 15, expandable: true, this.transform);
            }

            if (enemyType == EnemyType.BOSS)
            {
                bossAreaCenter = transform.position;
            }



            SetupFSM();
        }

        private void OnEnable()
        {
            PlayerStats.OnPLayerDead += DetenerMusicaPorMuerte;

        }

        private void OnDisable()
        {
            PlayerStats.OnPLayerDead -= DetenerMusicaPorMuerte;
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

        public BossAttackType GetCurrentAttack()
        {
            return currentAttack;
        }

        public EnemyType GetType()
        {
            return enemyType;
        }

        public bool getCanUseAbilityCached()
        {
            return canUseAbilityCached;
        }

        public bool hasDied()
        {
            return dead;
        }

        public void ChangeSpeed(float speedMulti)
        {
            speedMultiplier = speedMulti;


        }

        public void ChangeDamage(float dmgMulti)
        {
            if (_attackHitbox != null)
            {
                _attackHitbox.SetMultiplier(dmgMulti);
            }
        }

        public void ReturnToNormalDamage()
        {
            if (_attackHitbox != null)
            {
                _attackHitbox.SetMultiplier(1f);
            }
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
            if (enemyType == EnemyType.BOSS)
            {
                Debug.Log($"[DEBUG] Start del Boss ejecutado. ¿Soy Boss?: {enemyType == EnemyType.BOSS}, ¿Tengo trigger?: {dTrigger != null}");

            }
            initialColor = spriteRenderer.color;
            health = enemy_attributes.health;
            defaultGravity = rb.gravityScale;

            if (enemyType == EnemyType.BOSS)
            {
                _currentPhaseSO = phase1Data;

                if (_currentPhaseSO != null) bossAreaSize = _currentPhaseSO.areaSize;

                if (dTrigger != null) dTrigger.OnPlayerEnterInRoom += StartPhase1;
            }
        }

        private void StartPhase1()
        {
            Debug.Log("Iniciando Boss.");
            this.transform.position = phase1SpawnPoint.position;
            bossAreaCenter = phase1SpawnPoint.position;
            bossAreaSize = _currentPhaseSO.areaSize;
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_bossFase1Music).Play();

            _bossStarted = true;
        }

        private void SetupFSM() //Creació de Maquina d'estats per a cada enemic
        {
            _fsm = new FiniteStateMachine();


            if (enemyType != EnemyType.PHANTOM && enemyType != EnemyType.BOSS) //segons el tipus d'enemic, compten amb uns estats o altres
            {

                PatrolState patrol = new PatrolState(this, enemy_attributes);

                ChaseState chase = new ChaseState(this, enemy_attributes);

                if (enemyType != EnemyType.EVILMAGE && enemyType != EnemyType.HELLHOUND)
                {
                    AttackState attack = new AttackState(this, 1f, enemy_attributes, _cavebentAttackSFX, _davidAttackSFX);
                    _fsm.AddTransitionWithCondition(attack, chase, attack.IsFinished);
                    //per fer el flux entre estats, s'especifica de quin estat a quin estat va, i la condicio per fer el canvi
                    _fsm.AddTransitionWithCondition(chase, attack, IsInAttackRange);
                }


                if (enemyType != EnemyType.HELLHOUND)
                {
                    _fsm.AddTransitionWithCondition(patrol, chase, CanSeePlayer);

                }


                if (enemyType == EnemyType.EVILMAGE)
                {
                    AttackShootState attackShoot = new AttackShootState(this, 1f, enemy_attributes, this.transform, player, _projectilePool, _mageShootSFX);


                    _fsm.AddTransitionWithCondition(chase, attackShoot, IsInAttackRange);


                    _fsm.AddTransitionWithCondition(attackShoot, chase, () => !IsInAttackRange());
                }

                if (enemyType == EnemyType.CAVEBENT)
                {
                    AbilityAttackState hability = new AbilityAttackState(this);


                    _fsm.AddTransitionWithCondition(chase, hability, CanUseHability);


                    _fsm.AddTransitionWithCondition(hability, chase, hability.IsFinished);
                }

                if (enemyType == EnemyType.HELLHOUND)
                {
                    WarningState warning = new WarningState(this, 1f);
                    ChargeState charge = new ChargeState(this, enemy_attributes, 3f, _hellhoundAttackSFX);


                    _fsm.AddTransitionWithCondition(patrol, warning, CanSeePlayer);


                    _fsm.AddTransitionWithCondition(warning, charge, warning.IsFinished);


                    _fsm.AddTransitionWithCondition(charge, patrol, charge.HasHitObstacle);
                }

                _fsm.SetState(patrol);
            }
            else if (enemyType == EnemyType.PHANTOM)
            {
                IdleState idle = new IdleState(this);
                HauntingState haunt = new HauntingState(this, enemy_attributes, _phantomDespawnSFX, _phantomSpawnSFX, _phantomAttackSFX);


                _fsm.AddTransitionWithCondition(idle, haunt, CanSeePlayer);


                _fsm.SetState(idle);
            }
            else //si es el boss
            {




                BossIdleState idle = new BossIdleState(this, portalPrefab);
                BossFlyState fly = new BossFlyState(this, portalPrefab, laserPrefab, _mirrorSFX, _smallBeamSFX);
                BossSlamAttackState slam = new BossSlamAttackState(this, _stompSFX);
                BossRotatingBeamState rotateBeam = new BossRotatingBeamState(this, rotationLaserPrefab, spriteRenderer, _tpSFX, _rotatingBeamSFX);
                BossGiantBeamState giantBeam = new BossGiantBeamState(this, giantLaserPrefab, _giantBeamSFX, _chargeGiantBeamSFX, _tpSFX);
                BossWaitState phase2Wait = new BossWaitState(2f);
                BossChangeBackgroundState changeBg = new BossChangeBackgroundState(3f, _eventChangeBackground);


                _fsm.AddTransitionWithCondition(idle, fly, IsPhase1Active);
                _fsm.AddTransitionWithCondition(fly, slam, CanDoSlamAttack);
                _fsm.AddTransitionWithCondition(slam, fly, slam.IsFinished);


                _fsm.AddAnyTransition(idle, (Func<bool>)ShouldEnterHalfHealthPhase);

                _fsm.AddAnyTransition(phase2Wait, (Func<bool>)(() => _phase2Activated && !_phase2IntroDone && !(_fsm.CurrentState is BossWaitState)));

                _fsm.AddTransitionWithCondition(phase2Wait, fly, () =>
                {
                    if (phase2Wait.IsFinished())
                    {
                        _phase2IntroDone = true;
                        return true;
                    }
                    return false;
                });


                _fsm.AddTransitionWithCondition(fly, rotateBeam, () =>
                    _phase2Activated && canUseAbilityCached && currentAttack == BossAttackType.RotatingBeam);

                _fsm.AddTransitionWithCondition(fly, giantBeam, () =>
                    _phase2Activated && canUseAbilityCached && currentAttack == BossAttackType.GiantBeam);


                _fsm.AddTransitionWithCondition(rotateBeam, fly, rotateBeam.IsFinished);
                _fsm.AddTransitionWithCondition(giantBeam, fly, giantBeam.IsFinished);


                _fsm.AddTransitionWithCondition(fly, changeBg, () =>
                {

                    if (_phase2Activated && _bgChangeTimer >= backgroundChangeInterval)
                    {
                        _bgChangeTimer = 0;
                        return true;
                    }
                    return false;
                });

                _fsm.AddTransitionWithCondition(changeBg, fly, changeBg.IsFinished);

                _fsm.SetState(idle);

            }


        }

        private bool active;
        public bool enemyIsActive => active;

        private void Update()
        {
            if (_fsm.CurrentState is BossIdleState idleState && idleState.IsTransitioning())
            {
                return;
            }
            _fsm.Update();

            
            if (habilityCooldownTimer > 0)
            {
                habilityCooldownTimer -= Time.deltaTime;
            }


            if (_phase2Activated && !(_fsm.CurrentState is BossChangeBackgroundState))
            {
                _bgChangeTimer += Time.deltaTime;
            }



            RaycastHit2D hitSuelo = Physics2D.Raycast(transform.position, Vector2.down, enemy_attributes.groundDetectionDistance, groundLayer);
            isGrounded = hitSuelo.collider != null;


            if (enemyType == EnemyType.BOSS && player == null)
            {
                CanSeePlayer();
            }

            if (enemyType == EnemyType.BOSS && player != null)
            {

                if (!canUseAbilityCached && habilityCooldownTimer <= 0f)
                {
                    currentAttack = ChooseBossAttack();
                    canUseAbilityCached = true;

                }
            }

        }

        private void FixedUpdate()
        {
            _fsm.FixedUpdate();
        }

        public bool CanUseHability()
        {
            if (habilityCooldownTimer > 0f) return false;
            if (player == null) return false;

            float probability = enemy_attributes.attackProb;
            if (enemyType != EnemyType.BOSS && !isGrounded) return false;

            float roll = Random.Range(0, 100);

            if (roll < probability)
            {

                return true;
            }

            return false;
        }




        public void ConsumeAbility()
        {
            canUseAbilityCached = false;
        }





        private BossAttackType ChooseBossAttack()
        {
            if (_currentPhaseSO == null || _currentPhaseSO.ataquesDisponibles.Count == 0)
            {
                Debug.LogWarning("No hay ataques en el SO");
                return BossAttackType.Slam;
            }

            var listaAtaques = _currentPhaseSO.ataquesDisponibles;


            if (listaAtaques.Count <= 1)
            {
                return listaAtaques[0];
            }

            BossAttackType selectedAttack;
            int safetyBreak = 0;

            do //para no repetir ataques y vuelva a hacer el Random
            {
                int index = Random.Range(0, listaAtaques.Count);
                selectedAttack = listaAtaques[index];
                safetyBreak++;
            }
            while (selectedAttack == _lastAttack && safetyBreak < 10);


            _lastAttack = selectedAttack;
            return selectedAttack;
        }

        [ContextMenu("Forzar Fase 2")]
        public void TriggerPhase2()
        {
            if (_phase2Activated) return;

            _phase2Activated = true;
            _hasReachedHalfHealth = true;
            _currentPhaseSO = phase2Data;




            if (_currentPhaseSO != null)
            {
                bossAreaSize = _currentPhaseSO.areaSize;
            }





        }

        public void TPBossToPhase2()
        {
            bossAreaCenter = spawnPoint2ndPhase;
            transform.position = new Vector2(spawnPoint2ndPhase.x, spawnPoint2ndPhase.y + 5);
        }
        public void TPPlayerToPhase2()
        {
            if (player != null && pjMove != null) pjMove.TPPlayer(spawnPoint2ndPhase);
            SoundManager.instance.StopSound(_bossFase1Music);
            SoundManager.instance.CreateSound().WithSoundData(_bossFase2Music).Play();
        }

        public void ChangeCameraToPhase2()
        {
            _eventFase2?.Raise();
        }

        private void OnValidate()
        {
            if (debugTriggerPhase2)
            {
                debugTriggerPhase2 = false;
                TriggerPhase2();
            }
        }

        private bool ShouldEnterHalfHealthPhase()
        {

            if (_hasReachedHalfHealth && !_halfHealthResetDone)
            {

                if (!(_fsm.CurrentState is BossIdleState))
                {
                    _halfHealthResetDone = true;



                    return true;
                }
            }
            return false;
        }


        private bool IsPhase1Active()
        {
            return _bossStarted && !_hasReachedHalfHealth;
        }

        private bool CanDoSlamAttack()
        {
            return canUseAbilityCached && currentAttack == BossAttackType.Slam && !_hasReachedHalfHealth;
        }

        public void SetPerformingAttack(bool value)
        {
            isPerformingAttack = value;
        }

        public bool IsPerformingAttack()
        {
            return isPerformingAttack;
        }

        public bool IsOnSecondPhase()
        {
            return _hasReachedHalfHealth;
        }



        public void ForceNextAttack()
        {
            currentAttack = ChooseBossAttack();
            canUseAbilityCached = true;
        }


        public void ResetHabilityTimer()
        {

            float min = _currentPhaseSO != null ? _currentPhaseSO.cooldownMin : 2f;
            float max = _currentPhaseSO != null ? _currentPhaseSO.cooldownMax : 4f;
            habilityCooldownTimer = Random.Range(min, max);
        }



        public void JumpTowardsPlayer()
        {
            if (player == null) return;

            FacePlayer();

            float forceX = enemy_attributes.chaseSpeed * 3f * facingDirection;


            float forceY = enemy_attributes.jumpForce * 2f;


            rb.gravityScale = defaultGravity * 3f;

            rb.linearVelocity = new Vector2(forceX, forceY);

            FacePlayer();

        }


        public void ResetGravity()
        {
            rb.gravityScale = defaultGravity;
        }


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

            if (enemyType == EnemyType.BOSS) //con que estés en el area ya se activa
            {
                Collider2D[] col = Physics2D.OverlapCircleAll(transform.position, enemy_attributes.visionRange, playerLayer);

                if (col.Length > 0)
                {

                    foreach (var item in col)
                    {
                        if (item.TryGetComponent<PlayerMovement>(out PlayerMovement pj))
                        {
                            Debug.Log("EsPlayerMovement");
                            pjMove = pj;
                            pjMove.transform.position = item.transform.position;

                        }

                    }


                    player = col[0].transform;
                    return true;
                }

                player = null;
                return false;
            }


            Collider2D[] colNormal = Physics2D.OverlapCircleAll(transform.position, enemy_attributes.visionRange, playerLayer);

            if (colNormal.Length <= 0)
            {
                return false;
            }

            foreach (Collider2D colo in colNormal)
            {
                if (colo != null && colo.TryGetComponent<PlayerMovement>(out PlayerMovement playerFound))
                {
                    if (enemyType == EnemyType.PHANTOM) //con el phantom no hace falta que estés delante
                    {
                        RaycastHit2D hit = Physics2D.Linecast(transform.position, colo.transform.position, groundLayer);

                        if (hit.collider == null)
                        {
                            player = colo.transform;
                            return true;
                        }
                    }

                    float playerX = colo.transform.position.x;
                    float enemyX = transform.position.x;

                    bool estaDelante = false;

                    if (facingDirection == 1 && playerX > enemyX)
                    {
                        estaDelante = true;
                    }
                    else if (facingDirection == -1 && playerX < enemyX)
                    {
                        estaDelante = true;
                    }

                    if (estaDelante)
                    {
                        RaycastHit2D hit = Physics2D.Linecast(transform.position, colo.transform.position, groundLayer);

                        if (hit.collider == null)
                        {
                            player = colo.transform;
                            return true;
                        }
                    }
                }
            }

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


        //public void TriggerPhase2() 
        //{
        //    _phase2Activated = true;
        //} 

        public bool IsObstacleAhead()
        {
            if (this == null || wallCheck == null || groundCheck == null)
            {
                return false;
            }

            Vector2 direction = Vector2.right * facingDirection;


            RaycastHit2D hit = Physics2D.BoxCast(wallCheck.position, wallCheckSize, 0f, direction, enemy_attributes.wallDetectionDistance, wallLayer);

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
            if (Physics2D.Raycast(groundCheck.position, Vector2.down, enemy_attributes.groundDetectionDistance, groundLayer))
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
            if (dead)
            {
                return false;
            }
            if ((Physics2D.OverlapCircle(transform.position, enemy_attributes.attackRange, playerLayer)) != null)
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
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, enemy_attributes.jumpForce);
            }
        }


        public float GetMinX() => bossAreaCenter.x - bossAreaSize.x / 2;
        public float GetMaxX() => bossAreaCenter.x + bossAreaSize.x / 2;
        public float GetMinY() => bossAreaCenter.y - bossAreaSize.y / 2;
        public float GetMaxY() => bossAreaCenter.y + bossAreaSize.y / 2;

        public void Flip()
        {
            
            if (Time.time < _nextFlipTime) return;

            _nextFlipTime = Time.time + flipCooldown;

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

            if (enemyType == EnemyType.BOSS)
            {
                Gizmos.color = Color.yellow;


                Vector2 center = Application.isPlaying ? bossAreaCenter : (Vector2)transform.position;

                Gizmos.DrawWireCube(center, bossAreaSize);
                Gizmos.DrawWireSphere(transform.position, enemy_attributes.visionRange);
            }


            if (wallCheck != null && enemy_attributes != null)
            {
                Gizmos.color = Color.red;
                Vector3 wallEndPos = wallCheck.position + (Vector3.right * facingDirection * enemy_attributes.wallDetectionDistance);
                Gizmos.DrawWireCube(wallEndPos, wallCheckSize);
            }

            if (groundCheck != null && enemy_attributes != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawRay(groundCheck.position, Vector2.down * enemy_attributes.groundDetectionDistance);
            }
        }


        public void TakeDMG(int dmg)
        {
            if (dead) return;

            if (doubleDmg)
            {
                _particlesShattered.Play();
                dmg *= 2;
                doubleDmg = false;
            }

            this.health -= dmg;
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_hurtSFX).Play();
            if (enemyType == EnemyType.BOSS)
            {
                updateBossHp?.Invoke(this.health, enemy_attributes.health);
                _hitColorTween.Stop();
                _hitColorTween = Tween.Color(this.spriteRenderer, startValue: hitColor, endValue: Color.white, 0.5f);

                if (!_hasReachedHalfHealth && health <= enemy_attributes.health * 0.5f)
                {
                    TriggerPhase2();
                }
            }


            _hitScaleTween.Stop();


            transform.localScale = new Vector3(facingDirection, 1f, 1f);

            if (!isCulled && !(_fsm.CurrentState is BossIdleState idle && idle.IsTransitioning()))
            {

                _hitScaleTween = Tween.PunchScale(transform, new Vector3(0.2f * facingDirection, -0.4f, 0f), 0.3f);
            }


            if (enemyType != EnemyType.BOSS) SetAnimTrigger("hurt");

            checkIsDead();
        }

        public void DoubleDMG(bool toggle)
        {
            doubleDmg = toggle;
        }
        public void Die()
        {
            if (dead)
            {
                return;
            }
            dead = true;

            StopMoving();
            hurtbox.enabled = false;
            ReturnColor();
            SetAnimTrigger("die");
            DropShards();
            if (hitboxHijo != null && EnemyType.BOSS != enemyType)
            {
                hitboxHijo.SetActive(false);
            }
            killedIds.Add(this.id);
            if (enemyType != EnemyType.BOSS)
            {
                Destroy(this.gameObject, enemy_attributes.deathAnimDelay);
            }
            else
            {
               // _eventEndBoss?.Raise();
                SoundManager.instance.StopSound(_bossFase2Music);


                Tween.StopAll();
                GameManager._instance.setInGame(false);
                SceneManager.LoadScene("Ending");
            }//En este caso como es el unico boss se queda asi, pero en el videojogo rial deberiamos ir a otro mundo
        }


        private void DropShards()
        {
            int shards = (int)Random.Range(enemy_attributes.minShardsToDrop, enemy_attributes.maxShardsToDrop);

            for (int i = 0; i < shards; i++)
            {

                GameObject shardObj = GameManager._instance.GetShardFromPool();
                shardObj.transform.position = this.transform.position;


                ShardPoolController shardController = shardObj.GetComponent<ShardPoolController>();
                if (shardController != null)
                {
                    shardController.Init();
                }


                float randomX = Random.Range(-4f, 4f);
                float randomY = Random.Range(5f, 9f);

                Rigidbody2D shardRb = shardObj.GetComponentInChildren<Rigidbody2D>();
                if (shardRb != null)
                {

                    shardRb.linearVelocity = Vector2.zero;
                    shardRb.AddForce(new Vector2(randomX, randomY), ForceMode2D.Impulse);
                }
            }
        }

        private void checkIsDead()
        {
            if (health <= 0)
            {
                health = 0;
                Die();
            }
        }
        private void DetenerMusicaPorMuerte()
        {
            SoundManager.instance.StopSound(_bossFase1Music);
            SoundManager.instance.StopSound(_bossFase2Music);
        }
        public void setCulled(bool culled)
        {
            isCulled = culled;
        }

        public bool getCulled()
        {
            return isCulled;
        }

        //Encontrar al un enemigo que estè más cerca
        public EnemyController GetClosestNeighbor(float radius)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);
            EnemyController closeEn = null;
            float closeDis = Mathf.Infinity;

            foreach (Collider2D col in colliders)
            {
                if (col.TryGetComponent<EnemyController>(out EnemyController neighbor) && neighbor != this)
                {
                    if (neighbor.hasDied()) continue;
                    float dis = Vector2.Distance(transform.position, neighbor.transform.position);//quizas esto sea un poco carete...
                    if (dis < closeDis)
                    {
                        closeDis = dis;
                        closeEn = neighbor;
                    }
                }
            }
            closeEn.TakeDMG(3);//Siempre 3
            return closeEn;
        }

        //no tocar, son para el Naughty Attributes
        private bool isNotBoss()
        {
            if (EnemyType.BOSS == enemyType)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private bool isBoss()
        {
            if (EnemyType.BOSS != enemyType)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

    }
    public enum EnemyType
    {
        DAVID,
        CAVEBENT,
        EVILMAGE,
        HELLHOUND,
        PHANTOM,
        BOSS
    }

    public enum BossAttackType
    {
        Laser,
        Slam,
        RotatingBeam,
        GiantBeam
    }




}
