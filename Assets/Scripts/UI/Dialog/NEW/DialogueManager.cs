using SR_MXM;
using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SR_MXM
{
    public class DialogueManager : MonoBehaviour
    {
        [SerializeField] GameObject dialoguePanel;
        private Button dialogueButton;
        [SerializeField] TextMeshProUGUI dialogueText;
        [SerializeField] GameObject buttonPrefab;
        [SerializeField] Transform buttonsParent;

        [SerializeField] Image npcPortraitImage;

        private Coroutine typingCoroutine;
        private bool isTyping = false;

        Dialogue currentDialogue;
        int currentTextLine = 0;

        private void Awake()
        {
            dialogueButton = dialoguePanel.GetComponent<Button>();
          
            dialogueButton.onClick.AddListener(HandleDialogueInteraction);
        }

        private void HandleDialogueInteraction()
        {
            if (isTyping)
            {
                
                CompleteTextInstantly();
            }
            else
            {
              
                NextText();
            }
        }

        private void CompleteTextInstantly()
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            dialogueText.text = currentDialogue.DialogueText[currentTextLine];
            isTyping = false;
        }

        private void NextText()
        {
            currentTextLine++;
            bool textExists = currentDialogue.DialogueText.Count > currentTextLine;

            if (!textExists)
            {         
                //comprobar si tengo choices
                if (currentDialogue.Choices.Count > 0)
                {
                    ShowChoices(currentDialogue);
                }
                else
                {     
                    //si no hay choices, cerrar
                    CloseDialogue();
                }
            }
            else
            {
                //mostrar siguiente texto
                typingCoroutine = StartCoroutine(TypeText());
            }
        }

        public void BeginDialogue(Dialogue dialogue, bool isChoice = false)
        {
            currentDialogue = dialogue;
            currentTextLine = 0;

            ExecuteDialogueAction(currentDialogue.ActionOnEnter);
            isTyping = false;

            UpdatePortrait();

            // Cursor.lockState = CursorLockMode.None;
            // Cursor.visible = true;
            dialoguePanel.SetActive(true);

            dialogueButton.interactable = true;

            ClearChoices();


            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            typingCoroutine = StartCoroutine(TypeText());
        }

        private void UpdatePortrait()
        {
            if (npcPortraitImage != null)
            {
                if (currentDialogue.NPCPortrait != null)
                {
                    npcPortraitImage.sprite = currentDialogue.NPCPortrait;
                    
                    npcPortraitImage.gameObject.SetActive(true); 
                }
                else
                {
                    npcPortraitImage.gameObject.SetActive(false); 
                }
            }
        }

        private void ExecuteDialogueAction(DialogueAction action)
        {
            switch (action)
            {
                case DialogueAction.None:
                    
                    break;

                case DialogueAction.Spend5Shards:
                
                    if (GameManager._instance != null)
                    {
                        GameManager._instance.SpendShards(5);
                    }
                    else
                    {
                        Debug.LogWarning("GameManager no encontrado en la escena.");
                    }
                    break;
            }
        }

        public void CloseDialogue()
        {
            dialoguePanel.SetActive(false);
           // Cursor.lockState = CursorLockMode.Locked;
           // Cursor.visible = false;

            // NUEVO: Por seguridad, si el jugador se aleja a mitad de una frase,
            // paramos la corrutina y limpiamos los botones.
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            ClearChoices();
        }

        private IEnumerator TypeText()
        {
            isTyping = true;

            StringBuilder textToShow = new StringBuilder();
            dialogueText.text = "";

            string dialogue = currentDialogue.DialogueText[currentTextLine];

            for (int i = 0; i < dialogue.Length; i++)
            {
                textToShow.Append(dialogue[i]);
                dialogueText.text = textToShow.ToString();

                yield return new WaitForSeconds(1f / 20f);
            }

            isTyping = false;
        }

        void ShowChoices(Dialogue dialogue)
        {
            dialogueButton.interactable = false;

            foreach (Dialogue choice in dialogue.Choices)
            {
                GameObject newButton = Instantiate(buttonPrefab, buttonsParent);
                newButton.GetComponentInChildren<TextMeshProUGUI>().text = choice.OptionName;

           
                Dialogue currentChoice = choice;

                newButton.GetComponent<Button>().onClick.AddListener(() => {
                    Debug.Log("Clic en: " + currentChoice.OptionName); 
                    BeginDialogue(currentChoice, true);
                });
            }
        }

        void ClearChoices()
        {
            foreach (Transform child in buttonsParent)
            {
                Destroy(child.gameObject);
            }
        }

        public bool IsDialogueActive()
        {
            return dialoguePanel.activeInHierarchy;
        }


    }
}