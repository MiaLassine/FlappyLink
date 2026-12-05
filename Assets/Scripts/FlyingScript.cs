using UnityEngine;

public class FlyingScript : MonoBehaviour
{

    [SerializeField] private Rigidbody2D rbPlayer;
    [SerializeField] private GameManagerScript gameManagerScript;
    public float flyStrength = 2.0f;


    void Start()
    {
        rbPlayer = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rbPlayer.linearVelocityY = flyStrength;
        }
    } 

    void OnCollisionEnter2D(Collision2D colliderInfo)
    {
        gameManagerScript.EndGame();
    }
}