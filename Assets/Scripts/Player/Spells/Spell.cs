using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;


namespace SR_MXM
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Spell : MonoBehaviour, IPooledObject
    {

        private SpriteRenderer _spriteRenderer;
        private Rigidbody2D _body;
        private int _dmg;
        private float _speed;
        private IPoolable _pool;
        private SpellShape _shape;
        private List<Element_SO> _elements = new();//Es una lista por si nos apeteciese de alguna forma (Muy futura) que disparen varios elementos a la vez.
        private int _manaCost;
        private float _lifeTime;
        private bool _isReturned =true;
        private Coroutine _autoReturnRoutine;

        void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _body = GetComponent<Rigidbody2D>();
        }

        public void Init(TypeSpell ts, PlayerStats ps)
        {
            _dmg = ts.Damage + ps.stats.Attack;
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
            if (mana == 0 || mana < _manaCost) 
            { 
                Debug.Log("no tens mana sufiecient"); 
                return 0;
            }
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
                        attackable.TakeDMG(_dmg);
                        for (int i = 0; i < _elements.Count; i++)
                        {
                            for (int j = 0; j < _elements[i].effect.Effects.Count; j++)
                            {
                                attackable.ApplyEffect(_elements[i].effect.Effects[j]);
                            }
                        }
                    }
                    //Aplicar efectos
                    break;
                case SpellShape.Heavy:
                    Collider2D[] attackables = Physics2D.OverlapCircleAll(transform.position, 3f);//El rango molaria añadirlo al SO

                    for (int i = 0; i < attackables.Length; i++)
                    {
                        if (attackables[i].gameObject.TryGetComponent<IAttackable>(out IAttackable attack))
                        {
                            attack.TakeDMG(_dmg);
                            for (int z = 0; z < _elements.Count; z++)
                            {
                                for (int j = 0; j < _elements[z].effect.Effects.Count; j++)
                                {
                                    attack.ApplyEffect(_elements[z].effect.Effects[j]);
                                }
                            }
                        }
                    }

                    break;
            }

            _isReturned = true;
            if (_autoReturnRoutine != null)
            {
                StopCoroutine(_autoReturnRoutine);
                _autoReturnRoutine = null;
            }
            _pool.Return(this);
        }

        public void SetPoolReference(IPoolable pool)
        {
            _pool = pool;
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