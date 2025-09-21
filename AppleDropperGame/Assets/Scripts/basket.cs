using UnityEngine;
using System.Collections;

public class basket : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 rawMouse = Input.mousePosition;
        Vector3 convertedMouse = Camera.main.ScreenToWorldPoint(rawMouse);
        Vector3 pos = transform.position;

        pos.x = convertedMouse.x;
        transform.position = pos;
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.tag == "egg") {
            Destroy(collision.gameObject);
            GameObject.Find("floor").GetComponent<splatZone>().IncrementScore();
        }
    }
}
