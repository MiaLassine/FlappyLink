using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    [SerializeField] private float pillarsSpeed = 5.0f;
    [SerializeField] private float cleanerPosition = -10.0f;
    
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        transform.position += Vector3.left * (pillarsSpeed * Time.deltaTime);
        if(transform.position.x < cleanerPosition)
        {
            Destroy(gameObject);
        }
    }
}
