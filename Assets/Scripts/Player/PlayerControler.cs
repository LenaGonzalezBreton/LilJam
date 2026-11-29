using Player;
using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    [Header("Configuration Joueur")] public int PlayerId = 1;
    public float MoveSpeed = 5f;
    public OrientationType Orientation;
    public KeyCode InteractKey = KeyCode.E;
    [SerializeField] private PlayerInventory inventory;
    private PlayerInteraction interaction;
    
    public enum OrientationType
    {
        Top,
        Bottom,
        Left,
        Right
    }
    
    private Rigidbody2D Rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    public bool IsEmpty = true;
     
    private Vector2 Movement;

    void Start()
    {
        Rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        inventory = GetComponent<PlayerInventory>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        interaction = GetComponent<PlayerInteraction>();
    }
     
    void Update()
    {
        // Input
        Movement.x = Input.GetAxisRaw($"Horizontal_P{PlayerId}");
        Movement.y = Input.GetAxisRaw($"Vertical_P{PlayerId}");
        
        animator.SetFloat("Speed", Movement.magnitude);
        animator.SetBool("IsCarrying", !inventory.IsEmpty);

        if (Movement.x != 0 || Movement.y != 0)
        {
            SetOrientation(Movement);
        }

        if (Input.GetKeyDown(InteractKey) && interaction != null)
        {
            interaction.TryInteract();
        }
    }

    void FixedUpdate()
    {
        // Movement 
        Movement = Movement.normalized;
        Rb.MovePosition(Rb.position + Movement * MoveSpeed * Time.fixedDeltaTime);
    }

    private void SetOrientation(Vector2 input)
    {
        if (input.x > 0.5)
        {
            Orientation = OrientationType.Right;
        }
        else if (input.x < -0.5)
        {
            Orientation = OrientationType.Left;
        }
        
        if (input.y > 0.5)
        {
            Orientation = OrientationType.Top;
        }
        else if (input.y < -0.5)
        {
            Orientation = OrientationType.Bottom;
        }
        
        if (Orientation == OrientationType.Left)
            spriteRenderer.flipX = false;
        else if (Orientation == OrientationType.Right)
            spriteRenderer.flipX = true;
    }
}
