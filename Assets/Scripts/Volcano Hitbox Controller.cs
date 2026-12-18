using UnityEngine;

public class VolcanoHitboxController : MonoBehaviour
{
    [SerializeField] private Volcano volcano;
    public float damage = 20f;

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            volcano.TakeDamage(damage);
            collision.transform.position = volcano.playerSpawn.transform.position;
        }
    }
}
