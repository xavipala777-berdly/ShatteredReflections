using System;
using TMPro;
using UnityEngine;

namespace SR_MXM
{
    public class StatsUI : MonoBehaviour
    {

        [SerializeField] private TextMeshProUGUI _txtATK;
        [SerializeField] private TextMeshProUGUI _txtDEF;
        [SerializeField] private TextMeshProUGUI _txtMAXHP;
        [SerializeField] private TextMeshProUGUI _txtMAXMP;

        private void Awake()
        {
            InventoryController.OnATKChanged += ChangeATKTxt;
            InventoryController.OnDEFChanged += ChangeDEFTxt;
            InventoryController.OnMaxHpChanged += ChangeMaxHPTxt;
            InventoryController.OnMaxMpChanged += ChangeMaxMPTxt;
        }

        private void Start()
        {
            if (PlayerMegaSingleton.Instance != null && PlayerMegaSingleton.Instance.playerStats != null)
            {
                Stats stats = PlayerMegaSingleton.Instance.playerStats.stats;
                ChangeATKTxt(stats.Attack);
                ChangeDEFTxt(stats.Defense);
                ChangeMaxHPTxt(stats.MaxHP);
                ChangeMaxMPTxt(stats.MaxMp);
            }
        }
        private void ChangeMaxHPTxt(int n)
        {
            _txtMAXHP.text = "MAXHP: "+ n.ToString();
        }
        private void ChangeMaxMPTxt(float n)
        {
            _txtMAXMP.text = "MAXMP: " + n.ToString();
        }
        private void ChangeATKTxt(int n)
        {
            _txtATK.text = "ATK: " + n.ToString();
        }
        private void ChangeDEFTxt(int n)
        {
            _txtDEF.text = "DEF: " + n.ToString();

        }

        private void OnDestroy()
        {
            InventoryController.OnATKChanged -= ChangeATKTxt;
            InventoryController.OnDEFChanged -= ChangeDEFTxt;
            InventoryController.OnMaxHpChanged -= ChangeMaxHPTxt;
            InventoryController.OnMaxMpChanged -= ChangeMaxMPTxt;
        }
    }
}
