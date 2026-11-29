using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    public GameObject dialogueBox;
    public TextMeshProUGUI dialogueText;
    public Image Object;
    
    public string[] sentences;
    private int sentenceIndex = 0;
    private bool hasAlreadyTalked = false;
    private bool isInTriggerZone = false;
    private bool Finshed = false;

    void Start()
    {
        // S'assure que la bulle est cachée au lancement
        if (dialogueBox != null)
            dialogueBox.SetActive(false);
    }
    
    void Update()
    {
        if (!Finshed)
        {
            if (!hasAlreadyTalked && isInTriggerZone)
            {
                dialogueText.text = sentences[sentenceIndex];
                hasAlreadyTalked = true;
            }

            if (hasAlreadyTalked && Input.GetKeyUp(KeyCode.Space))
            {
                
                string currentSentence = NextSentence();
                if (currentSentence != null)
                {
                    dialogueText.text = sentences[sentenceIndex];
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
         if (collider.CompareTag("DialogueTriggerZone")&& !Finshed)
         {
             if (!this.isInTriggerZone)
             {
                 this.isInTriggerZone = true;
                 dialogueBox.SetActive(true);
             }
         }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("DialogueTriggerZone"))
        {
            isInTriggerZone = false;
            dialogueBox.SetActive(false);
        }
    }
    

    private string NextSentence()
    {
        sentenceIndex++;

        if (sentenceIndex < sentences.Length )
        {
            return sentences[sentenceIndex];
        }
        else
        {
            Finshed = true;
            dialogueBox.SetActive(false);
        }

        return null;
    }
}