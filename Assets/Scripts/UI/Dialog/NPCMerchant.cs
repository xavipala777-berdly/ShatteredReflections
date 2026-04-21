using UnityEngine;
using UnityEngine.InputSystem;

public class NPCMerchant : MonoBehaviour
{
    [SerializeField] private GameObject dialogue;
    [SerializeField] private GameObject pointer;

    [SerializeField] InputActionReference interact;

    private bool inside = false;

    private void Awake()
    {
        interact.action.performed += Interact;
    }

    private void ActivateDialogue()
    {
        dialogue.SetActive(true);
    }

    public bool DialogueActive()
    {
        return dialogue.activeInHierarchy;
    }

   
    private void Interact(InputAction.CallbackContext context)
    {
        if (inside)
        {
            this.ActivateDialogue();
        }
       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        pointer.SetActive(true);
        inside = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        pointer.SetActive(false);
        inside = false;
        if (dialogue.activeInHierarchy)
        {
            dialogue.SetActive(false);
        }

    }
   
}
