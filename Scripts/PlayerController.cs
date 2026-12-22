using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    public GameObject laserPrefab;
    public Transform firePoint;
    public float fireRate = 0.25f;
    public AudioClip laserClip;

    private float nextFire = 0f;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        float moveX = Input.GetAxis("Horizontal");
        Vector3 pos = transform.position + Vector3.right * moveX * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -2.3f, 2.3f);
        transform.position = pos;

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && Time.time >= nextFire)
        {
            nextFire = Time.time + fireRate;
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.6f;
            if (laserPrefab != null)
            {
                Instantiate(laserPrefab, spawnPos, Quaternion.identity);
            }
            if (audioSource != null && laserClip != null)
            {
                audioSource.PlayOneShot(laserClip);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Meteor"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife();
            }
            Destroy(other.gameObject);
        }
    }
}