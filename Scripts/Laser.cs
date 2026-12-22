using UnityEngine;

public class Laser : MonoBehaviour
{
    public float speed = 10f;
    public float destroyY = 6f;

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);

        if (transform.position.y > destroyY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (GameManager.Instance != null) GameManager.Instance.AddScore(15);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Meteor"))
        {
            if (GameManager.Instance != null) GameManager.Instance.AddScore(10);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}