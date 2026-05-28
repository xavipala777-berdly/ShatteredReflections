using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class PlayerMovement : MonoBehaviour
    {

        public ParticleSystem movementParticles;

        private Rigidbody2D _rb;
        private RaycastHit2D _rayGroundLeft;
        private RaycastHit2D _rayGroundMid;
        private RaycastHit2D _rayGroundRight;
        private RaycastHit2D _rayTopOuterLeft;
        private RaycastHit2D _rayTopOuterRight;
        private RaycastHit2D _rayTopInnerLeft;
        private RaycastHit2D _rayTopInnerRight;
        private Vector2 hit;
        private float _airTime;
        private bool _alreadyJumped = false;
        private bool _justJumped = false;

        private bool jumpBuffer = false;
        private bool cancelBeforeJump = false;

        public float _spdY { get; private set; } //SpeedY, la abreviacion es mas rara de lo que pensaba
        public float _spdX { get; private set; }//SpeedX, la abreviacion es mas rara de lo que pensaba

        private bool _lookingRight = true;

        private bool _activeKnockback = false;
        private Vector2 _knockbackDirection = Vector2.zero;
        private float _knockbackPower = 0f;
        private float _timePassedOnKnockback;

        [Header("Values")]
        public float _speed = 4f;
        public float _jumpPower = 8f;
        [SerializeField] LayerMask _groundLayer;
        [SerializeField] LayerMask _groundLayerWithoutObstacles;
        public float _gravity = 20f;//La real es 9.8
        public float _knockbackGravity = 5f;//La real es 9.8
        [SerializeField] float correctionAmount = 0.2f;
        [SerializeField] private float jumpCancelRate = 0.5f;
        [SerializeField] private float coyoteTime = 0.13f;
        [SerializeField] private float knockbackTime = 0.5f;

        private bool disableMovement;

        private Animator _animator;
        [SerializeField] private float _timeBetweenSteps = 0.35f;
        private float _stepTimer;

        [Header("Inputs")]
        [SerializeField] InputActionReference jump;

        [Header("Sound")]
        [SerializeField] private SoundData _walkSFX;
        [SerializeField] private SoundData _jumpSFX;

        /////////CHEATS
        [SerializeField] private InputActionReference cheatTPtoBoss;
        private void CheatTPtoBoss(InputAction.CallbackContext context)
        {
            MapController.Instance.CheetosTpPlayerEnd();
        }
        /////////CHEATS


        void Awake()
        {
            _animator = gameObject.GetComponent<Animator>();
            _rb = gameObject.GetComponent<Rigidbody2D>();
            jump.action.started += Jump;
            jump.action.canceled += JumpStop;
            cheatTPtoBoss.action.started += CheatTPtoBoss;
        }

        void GenerateMovementParticle()
        {
            movementParticles.Play();
        }

        //Funcion de salto
        private void Jump(InputAction.CallbackContext context)
        {
            //Sin esto el coyote time tambien se aplicaria a el salto normal (se podria hacer doble jump o más)
            //Comprovar si raycast toca ground
            _justJumped = true;
            if (IsGrounded())
            {
                _alreadyJumped = true;
                _spdY = _jumpPower;
                GenerateMovementParticle();
                SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_jumpSFX).Play();
            }
            else
            {
                if (_airTime < coyoteTime)
                {
                    _alreadyJumped = true;
                    _spdY = _jumpPower;
                    GenerateMovementParticle();
                    SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_jumpSFX).Play();

                }
                else
                {
                    jumpBuffer = true;
                    Invoke("removeAction", 0.30f);//Si han pasado 0.30 segundos, se quita del buffer
                }


            }

        }

        //Si sueltas el boton de salto antes de llegar a la maxima altura, se acorta el salto
        private void JumpStop(InputAction.CallbackContext context)
        {
            if (_spdY > 0)
            {
                _spdY *= jumpCancelRate;
            }
            if (jumpBuffer && !IsGrounded())
            {
                cancelBeforeJump = true;
            }
        }



        void FixedUpdate()
        {
            RayCastCoyote();

            hit = RayCastCornerCorrector();


            if (!disableMovement)
            {
                float inputX = Input.GetAxisRaw("Horizontal");//Movimiento horizontal
                if (_stepTimer > 0)
                {
                    _stepTimer -= Time.fixedDeltaTime;//Timear el sonido de los pasos
                }
                if (inputX < 0 || inputX > 0)
                {
                    if (IsGrounded() && _stepTimer <= 0)
                    {
                        SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_walkSFX).WithRandomPitch().Play();
                        _stepTimer = _timeBetweenSteps;
                    }
                }

                if (inputX < 0 && _lookingRight)
                {
                    Flip();//Girar personaje dependiendo de donde mira
                }
                else if (inputX > 0 && !_lookingRight)
                {
                    Flip();
                }

                if (!_activeKnockback)
                {
                    _spdX = inputX * _speed;//movimiento horizontal
                }
                else
                {
                    inputX = 0;//Si no se debe de poder mover, 0
                }
            }

            float currentGravity = _gravity;

            if (!disableMovement)
            {
                if (_activeKnockback)
                {
                    currentGravity = _knockbackGravity;
                }
                if (_spdY < 8)//para cuando empieze a bajar aprox
                {
                    currentGravity *= 2.5f;//alteramos la gravedad para que no se note floaty
                }
                else
                {
                    currentGravity *= 1.0f;
                }


            }
            else
            {
                currentGravity = 0;
            }

            if (_spdY <= -50)
            {
                _spdY = -50;//capamos la velocidad maxima en Y
            }
            //aplicamos la gravedad calculada
            _spdY -= currentGravity * Time.fixedDeltaTime;
            Vector2 move = new Vector2(_spdX, _spdY); //movimiento a aplicar 
            Vector2 nextPos = _rb.position + move * Time.fixedDeltaTime;//Esta es la siguiente posicion en la que estara el player

            



            if (_justJumped)
            {
                _justJumped = false;
            }
            else
            {

                if (IsGrounded())
                {
                    _airTime = 0;//reiniciamos cada vez que toca el suelo
                    _alreadyJumped = false;
                }
                else
                {
                    //+ tiempo al contador
                    _airTime += Time.deltaTime;
                }

            }

            if (_activeKnockback)
            {
                _spdX *= 0.9f;//Reducimos la velocidad en x poco a poco
                UpdateKnockback();
            }
            if (_spdY > 0 && hit != Vector2.zero)
            {
                //Dependiendo de por donde choquemos nos corregimos hacia un lado u el otro
                float worldDirectionX = transform.right.x * hit.x;

                _rb.position = new Vector2(_rb.position.x + (worldDirectionX * correctionAmount), _rb.position.y);//Movemos hasta donde toque, usando la worldDirection para que de esta forma no importe si el PJ esta flippeado o no
                nextPos.x = _rb.position.x + (_spdX * Time.fixedDeltaTime);
            }
            nextPos = CollisionCorrection(nextPos);

            
            _rb.MovePosition(nextPos);//ejecutar el movimiento que hemos establecido
            if (jumpBuffer)
            {
                jumpBuff();//Comprovamos si hay un salto buffereado
            }


            AnimatorChanger(_spdX, _spdY);
        }

        private void AnimatorChanger(float x, float y)
        {
            if (_animator == null) return;
            if (x > 0.1f || x < -0.1f)
            {

                _animator.SetBool("Run", true);
            }
            else
            {
                _animator.SetBool("Run", false);

            }
            _animator.SetFloat("SpeedY", y);
        }

        //Knockback
        private void UpdateKnockback()
        {
            //Lo movemos en diagonal, en el caso de que podamos
            if (_timePassedOnKnockback < knockbackTime && _knockbackPower != 0)
            {
                _timePassedOnKnockback += Time.fixedDeltaTime;
                _spdX = _knockbackDirection.x * _knockbackPower;
                _spdY = _knockbackDirection.y * _knockbackPower;

            }
            else
            {
                _activeKnockback = false;
                _timePassedOnKnockback = 0f;
            }
        }

        //Colisiones Player
        private Vector2 CollisionCorrection(Vector2 nextPos)
        {
            //Calculamos cuánto nos queremos mover
            Vector2 desiredMovement = nextPos - _rb.position;
            Vector2 currentPos = _rb.position;

            float skin = 0.045f;//Una pequeña separacion para que no sea exacto

            //Tamaño del sprite/collider (aprox)
            Vector2 playerSize = new Vector2(0.3f, 0.88f);

            //para paredes
            if (desiredMovement.x != 0)
            {
                float dirX = Mathf.Sign(desiredMovement.x);//Esto nos devolvera 1 si es  de >= 0 o -1 si es < 0
                float distX = Mathf.Abs(desiredMovement.x) + skin;

                //Miramos si chocamos
                RaycastHit2D hitX = Physics2D.BoxCast(currentPos, playerSize, 0f, new Vector2(dirX, 0), distX, _groundLayer);

                if (hitX)
                {
                    //movemos un poco la posicion para asegurarnos de no meternos en paredes
                    nextPos.x = currentPos.x + (hitX.distance - skin) * dirX;
                }
            }

            //actualizamos la pos
            Vector2 tempPos = new Vector2(nextPos.x, currentPos.y);

            //para techo y suelo:
            if (desiredMovement.y != 0)
            {
                float dirY = Mathf.Sign(desiredMovement.y);
                float distY = Mathf.Abs(desiredMovement.y) + skin;

                //Lanzamos el boxcast desde la nueva X pero la Y vieja (para la direcciona a la que iremos basicamente)
                RaycastHit2D hitY = Physics2D.BoxCast(tempPos, playerSize, 0f, new Vector2(0, dirY), distY, _groundLayer);

                if (hitY)
                {
                    if (dirY > 0)
                    {
                        //movemos un poco la posicion para asegurarnos de no meternos en paredes
                        nextPos.y = currentPos.y + (hitY.distance - skin) * dirY;
                        _spdY = 0;
                    }
                    else if (dirY < 0)
                    {
                        nextPos.y = currentPos.y + (hitY.distance - skin) * dirY;
                        _spdY = 0;
                        _alreadyJumped = false;
                    }
                }
            }

            return nextPos;
        }
            
        //Ejecutar el salto guardado en caso de que se pueda
        void jumpBuff()
        {
            if (!jumpBuffer) return;

            if (!_alreadyJumped && IsGrounded())
            {
                _alreadyJumped = true;
                _justJumped = true;
                SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_jumpSFX).Play();

                if (cancelBeforeJump)
                {
                    _spdY = _jumpPower * jumpCancelRate;
                    GenerateMovementParticle();
                }
                else
                {
                    _spdY = _jumpPower;
                    GenerateMovementParticle();
                }

                jumpBuffer = false;
                cancelBeforeJump = false;
            }
        }

        //Inicializar el knockback
        public void KnockBack(Vector2 trans, float knockback)
        {
            _activeKnockback = true;
            _knockbackPower = knockback;
            _knockbackDirection = trans;
        }

        //Hacer TP al PJ
        public void TPPlayer(Vector2 dest)
        {
            transform.position = dest;
        }

        //Raycast para saber si el player se chocará con alguna esquina o no
        private Vector2 RayCastCornerCorrector()
        {

            Vector2 pos = transform.position;

            float topY = 0.44f;
            float outerX = 0.19f;
            float innerX = 0.08f;
            float rayLength = 0.25f;

            //Lo del .right està para que el Flip() no moleste
            Vector2 leftOuterOrigin = pos + ((Vector2)transform.right * -outerX) + ((Vector2)transform.up * topY);
            Vector2 leftInnerOrigin = pos + ((Vector2)transform.right * -innerX) + ((Vector2)transform.up * topY);
            Vector2 rightInnerOrigin = pos + ((Vector2)transform.right * innerX) + ((Vector2)transform.up * topY);
            Vector2 rightOuterOrigin = pos + ((Vector2)transform.right * outerX) + ((Vector2)transform.up * topY);

            Vector2 rayDir = transform.up * rayLength;

            //4 raycast para comprovar si hay que corregir o no
            _rayTopOuterLeft = Physics2D.Raycast(leftOuterOrigin, transform.up, rayLength, _groundLayerWithoutObstacles);
            _rayTopInnerLeft = Physics2D.Raycast(leftInnerOrigin, transform.up, rayLength, _groundLayerWithoutObstacles);
            _rayTopInnerRight = Physics2D.Raycast(rightInnerOrigin, transform.up, rayLength, _groundLayerWithoutObstacles);
            _rayTopOuterRight = Physics2D.Raycast(rightOuterOrigin, transform.up, rayLength, _groundLayerWithoutObstacles);

            //Testing Raycast Un pequeño debug para ver si toca el raycast o no
            Debug.DrawLine(leftOuterOrigin, leftOuterOrigin + rayDir, _rayTopOuterLeft ? Color.green : Color.red);
            Debug.DrawLine(leftInnerOrigin, leftInnerOrigin + rayDir, _rayTopInnerLeft ? Color.green : Color.red);
            Debug.DrawLine(rightInnerOrigin, rightInnerOrigin + rayDir, _rayTopInnerRight ? Color.green : Color.red);
            Debug.DrawLine(rightOuterOrigin, rightOuterOrigin + rayDir, _rayTopOuterRight ? Color.green : Color.red);

            if (_rayTopOuterLeft.collider != null && _rayTopInnerLeft.collider == null)
            {
                //Si toca el izquierdo exterior y no el izquierdo interior, corregimos hacia la derecha 
                return Vector2.right;
            }

            if (_rayTopOuterRight.collider != null && _rayTopInnerRight.collider == null)
            {
                //Si toca el derecho exterior y no el derecho interior, corregimos hacia la izquierda
                return Vector2.left;
            }

            return Vector2.zero;//Si no, nada
        }


        //Raycast para saber si el player estará en el suelo o no
        void RayCastCoyote()
        {
            //Raycast hacia abajo para Coyote time
            Vector2 pos = transform.position;

            float bottomY = -0.47f;
            float sideX = 0.18f;

            _rayGroundLeft = Physics2D.Raycast(pos + new Vector2(-sideX, bottomY), Vector2.down, 0.10f, _groundLayer);
            _rayGroundMid = Physics2D.Raycast(pos + new Vector2(0f, bottomY), Vector2.down, 0.10f, _groundLayer);
            _rayGroundRight = Physics2D.Raycast(pos + new Vector2(sideX, bottomY), Vector2.down, 0.10f, _groundLayer);

            //Testeos Raycast
            Vector2 leftOrigin = pos + new Vector2(-sideX, bottomY);
            Vector2 midOrigin = pos + new Vector2(0f, bottomY);
            Vector2 rightOrigin = pos + new Vector2(sideX, bottomY);

            Vector2 rayDir = Vector2.down * 0.10f;

            Debug.DrawLine(leftOrigin, leftOrigin + rayDir, _rayGroundLeft ? Color.green : Color.red);

            Debug.DrawLine(midOrigin, midOrigin + rayDir, _rayGroundMid ? Color.green : Color.red);

            Debug.DrawLine(rightOrigin, rightOrigin + rayDir, _rayGroundRight ? Color.green : Color.red);
            //Testeos Raycast
        }


        //Comprovar si esta en el suelo
        bool IsGrounded()
        {
            return _rayGroundLeft || _rayGroundMid || _rayGroundRight;
        }

        //Darle la vuelta al pj
        private void Flip()
        {
            _lookingRight = !_lookingRight;
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y + 180, 0);
            if (IsGrounded())
            {
                movementParticles.Play();
            }
        }

        //Deshabilitar movimiento del PJ
        public void ToggleMovement(bool toggle)
        {
            disableMovement = toggle;
            _spdY = 0;
        }

        private void OnDestroy()
        {
            jump.action.started -= Jump;
            jump.action.canceled -= JumpStop;
        }
    }
}