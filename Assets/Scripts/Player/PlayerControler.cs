using UnityEngine;

public class PlayerControler : MonoBehaviour
{
     public float MoveSpeed = 5f;
     
     public Rigidbody2D Rb;

     private Vector2 Mouvement;
     
    // Update is called once per frame
    void Update()
    {
        // Impute
        Mouvement.x = Input.GetAxisRaw("Horizontal");
        Mouvement.y = Input.GetAxisRaw("Vertical");
        
    }

    void FixedUpdate()
    {
        // Mouvement 
        Rb.MovePosition(Rb.position + Mouvement * MoveSpeed * Time.fixedDeltaTime);
    }
}
