using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    private float timer = 0.0f;
    [SerializeField] private float spawnInterval = 2;
    [SerializeField] private GameObject objectToSpawn;

    //public GameObject ObjectToSpawn;
    //public float maxyoffset;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnInterval)
        {
            PillarSpawn();
            timer = 0.0f;
        }
    }
    void PillarSpawn()
    {
        /*
        GameObject newObject = Instantiate(ObjectToSpawn, transform.position, Quaternion.identity);
        Vector3 newPosition = newObject.transform.position;

        // set y to -maxyoffset <-> maxyoffset
        float newy = Random.Range(-maxyoffset, maxyoffset);
        newPosition.y = newy;
        newObject.transform.position = newPosition;
        */

        Instantiate(objectToSpawn, transform.position, transform.rotation);
    }
}
