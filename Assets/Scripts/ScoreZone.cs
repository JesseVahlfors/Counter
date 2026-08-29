using UnityEngine;
public class ScoreZone : MonoBehaviour
{
    [SerializeField] private int points = 10;
    [SerializeField] GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            gameManager.AddScore(points);
        }
    }


}
