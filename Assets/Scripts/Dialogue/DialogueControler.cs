using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    public GameObject dialogueBox;
    public TextMeshProUGUI dialogueText;
    public Sprite Object;

    [SerializeField] private NPCOrder npcOrder;
    [SerializeField] private Sprite orderBubbleSprite;

    private Image objectImage;
    private SpriteRenderer dialogueBoxRenderer;
    
    public string[] sentences;
    private int sentenceIndex = 0;
    private bool hasAlreadyTalked = false;
    private bool isInTriggerZone = false;
    private bool Finshed = false;

    private void Awake()
    {
        if (npcOrder == null)
            npcOrder = GetComponent<NPCOrder>();

        if (dialogueBox != null)
        {
            dialogueBoxRenderer = dialogueBox.GetComponent<SpriteRenderer>();

            if (objectImage == null)
                objectImage = dialogueBox.GetComponentInChildren<Image>(true);
        }
    }

    void Start()
    {
        // S'assure que la bulle et l'icône de commande sont cachées au lancement
        if (dialogueBox != null)
            dialogueBox.SetActive(false);

        if (objectImage != null)
            objectImage.gameObject.SetActive(false);
    }
    
    void Update()
    {
        if (!Finshed)
        {
            if (!hasAlreadyTalked && isInTriggerZone)
            {
                if (sentences != null && sentences.Length > 0)
                {
                    dialogueText.text = sentences[sentenceIndex];
                    hasAlreadyTalked = true;
                }
                else
                {
                    FinishDialogue();
                }
            }

            if (hasAlreadyTalked && Input.GetKeyUp(KeyCode.Space))
            {
                string currentSentence = NextSentence();
                if (currentSentence != null)
                {
                    dialogueText.text = currentSentence;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
         if (collider.CompareTag("DialogueTriggerZone") && !Finshed)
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

            // Ne ferme la bulle que si le dialogue n'est pas encore terminé
            // (sinon on laisse le sprite de l'item demandé affiché au-dessus du PNJ)
            if (!Finshed && dialogueBox != null)
                dialogueBox.SetActive(false);
        }
    }
    

    private string NextSentence()
    {
        sentenceIndex++;

        if (sentenceIndex < sentences.Length)
        {
            return sentences[sentenceIndex];
        }
        else
        {
            FinishDialogue();
        }

        return null;
    }

    private void FinishDialogue()
    {
        Finshed = true;

        if (dialogueText != null)
            dialogueText.gameObject.SetActive(false);

        Sprite requestedSprite = Object != null
            ? Object
            : (npcOrder != null && npcOrder.RequestedItem != null ? npcOrder.RequestedItem.sprite : null);

        if (objectImage != null && requestedSprite != null)
        {
            if (orderBubbleSprite != null && dialogueBoxRenderer != null)
                dialogueBoxRenderer.sprite = orderBubbleSprite;

            objectImage.sprite = requestedSprite;
            objectImage.preserveAspect = true;
            objectImage.gameObject.SetActive(true);

            if (dialogueBox != null)
                dialogueBox.SetActive(true);
        }
        else if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }
    }
}