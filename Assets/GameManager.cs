using UnityEngine;
using TMPro; // We need this line to talk to the Text UI

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText; // This is the slot for your UI Text

    public void AddScore()
    {
        score++;
        scoreText.text = "Score: " + score;

        // Change the number 3 to however many treasures you hid!
        if (score >= 3)
        {
            scoreText.text = "YOU WIN!";
            scoreText.color = Color.green;
        }
    }
}