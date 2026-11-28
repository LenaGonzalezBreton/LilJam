using Player;
using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    [Header("Configuration Joueur")]
     public int PlayerId = 1;
     public float MoveSpeed = 5f;
     public string Orientation;
     public Rigidbody2D Rb;
     public Animator Anim;

     public bool IsEmpty = true;
     
     private Vector2 Movement;

     
    void Update()
    {
        // Input
        Movement.x = Input.GetAxisRaw($"Horizontal_P{PlayerId}");
        Movement.y = Input.GetAxisRaw($"Vertical_P{PlayerId}");
        
        Anim.SetFloat("Speed", Movement.magnitude);
        Anim.SetFloat("Horizontal", Movement.x);
        Anim.SetFloat("Vertical", Movement.y);

        if (Movement.x != 0 || Movement.y != 0)
        {
            SetOrientation(Movement);
        }
        
        if(Input.GetKeyDown(KeyCode.E))
        {
            PlayerInteraction interaction = GetComponent<PlayerInteraction>();
            if (interaction != null)
            {
                interaction.TryInteract();
            }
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
            Orientation = "right";
        }
        else if (input.x < -0.5)
        {
            Orientation = "left";
        }
        
        if (input.y > 0.5)
        {
            Orientation = "up";
        }
        else if (input.y < -0.5)
        {
            Orientation = "down";
        }
    }
}
