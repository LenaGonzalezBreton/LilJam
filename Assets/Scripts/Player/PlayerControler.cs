using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    
    [Header("Configuration Joueur")]
     public int PlayerId = 1;
     public float MoveSpeed = 5f;
     
     public Rigidbody2D Rb;

     private Vector2 Mouvement;
     
     
     
    // Update is called once per frame
    void Update()
    {
        // Impute
        Mouvement.x = Input.GetAxisRaw($"Horizontal_P{PlayerId}");
        Mouvement.y = Input.GetAxisRaw($"Vertical_P{PlayerId}");
        
    }

    void FixedUpdate()
    {
        // Mouvement 
        Mouvement = Mouvement.normalized;
        Rb.MovePosition(Rb.position + Mouvement * MoveSpeed * Time.fixedDeltaTime);
    }
}
