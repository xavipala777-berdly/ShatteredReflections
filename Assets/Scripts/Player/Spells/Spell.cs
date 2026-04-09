using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;


namespace SR_MXM
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Spell : MonoBehaviour, IPooledObject
    {

        private Rigidbody2D _body;
        private int _dmg;
        private float _speed;
        private IPoolable _pool;
        private SpellShape _shape;

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        public void Init(TypeSpell ts)
        {
            _dmg = ts.Damage;
            _speed = ts.Speed;
            _shape = ts.SpellShape;
        }

        public void Shoot(Vector3 playerPos, Vector3 handPos)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            mousePos.z = 0f;

            Vector2 direction = (mousePos - playerPos).normalized;// Encontramos la direccion desde el player al raton

            //Este switch es omitible, pero puede servir para si en el futuro decidimos añadir que se dispare de una forma especifica
            switch (_shape)
            {
                case SpellShape.Direct:
                    transform.position = handPos;
                    _body.linearVelocity = direction * _speed;//disparamos en la direccion del raton
                    break;
                case SpellShape.Heavy:
                    transform.position = handPos;
                    _body.linearVelocity = direction * _speed;//disparamos en la direccion del raton
                    break;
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

        private void OnCollisionEnter2D(Collision2D collision)
        {
            switch (_shape)
            {
                case SpellShape.Direct:
                    //Hacer daño si es enemigo
                    //Aplicar efectos
                    break;
                case SpellShape.Heavy:
                    //Marcos debe de subir a los enemigos y las interficies de atacable para poder continuar aqui...
                    //Physics2D.OverlapCircleAll(transform.position, 3f, );//El rango molaria añadirlo al SO
                    //Hacer daño si es enemigo
                    //Aplicar efectos
                    break;
            }
            //Hacer cosas si es enemigo
            _pool.Return(this);
        }

        public void SetPoolReference(IPoolable pool)
        {
            _pool = pool;
        }
    }
}