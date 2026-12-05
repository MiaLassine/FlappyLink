using UnityEngine;
using TMPro;

public class TriggerScoreScript : MonoBehaviour
{
    private ScoreScript scoreScript;

    void Start()
    {
        scoreScript = GameObject.FindAnyObjectByType<ScoreScript>();
    }

    private void OnTriggerEnter2D(Collider2D scoreCollider)
    {
        scoreScript.AddScore();
    }
}
