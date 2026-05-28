using SR_MXM;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SR_MXM
{
    public class DialogueTrigger : MonoBehaviour, IInteractable
    {

    
        [SerializeField] Dialogue dialogue;

        [SerializeField] InputActionReference interact;

        [SerializeField] GameObject indicator;

        public static event Action<bool> OnEnter;

        private bool inside = false;

        private void Awake()
        {
            interact.action.performed += Interact;
        }

        private void OnEnable()
        {
        
            if (interact != null)
            {
                interact.action.Enable();
                interact.action.performed += Interact;
            }
        }

        private void OnDisable()
        {
            if (interact != null)
            {
                interact.action.performed -= Interact;
            }
        }

        private void OnDestroy()
        {
            if (interact != null)
            {
                interact.action.performed -= Interact;
            }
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
            if (collision.gameObject.layer == LayerMask.NameToLayer("PlayerPushbox"))
            {
                indicator.SetActive(true);
                OnEnter?.Invoke(true);
                inside = true;  
            }
            
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            indicator.SetActive(false);
            OnEnter?.Invoke(false);
            inside = false;


            if (DialogueManager._instance != null && DialogueManager._instance.IsDialogueActive())
            {
                DialogueManager._instance.CloseDialogue();
            }
        }

        public void Interact()
        {
            if (DialogueManager._instance == null)
            {
                Debug.LogWarning("DIALOGUEMANAGER NOT FOUNDD");
                return;
            }

            if (DialogueManager._instance.IsDialogueActive())
            {
                return;
            }
            indicator.SetActive(false);
            OnEnter?.Invoke(false);
            inside = false;

            DialogueManager._instance.BeginDialogue(dialogue);
        }
    }
}

