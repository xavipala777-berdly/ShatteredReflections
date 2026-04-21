using System.Collections;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SR_MXM
{
    public class DialogLine : DialogSystem, IPointerClickHandler
    {
        [Header("Text Parameters")]
        private TextMeshProUGUI textHolder;
        [SerializeField] private Color textColor;
        [SerializeField] private string input;
        [SerializeField] private float delay;
        [SerializeField] private float delayBetweenLines;

        [Header("CHARACTER IMAGE")]
        [SerializeField] private Image imageHolder;
        [SerializeField] private Sprite charSprite;

        [Header("INPUT")]
        [SerializeField] InputActionReference interact;

        private IEnumerator lineAppear;

        private void Awake()
        {
            textHolder = GetComponent<TextMeshProUGUI>();
            textHolder.text = "";

            imageHolder.sprite = charSprite;
            imageHolder.preserveAspect = true;
            interact.action.performed += FastPass;
        }

        private void OnEnable()
        {
          
            ResetLine();
            finished = false;
            nextLineTriggered = false;
            textHolder.text = "";

            lineAppear = WriteText(input, textHolder, textColor, delay);
            StartCoroutine(lineAppear);
        }

        private void FastPass(InputAction.CallbackContext context)
        {
            
            if (!gameObject.activeInHierarchy) return;

            if (textHolder.text != input)
            {
            
                StopAllCoroutines();
                textHolder.text = input;
            }
            else
            {
               
                finished = true;
            }
        }

       
        public void OnPointerClick(PointerEventData eventData)
        {
            FastPass(default);
        }

        private void ResetLine()
        {
            textHolder = GetComponent<TextMeshProUGUI>();
            textHolder.text = "";
            finished = false;
        }

    }
}