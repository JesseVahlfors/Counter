using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int score;
    [SerializeField] TMP_Text scoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "Score : " + score;
    }
}
