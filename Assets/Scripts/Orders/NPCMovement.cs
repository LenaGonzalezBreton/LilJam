using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NPCMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private string stopZoneTag = "DialogueTriggerZone";
    
    public bool HaveToMove = false;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void StartMoving()
    {
        HaveToMove = true;
    }

    public void StopMoving()
    {
        HaveToMove = false;
    }

    private void FixedUpdate()
    {
        if (!HaveToMove)
            return;

        // Déplace le PNJ de droite à gauche jusqu'à la zone de déclenchement.
        Vector2 nextPosition = rb.position + Vector2.left * (moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(nextPosition);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(stopZoneTag))
            return;

        // Arrête le PNJ dès son arrivée dans la trigger zone.
        StopMoving();
    }
}
