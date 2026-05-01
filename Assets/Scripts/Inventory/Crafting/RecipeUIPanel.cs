using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SR_MXM
{
    public class RecipeUIPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameRecipe;
        [SerializeField] private Image iconRequiredMat1;
        [SerializeField] private TextMeshProUGUI amountMat1;
        [SerializeField] private Image iconRequiredMat2;
        [SerializeField] private TextMeshProUGUI amountMat2;
        [SerializeField] private Image iconOutputItem2;
        [SerializeField] private TextMeshProUGUI amountOutputItem2;
        [SerializeField] private TextMeshProUGUI requestedShards;
        [SerializeField] private Button craftButton;

        public CraftManager craftManager;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            gameObject.SetActive(false);
        }

        public void Init(Crafts recipe)
        {
            if(!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            Debug.Log(recipe.OutputItem.OutputItem.Name);
            nameRecipe.text = recipe.OutputItem.OutputItem.Name;
            requestedShards.text = "Cost: " + recipe.RequiredShards + " Shards";
            amountMat1.text = "Amount: " + recipe.InputItem[0].amount;
            amountMat2.text = "Amount: " + recipe.InputItem[0].amount;
            amountOutputItem2.text = "Amount: " + recipe.OutputItem.amount;
            iconRequiredMat1.sprite = recipe.InputItem[0].ItemRequirements.Icon;
            iconRequiredMat2.sprite = recipe.InputItem[1].ItemRequirements.Icon;
            iconOutputItem2.sprite = recipe.OutputItem.OutputItem.Icon;
            craftButton.onClick.RemoveAllListeners();
            craftButton.onClick.AddListener(() => { craftManager.Craft(recipe); });
        }
    }
}
