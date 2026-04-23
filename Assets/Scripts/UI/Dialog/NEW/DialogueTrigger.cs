using SR_MXM;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class DialogueTrigger : MonoBehaviour, IInteractable
    {

        [SerializeField] DialogueManager dialogueManager;
        [SerializeField] Dialogue dialogue;

        [SerializeField] InputActionReference interact;

        private bool inside = false;

        private void Awake()
        {
            interact.action.performed += Interact;
        }

    
        private void Interact(InputAction.CallbackContext context)
        {
            if (inside)
            {
                this.Interact();
            }

        }

        private void OnTriggerEnter2D(Collider2D collision)
        {

            inside = true;
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            inside = false;

        
            if (dialogueManager.IsDialogueActive())
            {
                dialogueManager.CloseDialogue();
            }
        }

        public void Interact()
        {
       
            if (dialogueManager.IsDialogueActive())
            {
                return;
            }

            dialogueManager.BeginDialogue(dialogue);
        }
    }
}

