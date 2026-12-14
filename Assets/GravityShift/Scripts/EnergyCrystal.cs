
using UnityEngine;
using TMPro;

public class EnergyCrystal : MonoBehaviour
{
    private static int score = 0;
    private TMP_Text scoreText;

    void Start()
    {
        GameObject scoreObject = GameObject.Find("Score_Text");

        if (scoreObject != null)
        {
            scoreText = scoreObject.GetComponent<TMP_Text>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            score++;

            if (scoreText != null)
            {
                scoreText.text = "CRYSTALS: " + score;
            }
            else
            {
                Debug.LogError("Score_Text was not found!");
            }

            Debug.Log("CRYSTAL COLLECTED! Score: " + score);

            Destroy(gameObject);
        }
    }
}
