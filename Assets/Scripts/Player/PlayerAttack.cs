using FPS_XavierC;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{


    [SerializeField] private GameObject hand;
    [SerializeField]private TypeSpell spellShapeSO;
    private Pool _poolSpells;

    [Header("Inputs")]
    [SerializeField] private InputActionReference _shoot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _poolSpells = new Pool(spellShapeSO.Prefab, 10, expandable: true);

        _shoot.action.canceled += Shoot;
        spellShapeSO.Prefab.GetComponent<Spell>();//OJO QUE HABRA QUE HACER ESTO POR CADA VEZ QUE CAMBIEMOS DE "ARMA"
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        Spell s = _poolSpells.Get().GetComponent<Spell>();
        s.Init(spellShapeSO);
        //POR AQUI HABRIA QUE AÑADIR LOS ELEMENTOS
        s.Shoot(transform.position, hand.transform.position );
    }

}

