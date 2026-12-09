using UnityEngine;

public class Shooter : MonoBehaviour
{

    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject firePoint;

    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float shootRange = 20f;

    private Transform player;
    private float nextAttackTime = 0f;

    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (player == null)
        {
            return;
        }

        // Sprite Flip Check

        if (player.position.x < transform.position.x)
        {
            spriteRenderer.flipX = true;
        }
        else if (player.position.x > transform.position.x)
        {
            spriteRenderer.flipX = false;
        }

        // Distance check (shoot)
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= shootRange)
        {
            
            if (Time.time >= nextAttackTime)
            {
                Shoot();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    private void Shoot()
    {
        Instantiate(projectilePrefab, firePoint.transform.position, Quaternion.identity);
    }
}
