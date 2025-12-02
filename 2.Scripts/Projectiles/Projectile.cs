using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    public int damage;
    public float speed = 12f;
    public float life = 2f;
    public bool destroyOnHit = true;
    public bool ignorePlayerCollision = true;

    Rigidbody2D rb;
    Collider2D col;
    Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();

        // Ajustes seguros para proyectil
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Discrete;

        if (col != null)
            col.isTrigger = true;
    }

    public void Initialize(int damageValue, Vector2 dir, float speedValue, float lifeValue)
    {
        damage = damageValue;
        direction = dir.normalized;
        speed = speedValue;
        life = lifeValue;

        if (rb != null)
            rb.linearVelocity = direction * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (ignorePlayerCollision)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var playerCol = player.GetComponent<Collider2D>();
                if (playerCol != null && col != null)
                    Physics2D.IgnoreCollision(col, playerCol);
            }
        }

        Debug.Log($"Projectile.Initialize dir:{direction} speed:{speed} life:{life}");

        Destroy(gameObject, life);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Ignorar colisión con el jugador
        if (other.CompareTag("Player"))
            return;

        // El EnemyHealth ya maneja el daño en su propio OnTriggerEnter2D
        // Solo necesitamos destruir el proyectil si toca algo
        if (destroyOnHit)
        {
            Debug.Log($"Projectile destruido al chocar con {other.name}");
            Destroy(gameObject);
        }
    }
}