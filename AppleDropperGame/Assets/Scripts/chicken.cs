using UnityEngine;
using System.Collections;

public class chicken : MonoBehaviour {
    
    public float chickenSpeed;
    public GameObject eggPrefab;

    private splatZone gameManager;

    void Start() {
        Invoke("dropEgg", 2.25f);
    }

    void Update() {
        transform.Translate(Vector2.right * chickenSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("chickenBarrier")) {
            chickenSpeed *= -1;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    void dropEgg() {
        GameObject egg = Instantiate <GameObject>(eggPrefab);
        egg.transform.position = transform.position;
        Invoke("dropEgg", 1f);
        
    }
}
