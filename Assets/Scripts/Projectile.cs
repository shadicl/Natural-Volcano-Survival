using UnityEngine;

public class Projectile : MonoBehaviour
{

    public float damage = 5f;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 5f;

    private SFXManager sfxManager;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        sfxManager = FindFirstObjectByType<SFXManager>();

        GameObject player = GameObject.FindWithTag("Player");

        Vector2 direction = (player.transform.position - transform.position).normalized;

        rb.linearVelocity = direction * speed;

        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        print("Colliding");
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();

            if (player != null && !player.isParrying)
            {
                player.TakeDamage(damage);
                sfxManager.PlayMeteorHit();
                Destroy(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Floor"))
        {
            Destroy(gameObject);
        }
    }
}
