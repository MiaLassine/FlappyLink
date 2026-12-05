using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    private float timer = 0.0f;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private GameObject objectToSpawn;

    //[SerializeField] private float maxHeightToSpawn;
    //[SerializeField] private float minHeightToSpawn;

    [SerializeField] private float spawnOffSetY = 2.0f;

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

        // set y to minHeightToSpawn <-> maxHeightToSpawn
        float newy = Random.Range(minHeightToSpawn, maxHeightToSpawn);
        newPosition.y = newy;
        newObject.transform.position = newPosition;
        */

        float maxHeightToSpawn = transform.position.y + spawnOffSetY;
        float minHeightToSpawn = transform.position.y - spawnOffSetY;

        Vector3 pillarPosition = new Vector3(transform.position.x, Random.Range(minHeightToSpawn, maxHeightToSpawn), 0.0f);
        Instantiate(objectToSpawn, pillarPosition, transform.rotation);
    }
}
