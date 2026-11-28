using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    
    [Header("Configuration Joueur")]
     public int PlayerId = 1;
     public float MoveSpeed = 5f;
     
     public Orientation POrientation;

     public string Orientation;
     
     public Rigidbody2D Rb;

     private Vector2 Movement;
     
     private 
     
     
     
    // Update is called once per frame
    void Update()
    {
        // Impute
        Movement.x = Input.GetAxisRaw($"Horizontal_P{PlayerId}");
        Movement.y = Input.GetAxisRaw($"Vertical_P{PlayerId}");

        if (Movement.x != 0 || Movement.y != 0)
        {
            Orientation = POrientation.GetOrientation(Movement);
        }
        Debug.Log($"player{PlayerId} orantation " + Orientation);
    }

    void FixedUpdate()
    {
        // Mouvement 
        Movement = Movement.normalized;
        Rb.MovePosition(Rb.position + Movement * MoveSpeed * Time.fixedDeltaTime);
    }
}
