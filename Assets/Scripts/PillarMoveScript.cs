using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    [SerializeField] private float pillarsSpeed = 5.0f;
    
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        transform.position += Vector3.left * (pillarsSpeed * Time.deltaTime);
    }
}
