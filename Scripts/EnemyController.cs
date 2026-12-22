using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 3f;
    public float lowerBoundY = -5.5f;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (transform.position.y < lowerBoundY)
        {
            if (GameManager.Instance != null) GameManager.Instance.LoseLife();
            Destroy(gameObject);
        }
    }
}