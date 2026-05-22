using UnityEngine;

public class Treasure : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        // This automatically finds your GameManager in the scene when the game starts
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        // This makes the treasure spin slowly in the air so it looks cool!
        transform.Rotate(Vector3.up * 50f * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        // 1. Tell the Console exactly what just touched the coin
        Debug.Log("The coin was just touched by: " + other.gameObject.name);

        // 2. Use CompareTag instead of checking the exact name (Much safer!)
        if (other.CompareTag("Player"))
        {
            // 3. Double-check that the GameManager actually exists before adding a point
            if (gameManager != null)
            {
                gameManager.AddScore();
            }
            else
            {
                Debug.LogWarning("GameManager is missing!");
            }

            Destroy(gameObject); // Delete the treasure from the map
        }
    }
}