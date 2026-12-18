using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform player;

    [SerializeField] private float aggroRange = 5f;
    [SerializeField] private float aggroSpeed = 6f;

    [SerializeField] private float maxHealth = 1f;
    private float health;

    [SerializeField] private float damageAmount = 5f;

    private SFXManager sfxManager;
    public bool canBeParried = true;

    private Rigidbody2D rb;
    private bool isAggro = false;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        sfxManager = FindFirstObjectByType<SFXManager>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Start()
    {
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {

        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        isAggro = distance <= aggroRange;
    }

    private void FixedUpdate()
    {
        if (isAggro)
        {
            float directionX = Mathf.Sign(player.position.x - rb.position.x);

            spriteRenderer.flipX = directionX > 0f;

            Vector2 velocity = rb.linearVelocity;
            velocity.x = directionX * aggroSpeed;

            rb.linearVelocity = velocity;
        }
        else
        {
            Vector2 velocity = rb.linearVelocity;
            velocity.x = 0f;

            rb.linearVelocity = velocity;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponent<Player>();

            if (player != null && !player.isParrying)
            {
                player.TakeDamage(damageAmount);
                sfxManager.PlayMeteorHit();
            }
        }
    }

    public void TakeDamage(float amount)
    {
        health = Mathf.Clamp(health - amount, 0f, 100f);

        if (health <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
    }
}
