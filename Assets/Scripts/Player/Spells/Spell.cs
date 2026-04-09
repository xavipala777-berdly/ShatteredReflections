using FPS_XavierC;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Spell : MonoBehaviour, IPooledObject
{

    private Rigidbody2D _body;
    private int _dmg;
    private float _speed;
    private IPoolable _pool;
    private SpellShape _shape;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
    }

    public void Init(TypeSpell ts)
    {
        _dmg = ts.Damage;
        _speed=ts.Speed;
        _shape = ts.SpellShape;
    }

    public void Shoot(Vector3 playerPos, Vector3 handPos)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        mousePos.z = 0f;

        Vector2 direction = (mousePos - playerPos).normalized;

        switch (_shape)
        {
            case SpellShape.Direct:
                transform.position = handPos;
                _body.linearVelocity = direction*_speed;
                break;
            case SpellShape.Heavy:
                //Obviamente esto falta todavia.
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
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
        //Hacer cosas si es enemigo
        Debug.Log("COSA");
        _pool.Return(this);
    }

    public void SetPoolReference(IPoolable pool)
    {
        _pool = pool;
    }
}
