using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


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

        void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _body = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            _initialSprite = _spriteRenderer.sprite;
            _collider = GetComponent<Collider2D>();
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

        public int Shoot(Vector3 playerPos, Vector3 handPos, float mana)
        {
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
            return _manaCost;
        }

        public void AssignElements(Element_SO element)
        {
            if (_elements == null) return;
            _elements.Add(element);
            for (int i = 0; i < _elements.Count; i++)
            {
                _spriteRenderer.color = _elements[i].color;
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
                        for (int i = 0; i < _elements.Count; i++)
                        {
                            for (int j = 0; j < _elements[i].effect.Effects.Count; j++)
                            {
                                attackable.ApplyEffect(_elements[i].effect.Effects[j]);
                            }
                        }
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
                            for (int z = 0; z < _elements.Count; z++)
                            {
                                for (int j = 0; j < _elements[z].effect.Effects.Count; j++)
                                {
                                    attack.ApplyEffect(_elements[z].effect.Effects[j]);
                                }
                            }
                        }
                    }
                    StartCoroutine(WaitUntilAnimated());
                    break;
            }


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
    }
}