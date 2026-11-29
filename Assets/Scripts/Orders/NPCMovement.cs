using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NPCMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private string stopZoneTag = "DialogueTriggerZone";

    private Rigidbody2D rb;
    private bool isMoving = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!isMoving)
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
        isMoving = false;
    }
}
