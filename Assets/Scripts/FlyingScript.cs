using UnityEngine;

public class FlyingScript : MonoBehaviour
{

    [SerializeField] private Rigidbody2D rbPlayer;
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
}