using System.Collections.Generic;
using UnityEngine;



namespace SR_MXM
{
    public enum DialogueAction
    {
        None,          
        Spend5Shards,
        OpenShop

    }

    [CreateAssetMenu(menuName = "New Dialogue", fileName = "New Dialogue")]
    public class Dialogue : ScriptableObject
    {

        [SerializeField] List<Dialogue> choices = new List<Dialogue>();

        [SerializeField] Sprite npcPortrait;

        [SerializeField] string optionName;
        [SerializeField] List<string> dialogueText;

        [SerializeField] DialogueAction actionOnEnter = DialogueAction.None;

        public string OptionName
        {
            get
            {
                return optionName;
            }
        }

        public List<Dialogue> Choices
        {
            get
            {
                return choices;
            }
        }

        public List<string> DialogueText
        {
            get
            {
                return dialogueText;
            }
        }

        public DialogueAction ActionOnEnter
        {
            get { return actionOnEnter; }
        }

        public Sprite NPCPortrait
        {
            get { return npcPortrait; }
        }
    }

}
