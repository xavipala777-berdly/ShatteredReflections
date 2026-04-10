using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class PlayerAttack : MonoBehaviour
    {


        [SerializeField] private GameObject hand;
        [SerializeField] private TypeSpell spellShapeSO;
        private Pool _poolSpells;
        private PlayerStats _playerStats;

        [Header("Inputs")]
        [SerializeField] private InputActionReference _shootPrimary;
        [SerializeField] private InputActionReference _shootSecondary;

        [SerializeField] private bool _shootCooldown = false;
        [SerializeField] private float _waitForCooldown;

        [SerializeField] private Element_SO _element1;
        [SerializeField] private Element_SO _element2;

        //Info de inputs
        private bool firstWasPressed = false;
        private bool secondWasPressed = false;

        private void Awake()
        {
            _playerStats = GetComponent<PlayerStats>();
            _shootPrimary.action.started += AddFirst;
            _shootSecondary.action.started += AddSecond;
            _shootPrimary.action.canceled += ReleaseFirst;
            _shootSecondary.action.canceled += ReleaseSecond;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _poolSpells = new Pool(spellShapeSO.Prefab, 10, expandable: true);//TODO Aqui hay un problema, que si cambiamos de shape, la pool sigue usando los prefab anteriores
            _waitForCooldown = spellShapeSO.Cooldown;
        }

        public void ChangeShape(TypeSpell newSpell)
        {
            spellShapeSO = newSpell;
        }
        private void AddFirst(InputAction.CallbackContext context)
        {
            firstWasPressed = true;
            SpellElements.Instance.AddFirstElement(_element1);
        }

        private void AddSecond(InputAction.CallbackContext context)
        {
            secondWasPressed = true;
            SpellElements.Instance.AddSecondElement(_element2);
        }

        private void ReleaseFirst(InputAction.CallbackContext context)
        {
            if (_shootCooldown) return;

            //si se han pulsado ambos y los has soltado, disparo combinado
            if (secondWasPressed)
            {
                
                Spell s = _poolSpells.Get().GetComponent<Spell>();
                s.Init(spellShapeSO);

                s.AssignElements(SpellElements.Instance.FuseElements());
             
                ClearSpellElements();
                
                _playerStats.ReduceMana(s.Shoot(transform.position, hand.transform.position, _playerStats._mana));
                _shootCooldown = true;
            }
            else
            {
                //Si no has pulsado el secundario y solo el primero, disparo normal
                Spell s = _poolSpells.Get().GetComponent<Spell>();
                s.Init(spellShapeSO);
                s.AssignElements(SpellElements.Instance.elements[0]);
                ClearSpellElements();
                Debug.Log(_playerStats._mana);
                _playerStats.ReduceMana(s.Shoot(transform.position, hand.transform.position, _playerStats._mana));
                _shootCooldown = true;
            }
            StartCoroutine(CooldownShoot());

            firstWasPressed = false;
            secondWasPressed = false;
        }
        private void ReleaseSecond(InputAction.CallbackContext context)
        {
            if (_shootCooldown) return;

            //si se han pulsado ambos y los has soltado, disparo combinado
            if (firstWasPressed)
            {
                Spell s = _poolSpells.Get().GetComponent<Spell>();
                s.Init(spellShapeSO);
                s.AssignElements(SpellElements.Instance.FuseElements());
                ClearSpellElements();
                _playerStats.ReduceMana(s.Shoot(transform.position, hand.transform.position, _playerStats._mana));
                _shootCooldown = true;
            }
            else
            {
                //Si no has pulsado el principal y solo el segundo, disparo normal
                Spell s = _poolSpells.Get().GetComponent<Spell>();
                s.Init(spellShapeSO);
                s.AssignElements(SpellElements.Instance.elements[1]);
                ClearSpellElements();
                _playerStats.ReduceMana(s.Shoot(transform.position, hand.transform.position, _playerStats._mana));

                _shootCooldown = true;
            }
            StartCoroutine(CooldownShoot());

            firstWasPressed = false;
            secondWasPressed = false;
        }



        public IEnumerator CooldownShoot()
        {
            yield return new WaitForSeconds(_waitForCooldown);
            _shootCooldown = false;
        }

        private void ClearSpellElements()
        {
            SpellElements.Instance.ClearList();
        }
    }

}