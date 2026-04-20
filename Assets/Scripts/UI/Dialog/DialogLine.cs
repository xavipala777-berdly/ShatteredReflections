using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace SR_MXM
{

    public class DialogLine : DialogSystem
    {
        [Header ("Text Parameters")]
        private TextMeshProUGUI textHolder;
        [SerializeField] private Color textColor;


        [SerializeField] private string input;
        [SerializeField] private float delay;
        [SerializeField] private float delayBetweenLines;


        [Header("CHARACTER IMAGE")]

        [SerializeField] private Image imageHolder;
        [SerializeField] private Sprite charSprite;
        private void Awake()
        {
            textHolder = GetComponent<TextMeshProUGUI>();
            textHolder.text = "";

            
            imageHolder.sprite = charSprite;
            imageHolder.preserveAspect = true;
        }

        private void Start()
        {
            StartCoroutine(WriteText(input, textHolder, textColor, delay, delayBetweenLines));
        }



    }

}
