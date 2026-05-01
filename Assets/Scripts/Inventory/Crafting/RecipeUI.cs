using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SR_MXM
{
    public class RecipeUI : MonoBehaviour, IPointerClickHandler
    {

        [Header("Side Recipe")]
        [SerializeField] private Crafts recipe;
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI name;

        [Header("Full Recipe")]
        [SerializeField] private RecipeUIPanel panel;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (recipe != null)
            {
                panel.Init(recipe);
            }

        }

        void Start()
        {
            icon.sprite = recipe.OutputItem.OutputItem.Icon;
            name.text = recipe.OutputItem.OutputItem.Name;
        }

    }
}