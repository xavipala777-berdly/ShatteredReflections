using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D _rb;
    RaycastHit2D _rayGroundLeft;
    RaycastHit2D _rayGroundMid;
    RaycastHit2D _rayGroundRight;
    RaycastHit2D _rayTopLeft;
    RaycastHit2D _rayTopRight;
    RaycastHit2D _rayTopMid;
    float _airTime;
    bool _alreadyJumped = false;
    bool _justJumped = false;

    //Queue<InputActionReference> inputBuffer = new();

    [Header("Values")]
    [SerializeField] float _speed = 4f;
    [SerializeField] float _jumpPower = 8f;
    [SerializeField] LayerMask _groundLayer;
    [SerializeField] private float _gravity = -2.0f;
    [SerializeField] float correctionAmount = 0.1f;
    [SerializeField] private float jumpCancelRate = 0.5f; 
    [SerializeField] private float coyoteTime = 0.13f; 

    [Header("Inputs")]
    [SerializeField] InputActionReference jump;

    void Start()
    {

        _rb = gameObject.GetComponent<Rigidbody2D>();
        jump.action.started += Jump;
        jump.action.canceled += JumpStop;
    }

    private void Jump(InputAction.CallbackContext context)
    {
        //Sin esto el coyote time tambien se aplicaria a el salto normal (se podria hacer doble jump o más)
        if (_alreadyJumped) return;
        //Comprovar si raycast toca ground
        _justJumped = true;

        if (IsGrounded())
        {
            Debug.Log("Salto");
            _alreadyJumped = true;
            Debug.Log(_jumpPower);
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpPower);
            
            
            //inputBuffer.Enqueue(jump);
            //Invoke("removeAction", 0.5f);
        }
        else
        {
            if (_airTime < coyoteTime)
            {
                Debug.Log("Coyote");
                _alreadyJumped = true;
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpPower);

                //inputBuffer.Enqueue(jump);//Añadimos el salto
                //Invoke("removeAction", 0.5f);//Si ha pasado medio segundo, se quita del buffer
            }
        }

    }

    private void JumpStop(InputAction.CallbackContext context)
    {
        if (_rb.linearVelocityY > 0)
        {
            Debug.Log("MEDIO SALTo");
            _rb.linearVelocity = new Vector2(_rb.linearVelocityX, _rb.linearVelocityY * jumpCancelRate);
        }
    }



    void FixedUpdate()
    {
        Move();

        RayCastCornerCorrector();

        //Dependiendo de por donde choquemos nos corregimos hacia un lado u el otro
        if ((_rayTopLeft && !_rayTopMid) && !_rayTopRight)
        {
            transform.position += Vector3.right * correctionAmount;
        }
        else if (!_rayTopLeft && (_rayTopRight && !_rayTopMid))
        {
            transform.position += Vector3.left * correctionAmount;
        }

        RayCastCoyote();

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

        //inputBuff();

    }

    //Ejecutar el movimiento guardado en caso de que se pueda
    /*void inputBuff()
    {
        if (inputBuffer.Count <= 0) return;

        if (!_alreadyJumped && (IsGrounded() || _airTime < coyoteTime))
        {
            _alreadyJumped = true;
            _justJumped = true;

            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpPower);

            inputBuffer.Dequeue();
        }
    }

    //Quitar la accion guardada en el inputbuffer
    void removeAction()
    {
        if (inputBuffer.Count > 0)
        {
            inputBuffer.Dequeue();
        }
    }
     */


    //Movimiento horizontal
    void Move()
    {
        _rb.linearVelocity = new Vector2(Input.GetAxisRaw("Horizontal") * _speed, _rb.linearVelocityY);
    }

    //Raycast para saber si el player se chocará con alguna esquina o no
    void RayCastCornerCorrector()
    {
        Vector2 pos = transform.position;

        _rayTopLeft = Physics2D.Raycast(pos + new Vector2(-0.5f, 0.30f), Vector2.up, 0.25f, _groundLayer);
        _rayTopMid = Physics2D.Raycast(pos + new Vector2(0, 0.30f), Vector2.up, 0.25f, _groundLayer);
        _rayTopRight = Physics2D.Raycast(pos + new Vector2(0.5f, 0.30f), Vector2.up, 0.25f, _groundLayer);

        //Testeos Raycast
        Vector2 leftOrigin = pos + new Vector2(-0.5f, 0.30f);
        Vector2 midOrigin = pos + new Vector2(0f, 0.30f);
        Vector2 rightOrigin = pos + new Vector2(0.5f, 0.30f);

        Vector2 rayDir = Vector2.up * 0.25f;

        Debug.DrawLine(leftOrigin, leftOrigin + rayDir, _rayTopLeft ? Color.green : Color.red);

        Debug.DrawLine(midOrigin, midOrigin + rayDir, _rayTopMid ? Color.green : Color.red);

        Debug.DrawLine(rightOrigin, rightOrigin + rayDir, _rayTopRight ? Color.green : Color.red);
        //Testeos Raycast
    }


    //Raycast para saber si el player estará en el suelo o no
    void RayCastCoyote()
    {
        //Raycast hacia abajo para Coyote time
        Vector2 pos = transform.position;

        _rayGroundLeft = Physics2D.Raycast(pos + new Vector2(-0.5f, -0.27f), Vector2.down, 0.25f, _groundLayer);
        _rayGroundMid = Physics2D.Raycast(pos + new Vector2(0, -0.27f), Vector2.down, 0.25f, _groundLayer);
        _rayGroundRight = Physics2D.Raycast(pos + new Vector2(0.5f, -0.27f), Vector2.down, 0.25f, _groundLayer);

        //Testeos Raycast
        Vector2 leftOrigin = pos + new Vector2(-0.5f, -0.27f);
        Vector2 midOrigin = pos + new Vector2(0f, -0.27f);
        Vector2 rightOrigin = pos + new Vector2(0.5f, -0.27f);

        Vector2 rayDir = Vector2.down * 0.25f;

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

    private void OnDestroy()
    {
        jump.action.started -= Jump;
    }
}
