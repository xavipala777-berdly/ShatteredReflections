using System.Collections.Generic;
using UnityEngine;



namespace SR_MXM
{
    //Cada dialeg amb un NPC és un SO
    public enum DialogueAction
    {
        None,          
        Spend5Shards,
        OpenShop

    }

    [CreateAssetMenu(menuName = "New Dialogue", fileName = "New Dialogue")]
    public class Dialogue : ScriptableObject
    {

        [SerializeField] List<Dialogue> choices = new List<Dialogue>(); //lista d'eleccions (si en té) per accedir al seguent dialeg
        [SerializeField] Sprite npcPortrait; //sprite per mostrar quí parla
        [SerializeField] string optionName; //nom de l'opció (en cas que s'accedeixi amb una eleccio
        [SerializeField] List<string> dialogueText; //dialeg
        [SerializeField] DialogueAction actionOnEnter = DialogueAction.None; //enum amb l'accio que executarà el DialogueManager

    
        //Getters
        public string OptionName => optionName;
        public List<Dialogue> Choices => choices;
        public List<string> DialogueText => dialogueText;
        public DialogueAction ActionOnEnter => actionOnEnter;
        public Sprite NPCPortrait => npcPortrait;
    }

}
