using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class splatZone : MonoBehaviour
{

    public int score;
    public TextMeshProUGUI scoreText;
    private List<GameObject> baskets;
    public GameObject basketPrefab;

    public bool isGameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baskets = new List<GameObject>();
        float bottomEdge = transform.position.y + 0.5f;

        for (int i = 0; i < 3; i++) {
            GameObject basket = Instantiate <GameObject>(basketPrefab);
            Vector3 pos = basket.transform.position;
            pos.y = bottomEdge + (i*.6f);
            basket.transform.position = pos;
            baskets.Add(basket);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.Space)){
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // Egg collisions
    void OnCollisionEnter2D(Collision2D collision) {
        int topBasket = baskets.Count - 1;

        if (topBasket > -1) {
            Destroy(baskets[topBasket]);
            baskets.RemoveAt(topBasket);
        }
        if (baskets.Count == 0) {
            isGameOver = true;
            scoreText.text = "GAME OVER -> Press SPACE to restart";
        }

        if (collision.gameObject.tag == "egg") {
            Destroy(collision.gameObject);
        }
    }

    // Score
    public void IncrementScore() {
        score++;
        scoreText.text = "Score: " + score.ToString();
        Debug.Log("Score: " + score);
    }
}
