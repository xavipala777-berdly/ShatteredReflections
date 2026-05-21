using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;


namespace SR_MXM
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Spell : MonoBehaviour, IPooledObject
    {

        private SpriteRenderer _spriteRenderer;
        private Rigidbody2D _body;
        private float _dmg;
        private float _speed;
        private IPoolable _pool;
        private SpellShape _shape;
        private List<Element_SO> _elements = new();//Es una lista por si nos apeteciese de alguna forma (Muy futura) que disparen varios elementos a la vez.
        private int _manaCost;
        private float _lifeTime;
        private bool _isReturned = true;
        private Coroutine _autoReturnRoutine;
        private Animator _animator;
        private Sprite _initialSprite;
        private Collider2D _collider;
        private PlayerMovement _pjMove;
        private VisualEffect _vfxTrail;

        /*
        //private Dictionary<EElement, Pool> vfxPool = new();
        [SerializeField] private List<GameObject> _vfxElementPrefab = new();
        private Dictionary<GameObject, PooledVFX> _vfxComponent = new();
        [SerializeField] private Transform _poolPosition;
        */

        [SerializeField] private LayerMask _layerMap;

        void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _body = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            _initialSprite = _spriteRenderer.sprite;
            _collider = GetComponent<Collider2D>();
            _vfxTrail = GetComponent<VisualEffect>();
            /*int cont = 0;
            foreach(EElement el in Enum.GetValues(typeof(EElement)))
            {
                if (cont < _vfxElementPrefab.Count && _vfxElementPrefab[cont] != null)
                {
                    vfxPool.Add(el, new Pool(_vfxElementPrefab[cont], 10, true));//estaria bien meterle el padre
                }
                cont++;
            }*/
        }

        public void Init(TypeSpell ts, PlayerStats ps)
        {
            _dmg = ts.Damage * (1 + ps.stats.Attack / 15f);//El +1 para que nunca pueda ser 0 y al final tratamos el daño como un multiplicador
            _speed = ts.Speed;
            _shape = ts.SpellShape;
            _manaCost = 0;
            _elements.Clear();
            _lifeTime = ts.LifeTime;
            _manaCost = ts.ManaUsage;

            _isReturned = false;
            HandleAutoReturn();
        }

        public int Shoot(Vector3 playerPos, Vector3 handPos, float mana, PlayerMovement pj)
        {
            _pjMove = pj;
            if (mana < 0 || mana < _manaCost)
            {
                Debug.Log("no tens mana sufiecient");
                return 0;
            }

            /*foreach (Element_SO e in _elements)
            {
                if (e.elements == EElement.Chistorra)
                {
                    _animator.ResetTrigger("Explosion");
                    _animator.SetTrigger("Explosion");

                    Collider2D[] attackables = Physics2D.OverlapCircleAll(transform.position, 1.5f);//El rango molaria añadirlo al SO

                    for (int i = 0; i < attackables.Length; i++)
                    {
                        if (attackables[i].gameObject.TryGetComponent<IAttackable>(out IAttackable attack))
                        {

                            attack.TakeDMG((int)_dmg);
                            for (int z = 0; z < _elements.Count; z++)
                            {
                                for (int j = 0; j < _elements[z].effect.Effects.Count; j++)
                                {
                                    attack.ApplyEffect(_elements[z].effect.Effects[j]);
                                }
                            }

                        }
                        if (attackables[i].gameObject.TryGetComponent<PlayerStats>(out PlayerStats plj))
                        {
                            plj.RecieveDMG(25, 7, transform);

                        }

                    }

                    StartCoroutine(WaitUntilAnimated());
                    break;

                }
            }*/

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            mousePos.z = 0f;

            Vector2 direction = (mousePos - playerPos).normalized;// Encontramos la direccion desde el player al raton


            if (_elements[0].elements == EElement.Projection) //caso mas especifico
            {
                //Desactivamos el sprite del hechizo porque el "proyectil" es el jugador
                _spriteRenderer.enabled = false;
                _collider.enabled = false;

                StartProjectionDash(mousePos);
                return (int)Mathf.Abs(_manaCost * _elements[0].ManaUsageMultiplier);
            }

            //Este switch es omitible, pero puede servir para si en el futuro decidimos añadir que se dispare de una forma especifica
            switch (_shape)
            {
                case SpellShape.Direct:

                    transform.position = handPos;
                    _body.linearVelocity = direction * _speed;//disparamos en la direccion del raton
                    _body.transform.right = direction;

                    break;
                case SpellShape.Heavy:
                    _animator.ResetTrigger("Explosion");
                    transform.position = handPos;
                    _body.linearVelocity = direction * _speed;//disparamos en la direccion del raton
                    break;
            }
            return (int)Mathf.Abs(_manaCost * _elements[0].ManaUsageMultiplier);
        }

        public void AssignElements(Element_SO element)
        {
            if (_elements == null) return;
            _elements.Add(element);
            for (int i = 0; i < _elements.Count; i++)
            {
                _spriteRenderer.color = _elements[i].color;
                _vfxTrail.SetVector4("ElementColors", _elements[i].color);
            }

        }

        public void OnSpawned()
        {
            gameObject.SetActive(true);
        }

        public void OnReturned()
        {
            gameObject.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {

            switch (_shape)
            {
                case SpellShape.Direct:

                    //Hacer daño si es enemigo
                    if (collision.gameObject.TryGetComponent<IAttackable>(out IAttackable attackable))
                    {
                        attackable.TakeDMG((int)_dmg);
                        ApplyEffectsToTarget(attackable);
                    }
                    else
                    {
                        ///TEMPORAL AS FUK
                        StopVFXAgainstWalls();


                    }
                        _isReturned = true;
                    if (_autoReturnRoutine != null)
                    {
                        StopCoroutine(_autoReturnRoutine);
                        _autoReturnRoutine = null;
                    }
                    _pool.Return(this);

                    break;
                case SpellShape.Heavy:
                    _animator.SetTrigger("Explosion");

                    Collider2D[] attackables = Physics2D.OverlapCircleAll(transform.position, 1.5f);//El rango molaria añadirlo al SO

                    for (int i = 0; i < attackables.Length; i++)
                    {
                        if (attackables[i].gameObject.TryGetComponent<IAttackable>(out IAttackable attack))
                        {
                            attack.TakeDMG((int)_dmg);
                            ApplyEffectsToTarget(attack);
                        }
                    }
                    StartCoroutine(WaitUntilAnimated());
                    break;
            }


        }
        private async void StopVFXAgainstWalls()
        {
            VisualEffect v = VFXManager.Instance.GetVfx();
            v.visualEffectAsset = _elements[0].Vfx;
            v.transform.position = transform.position;

            v.Play();

            await Awaitable.WaitForSecondsAsync(1f);
            v.Stop();

            VFXManager.Instance.ReturnVFX(v);
        }


        public void SetPoolReference(IPoolable pool)
        {
            _pool = pool;
        }

        public IEnumerator WaitUntilAnimated()
        {
            _body.bodyType = RigidbodyType2D.Kinematic;//lo frenamos

            _body.linearVelocity = new Vector2(0, 0);//lo frenamos

            _collider.enabled = false;
            yield return new WaitForSeconds(0.67f);
            _isReturned = true;
            if (_autoReturnRoutine != null)
            {
                StopCoroutine(_autoReturnRoutine);
                _autoReturnRoutine = null;
            }
            _body.bodyType = RigidbodyType2D.Dynamic;
            _spriteRenderer.sprite = _initialSprite;
            _collider.enabled = true;
            _pool.Return(this);
        }

        public void HandleAutoReturn()
        {

            if (_isReturned) return;

            _autoReturnRoutine = StartCoroutine(AutoReturn());

        }

        public IEnumerator AutoReturn()
        {
            yield return new WaitForSeconds(_lifeTime);
            if (!_isReturned)
            {
                _pool.Return(this);
            }
        }


        //Aqui entramos a los elementos más especificos por asi decirlo

        private List<IAttackable> _alreadyAtacked = new List<IAttackable>();

        public void StartProjectionDash(Vector3 targpos)
        {
            StartCoroutine(ProjectionCoroutine(targpos));
        }

        private IEnumerator ProjectionCoroutine(Vector3 targpos)
        {
            _alreadyAtacked.Clear();

            Vector3 strt = _pjMove.transform.position;
            Vector3 dir = (targpos - strt).normalized;
            //float a = Mathf.Clamp(targpos, 0, 3f);
            //float totalDist = Vector3.Distance(strt, targpos);
            float totalDist = Mathf.Clamp(Vector3.Distance(strt, targpos), 0, 6f);
            Vector2 playerSize = new Vector2(0.9f, 0.9f);
            RaycastHit2D hit = Physics2D.BoxCast(strt, playerSize, 0f, dir, totalDist, _layerMap);
            Vector3 finalDestination = strt + (dir * totalDist);
            if (hit.collider != null)
            {
                float godDis = hit.distance - 0.05f;
                finalDestination = strt + dir * Mathf.Max(0, godDis);
            }
            Time.timeScale = 0.1f;
            _pjMove.ToggleMovement(true);
            yield return new WaitForSecondsRealtime(0.3f);
            Time.timeScale = 1f;

            int frames = 12;//ya no es buffreferencia sino seria 24
            for (int i = 0; i <= frames; i++)
            {
                _pjMove.transform.position = Vector3.Lerp(strt, finalDestination, (float)i / frames);

                CheckHitboxDuringDash(_pjMove.transform.position);
                yield return new WaitForSeconds(0.00001f);
            }

            _pjMove.ToggleMovement(false);

            _spriteRenderer.enabled = true;//volvemos las cosas a la normalidad
            _collider.enabled = true;
            _pool.Return(this);
        }

        private void CheckHitboxDuringDash(Vector3 position)
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(position, 1.2f);

            foreach (Collider2D enemy in hitEnemies)
            {
                if (enemy.TryGetComponent<IAttackable>(out IAttackable target))
                {
                    //Solo aplicamos 1 vez por enemigo
                    if (!_alreadyAtacked.Contains(target))
                    {

                        //target.TakeDMG((int)_dmg); mejor que no haga daño, esta muy fuerte y puede generar algun bug

                        ApplyEffectsToTarget(target);
                        _alreadyAtacked.Add(target);
                    }

                }
            }
        }


        //Usamos esta funcion especialmente para este tipo de elemento
        private void ApplyEffectsToTarget(IAttackable target)
        {
            for (int i = 0; i < _elements.Count; i++)
            {
                for (int j = 0; j < _elements[i].effect.Effects.Count; j++)
                {
                    _elements[i].ApplyEffects(target);
                }
            }
        }
    }
}