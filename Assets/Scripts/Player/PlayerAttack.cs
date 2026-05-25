using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class PlayerAttack : MonoBehaviour
    {
        public static event Action<Sprite, int> OnElChanged;
        public static Action<TypeSpell> OnPreviousShape;


        [SerializeField] private GameObject hand;
        [SerializeField] public TypeSpell spellShapeSO;

        private Pool _poolSpells;
        private PlayerStats _playerStats;

        private Dictionary<GameObject, Pool> _poolsCache = new Dictionary<GameObject, Pool>();

        [Header("Inputs")]
        [SerializeField] private InputActionReference _shootPrimary;
        [SerializeField] private InputActionReference _shootSecondary;
        [SerializeField] private InputActionReference _changePrimaryElement;
        [SerializeField] private InputActionReference _changeSecondaryElement;

        [SerializeField] private bool _shootCooldown = false;
        [SerializeField] private float _waitForCooldown;

        [SerializeField] private float _manaRecoverySpeed;

        private Coroutine _manaRecoveryCoroutine;

        [SerializeField] public List<Element_SO> _unlockedElements;

        private PlayerMovement pjMove;

        private int _element1Index;
        private int _element2Index;
        public Transform poolSpellsLocation;

        //Info de inputs
        private bool firstWasPressed = false;
        private bool secondWasPressed = false;
        public static bool lockedShoots = false;

        [Header("Sounds Change Elements")]
        [SerializeField] private SoundData _fireChangeSound;
        [SerializeField] private SoundData _waterChangeSound;
        [SerializeField] private SoundData _thunderChangeSound;
        [SerializeField] private SoundData _stormChangeSound;
        [SerializeField] private SoundData _projectionChangeSound;
        [Header("Sounds Shoot Elements")]
        [SerializeField] private SoundData _fireShootSound;
        [SerializeField] private SoundData _waterShootSound;
        [SerializeField] private SoundData _thunderShootSound;
        [SerializeField] private SoundData _stormShootSound;
        [SerializeField] private SoundData _projectionShootSound;
        [Header("Other Sounds")]
        [SerializeField] private SoundData _changeShapeSound;


        private void Awake()
        {
            _playerStats = GetComponent<PlayerStats>();
            _shootPrimary.action.started += AddFirst;
            _shootSecondary.action.started += AddSecond;
            _shootPrimary.action.canceled += ReleaseFirst;
            _shootSecondary.action.canceled += ReleaseSecond;
            _changePrimaryElement.action.started += ChangePrimaryElement;
            _changeSecondaryElement.action.started += ChangeSecondaryElement;
            PlayerPickup.OnPickShape += ChangeShape;
        }


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _element1Index = 0;
            _element2Index = 0;

            OnElChanged?.Invoke(_unlockedElements[_element1Index].sprite, 0);
            OnElChanged?.Invoke(_unlockedElements[_element2Index].sprite, 1);
            _poolSpells = new Pool(spellShapeSO.Prefab, 15, expandable: true, poolSpellsLocation);
            _waitForCooldown = spellShapeSO.Cooldown;
            _manaRecoverySpeed = 0.05f;
            _manaRecoveryCoroutine = null;
            pjMove = gameObject.GetComponent<PlayerMovement>();
            OnPreviousShape?.Invoke(spellShapeSO);


        }

        //Para tener diferentes pools para cada tipo de disparo
        private Pool GetPool(GameObject prefab)
        {
            if (!_poolsCache.ContainsKey(prefab))
                _poolsCache[prefab] = new Pool(prefab, 10, expandable: true, poolSpellsLocation);
            return _poolsCache[prefab];
        }

        //Cambiar el tipo de disparo
        public void ChangeShape(TypeSpell newSpell)
        {
            OnPreviousShape?.Invoke(newSpell);
            SoundManager.instance.CreateSound().WithSoundData(_changeShapeSound).WithRandomPitch().Play();
            spellShapeSO = newSpell;
            _poolSpells = GetPool(spellShapeSO.Prefab);
            _waitForCooldown = spellShapeSO.Cooldown;
        }


        //Cambiar el elemento 1
        private void ChangePrimaryElement(InputAction.CallbackContext context)
        {
            _element1Index = (_element1Index + 1) % _unlockedElements.Count;
            OnElChanged?.Invoke(_unlockedElements[_element1Index].sprite, 0);
            ChangeElementSound(_unlockedElements[_element1Index].elements);
        }

        //Pequeño switch para ejecutar los sonidos de cuando cambias de elemento
        private void ChangeElementSound(EElement elem)
        {
            switch (elem)
            {
                case EElement.Fire:
                    SoundManager.instance.CreateSound().WithSoundData(_fireChangeSound).WithRandomPitch().Play();
                    break;
                case EElement.Water:
                    SoundManager.instance.CreateSound().WithSoundData(_waterChangeSound).WithRandomPitch().Play();
                    break;
                case EElement.Thunder:
                    SoundManager.instance.CreateSound().WithSoundData(_thunderChangeSound).WithRandomPitch().Play();
                    break;
                case EElement.Storm:
                    SoundManager.instance.CreateSound().WithSoundData(_stormChangeSound).WithRandomPitch().Play();
                    break;
                case EElement.Projection:
                    SoundManager.instance.CreateSound().WithSoundData(_projectionChangeSound).WithRandomPitch().Play();
                    break;
            }
        }

        //Pequeño switch para ejecutar los sonidos de cuando disparar un elemento
        private void ShootElementSound(EElement elem)
        {
            switch (elem)
            {
                case EElement.Fire:
                    SoundManager.instance.CreateSound().WithSoundData(_fireShootSound).WithRandomPitch().Play();
                    break;
                case EElement.Water:
                    SoundManager.instance.CreateSound().WithSoundData(_waterShootSound).WithRandomPitch().Play();
                    break;
                case EElement.Thunder:
                    SoundManager.instance.CreateSound().WithSoundData(_thunderShootSound).WithRandomPitch().Play();
                    break;
                case EElement.Storm:
                    SoundManager.instance.CreateSound().WithSoundData(_stormShootSound).WithRandomPitch().Play();
                    break;
                case EElement.Projection:
                    SoundManager.instance.CreateSound().WithSoundData(_projectionShootSound).WithRandomPitch().Play();
                    break;
            }
        }

        //Cambiar el elemento 2

        private void ChangeSecondaryElement(InputAction.CallbackContext context)
        {
            _element2Index = (_element2Index + 1) % _unlockedElements.Count;
            OnElChanged?.Invoke(_unlockedElements[_element2Index].sprite, 1);
            ChangeElementSound(_unlockedElements[_element2Index].elements);

            //Debug.Log("element secondary canviata a: " + _unlockedElements[_element2Index].name);
        }

        //Mientras mantienes pulsados los clics(rmb o lmb), los elementos se quedan añadidos
        private void AddFirst(InputAction.CallbackContext context)
        {
            if (lockedShoots) return;
            firstWasPressed = true;
            SpellElements.Instance.AddFirstElement(_unlockedElements[_element1Index]);
        }

        private void AddSecond(InputAction.CallbackContext context)
        {
            if (lockedShoots) return;
            secondWasPressed = true;
            SpellElements.Instance.AddSecondElement(_unlockedElements[_element2Index]);
        }

        //En cuanto sueltas alguno de los clics, se dispara el resultado de los elementos añadidos
        private void ReleaseFirst(InputAction.CallbackContext context)
        {
            //Si soltamos el 1 y el 2 sigue pulsado, es fusión si no, es normal
            if (lockedShoots) return;
            string result = "primary";
            if (secondWasPressed)
            {
                result = "fusion";
            }
            ExecuteAttack(result);
            firstWasPressed = false;

        }

        private void ReleaseSecond(InputAction.CallbackContext context)
        {
            if (lockedShoots) return;
            string result = "secondary";
            if (firstWasPressed)
            {
                result = "fusion";
            }
            ExecuteAttack(result);
            secondWasPressed = false;
        }

        //Bloquear que se pueda disparar o no
        public static void LockShoot(bool locked)
        {
            lockedShoots = locked;
        }

        //Dar la orden de disparar con el elemento recibido
        private void ExecuteAttack(string type)
        {
            if (_shootCooldown) return;

            //sacamos primero el elemento que queremos usar
            Element_SO elementToUse = null;
            if (type == "fusion") elementToUse = SpellElements.Instance.FuseElements();
            else if (type == "primary") elementToUse = _unlockedElements[_element1Index];
            else if (type == "secondary") elementToUse = _unlockedElements[_element2Index];

            if (elementToUse == null) return;

            //coste de mana
            float estimatedCost = spellShapeSO.ManaUsage * elementToUse.ManaUsageMultiplier;
            int shootResult = 0;//ShootResult determinara si se ha podido disparar o no
            if (_playerStats._mana >= estimatedCost)
            {
                ShootElementSound(elementToUse.elements);
                Spell s = _poolSpells.Get().GetComponent<Spell>();//Iniciamos el hechizo, con sus elementos, disparamos y quitamos mana al player
                s.Init(spellShapeSO, _playerStats);
                s.AssignElements(elementToUse);
                shootResult = s.Shoot(transform.position, hand.transform.position, _playerStats._mana, pjMove);
                _playerStats.ReduceMana(shootResult);

                _shootCooldown = true;
                StartCoroutine(CooldownShoot());
            }

            ClearSpellElements();
            //Si has podido disparar, reiniciamos la corrutina de recarga de mana, si no pues si comienza a recargar
            if (shootResult != 0)
            {
                if (_manaRecoveryCoroutine != null) StopCoroutine(_manaRecoveryCoroutine);
                _manaRecoveryCoroutine = null;

                _manaRecoveryCoroutine = StartCoroutine(ManaRecovery());
            }



        }


        //Cooldown entre disparos
        public IEnumerator CooldownShoot()
        {
            yield return new WaitForSeconds(_waitForCooldown);
            _shootCooldown = false;
        }

        //Recuperacion pasiva de mana
        public IEnumerator ManaRecovery()
        {
            
            yield return new WaitForSeconds(1);

            while (_playerStats._mana < _playerStats.stats.MaxMp)
            {
                yield return new WaitForSeconds(_manaRecoverySpeed);
                _playerStats.RecoverMana(1);
            }


            _manaRecoveryCoroutine = null;
        }

        private void ClearSpellElements()
        {
            SpellElements.Instance.ClearList();
        }

        private void OnDestroy()
        {
            _shootPrimary.action.started -= AddFirst;
            _shootSecondary.action.started -= AddSecond;
            _shootPrimary.action.canceled -= ReleaseFirst;
            _shootSecondary.action.canceled -= ReleaseSecond;
            PlayerPickup.OnPickShape -= ChangeShape;

        }



    }
}