using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SR_MXM
{
    public class BossUI : MonoBehaviour
    {
        [SerializeField] private RectMask2D _bossHpMask;
        [SerializeField] private RectTransform _bossHpBar;
        [SerializeField] private TextMeshProUGUI _textHP;
        [SerializeField] private MissatgeGlobal _eventArribarBoss;
        [SerializeField] private GameObject HUD;
        private void OnEnable()
        {
            _eventArribarBoss.OnEvent += UIBossShow;
            EnemyController.updateBossHp += ChangeVisualHealth;
        }
        private void OnDisable()
        {
            _eventArribarBoss.OnEvent -= UIBossShow;
            EnemyController.updateBossHp -= ChangeVisualHealth;
        }
        public void UIBossShow()
        {
            HUD.gameObject.SetActive(true);
        }
        public void ChangeVisualHealth(float hp, int maxHealth)
        {
            float width = hp * (_bossHpBar.rect.width - _bossHpMask.padding.x) / maxHealth;
            float newMask = (_bossHpBar.rect.width - _bossHpMask.padding.x - _bossHpMask.padding.z) + _bossHpMask.padding.z - width;
            Vector4 padding = _bossHpMask.padding;
            padding.z = newMask;
            _bossHpMask.padding = padding;
            //_textHP.text = hp + " / " + maxHealth;
        }

    }

}
