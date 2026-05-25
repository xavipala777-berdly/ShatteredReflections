using PrimeTween;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Sequence = PrimeTween.Sequence;

namespace SR_MXM
{
    public class UIPlayer : MonoBehaviour
    {
        [SerializeField] private Image _facePJ;
        [SerializeField] private Image _primaryElement;
        [SerializeField] private Image _secondaryElement;
        [SerializeField] private Image _shape;
        [SerializeField] private TextMeshProUGUI _textHP;
        [SerializeField] private TextMeshProUGUI _textMP;
        [SerializeField] private TextMeshProUGUI _textShards;
        [SerializeField] private RectTransform _hpBar;
        [SerializeField] private RectTransform _mpBar;
        [SerializeField] private RectMask2D _hpMask;
        [SerializeField] private RectMask2D _mpMask;
        [SerializeField] private TextMeshProUGUI _textItem;
        [SerializeField] private Image _trailHP;
        [SerializeField] private Image _trailMP;

        [SerializeField] private Image _crackImage;
        [SerializeField] private Sprite[] _crackSprites; 
        [SerializeField] private float _crackFadeDuration = 0.3f;

        [SerializeField] private SoundData _crackSoundSFX;

        private int _currentCrackIndex = -1;
        private Tween _crackFadeTween;
        private Tween _crackPunchTween;

        GameManager _gameManager;

        private void OnEnable()
        {

            PlayerStats.OnHealthChanged += ChangeVisualHealth;
            PlayerStats.OnManaChanged += ChangeVisualMana;

            PlayerAttack.OnElChanged += ChangeElementSprite;

            PlayerAttack.OnPreviousShape += ChangeShape;

            Item.OnEnterItem += InsideItem;
            DialogueTrigger.OnEnter += InsideNpc;
            if (GameManager._instance != null)
            {
                GameManager._instance.updateShards += ChangeVisualElementalFragments;
            }
            _trailHP.fillAmount = 1f;
        }


        private void OnDisable()
        {
            PlayerStats.OnHealthChanged -= ChangeVisualHealth;
            PlayerStats.OnManaChanged -= ChangeVisualMana;

            PlayerAttack.OnElChanged -= ChangeElementSprite;

            Item.OnEnterItem -= InsideItem;

            PlayerAttack.OnPreviousShape -= ChangeShape;

            GameManager._instance.updateShards -= ChangeVisualElementalFragments;

            DialogueTrigger.OnEnter -= InsideNpc;
        }

        void Start()
        {
            _gameManager = GameManager._instance;
            //_gameManager.updateShards += ChangeVisualElementalFragments;
            GameManager._instance.updateShards += ChangeVisualElementalFragments;
            ChangeVisualElementalFragments(_gameManager.getShards());

            if (_crackImage != null)
            {
                Color c = _crackImage.color;
                c.a = 0f;
                _crackImage.color = c;
                _crackImage.sprite = null;
            }

        }

        private void OnDestroy()
        {
            
            _crackFadeTween.Stop();
            _crackPunchTween.Stop();
        }

        public void ChangeShape(TypeSpell ts)
        {
            _shape.sprite = ts.Icon;
        }

        public void Init(Stats stats)
        {
            _textHP.text = stats.MaxHP + " / " + stats.MaxHP;//de momento asi
            _textMP.text = stats.MaxMp + " / " + stats.MaxMp;

        }

        public void ChangeVisualElementalFragments(int actualQuantity)
        {
           
            _textShards.text = actualQuantity + "";
            Debug.Log("UI ACTUALIZADA A " + _textShards.text);
        }

        public void ChangeVisualMana(float mana, float maxMana)
        {
            float width = mana * (_mpBar.rect.width - _mpMask.padding.x) / maxMana;
            float newMask = (_mpBar.rect.width - _mpMask.padding.x - _mpMask.padding.z) + _mpMask.padding.z - width;
            Vector4 padding = _mpMask.padding;
            padding.z = newMask;
            _mpMask.padding = padding;
            _textMP.text = mana + " / " + maxMana;

            float ratio = (float)mana / maxMana;

            Tween.UIFillAmount(_trailMP, ratio, 0.3f, Ease.InOutSine);
            
        }

        public void ChangeVisualHealth(int hp, int maxHealth)
        {
            float width = hp * (_hpBar.rect.width - _hpMask.padding.x) / maxHealth;
            float newMask = (_hpBar.rect.width - _hpMask.padding.x - _hpMask.padding.z) + _hpMask.padding.z - width;
            Vector4 padding = _hpMask.padding;
            padding.z = newMask;
            _hpMask.padding = padding;
            _textHP.text = hp + " / " + maxHealth;

            float ratio = (float)hp / maxHealth;

            if(ratio > _trailHP.fillAmount)
            {
                _trailHP.fillAmount = ratio;
            }
            else
            {
                Tween.UIFillAmount(_trailHP, ratio, 0.3f, Ease.InOutSine);
            }
            UpdateScreenCracks(ratio);

        }
        private void UpdateScreenCracks(float healthPerc)
        {
            if (_crackImage == null || _crackSprites == null || _crackSprites.Length == 0) return;
           
            
            int targetIndex = -1;

            if (healthPerc <= 0.5f) targetIndex = 3; 
            else if (healthPerc <= 0.13f) targetIndex = 2; 
            else if (healthPerc <= 0.35f) targetIndex = 1; 
            else if (healthPerc <= 0.75f) targetIndex = 0; 
            else targetIndex = -1; 

            if (targetIndex != _currentCrackIndex)
            {
                _currentCrackIndex = targetIndex;
                ApplyCrackTransition();
            }
        }
        private void ApplyCrackTransition()
        {
            _crackFadeTween.Stop();

            if (_currentCrackIndex == -1)
            {
               
                _crackFadeTween = Tween.Alpha(_crackImage, endValue: 0f, duration: _crackFadeDuration).OnComplete(() => _crackImage.sprite = null);
            }
            else
            {
                if (SoundManager.instance != null)
                {
                    SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_crackSoundSFX).Play();
                }
                _crackImage.sprite = _crackSprites[_currentCrackIndex];
                _crackFadeTween = Tween.Alpha(_crackImage, endValue: 1f, duration: _crackFadeDuration);

          
                _crackPunchTween.Stop();
                _crackPunchTween = Tween.PunchScale(_crackImage.transform, strength: new Vector3(0.04f, 0.04f, 0f), duration: 0.15f);
            }
        }
        public void ChangeElementSprite(Sprite el, int elIndex)
        {
            if (elIndex == 0)
            {
                _primaryElement.sprite = el;
            }
            else
            {
                _secondaryElement.sprite = el;
            }

        }

        public void InsideItem(ItemData id, bool inside)
        {
            if (inside)
            {
                _textItem.text = "Prem F per a recollir: " + id.Name;

            }
            else
            {
                _textItem.text = "";
            }
        }

        public void InsideNpc(bool inside)
        {
            if (inside)
            {
                _textItem.text = "Prem C per a parlar";

            }
            else
            {
                _textItem.text = "";
            }
        }
    }
}