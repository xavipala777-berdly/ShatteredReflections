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
        public static DialogueManager _instance;

        [SerializeField] GameObject dialoguePanel;
        private Button dialogueButton;
        [SerializeField] TextMeshProUGUI dialogueText;
        [SerializeField] GameObject buttonPrefab;
        [SerializeField] Transform buttonsParent;

        [SerializeField] Image npcPortraitImage;

     
        [Header("Animation Settings")]
        [SerializeField] float animationDuration = 0.25f; 
        [SerializeField] float hiddenYOffset = -500f;    

        private RectTransform panelRect;
        private Vector2 visiblePosition;
        private Vector2 hiddenPosition;
        private Coroutine panelAnimCoroutine;

        private Coroutine typingCoroutine;
        private bool isTyping = false;

        Dialogue currentDialogue;
        int currentTextLine = 0;

        [Header("Shop System")]
        [SerializeField] private ShopManager shopManager; 

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Debug.Log("DIALOGUE MANAGER JA CREAT");
                Destroy(gameObject);
                return;
            }

            _instance = this;


            dialogueButton = dialoguePanel.GetComponent<Button>();
            dialogueButton.onClick.AddListener(HandleDialogueInteraction);

      
            panelRect = dialoguePanel.GetComponent<RectTransform>();
            visiblePosition = panelRect.anchoredPosition; 
            hiddenPosition = visiblePosition + new Vector2(0, hiddenYOffset); 

            
            panelRect.anchoredPosition = hiddenPosition;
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
                if (currentDialogue.Choices.Count > 0) //si hi han eleccions mostra les opcions
                {
                    ShowChoices(currentDialogue);
                }
                else //si no (no hi ha mes dialegs seguents) tanca el dialeg
                {
                    CloseDialogue();
                }
            }
            else
            {
                typingCoroutine = StartCoroutine(TypeText());
            }
        }

        public void BeginDialogue(Dialogue dialogue, bool isChoice = false)
        {
            PlayerAttack.LockShoot(true);
            Cursor.visible = true;
            currentDialogue = dialogue;
            currentTextLine = 0;

            ExecuteDialogueAction(currentDialogue.ActionOnEnter);
            isTyping = false;

            UpdatePortrait();

           
            dialoguePanel.SetActive(true);
            dialogueButton.interactable = true;

            ClearChoices();

            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

          
            if (panelAnimCoroutine != null) StopCoroutine(panelAnimCoroutine);
            panelAnimCoroutine = StartCoroutine(AnimatePanel(visiblePosition, false));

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

        private void ExecuteDialogueAction(DialogueAction action) //funcions que poden tenir el dialegs segons el seu Enum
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
                        Debug.LogWarning("GameManager no trobat.");
                    }
                    break;

                case DialogueAction.OpenShop:
                    if (shopManager != null)
                    {
                        shopManager.OpenShop();
                        CloseDialogue(); 
                    }
                    
                    break;
            }
        }

        public void CloseDialogue()
        {
            if (this == null) return;

            PlayerAttack.LockShoot(false);

            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            ClearChoices();

         
            if (panelAnimCoroutine != null) StopCoroutine(panelAnimCoroutine);

      
            if (gameObject.activeInHierarchy)
            {
                panelAnimCoroutine = StartCoroutine(AnimatePanel(hiddenPosition, true));
            }
        }

    
        private IEnumerator AnimatePanel(Vector2 targetPosition, bool deactivateAtEnd)
        {
            Vector2 startPosition = panelRect.anchoredPosition;
            float elapsedTime = 0f;

            while (elapsedTime < animationDuration)
            {
         
                panelRect.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, elapsedTime / animationDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

      
            panelRect.anchoredPosition = targetPosition;

            if (deactivateAtEnd)
            {
                dialoguePanel.SetActive(false);
            }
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