using System.Collections;
using UnityEngine;

public class EnemyHeatlh : MonoBehaviour
{
    Enemy enemy; // Reference to the Enemy script
    public bool isDamaged; // Damage state
    public GameObject deathEffect; // Death effect prefab
    SpriteRenderer sprite; // Enemy sprite renderer
    Blink material; // Blink effect material
    Rigidbody2D rb; // Enemy rigidbody

    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        material = GetComponent<Blink>();
        enemy = GetComponent<Enemy>();
    }

    // NUEVA FUNCIÓN PÚBLICA PARA INFLIGIR DAÑO Y COMPROBAR MUERTE
    public void TakeDamage(float damageAmount, Vector2 knockbackDirection)
    {
        if (isDamaged) return; // Si ya está dañado (inmune), no aplica daño.
        // Restar puntos de salud
        enemy.healthPoints -= damageAmount;
        AudioManager.instance.PlayAudio(AudioManager.instance.hit);
        // Aplicar knockback
        rb.AddForce(knockbackDirection, ForceMode2D.Force);

        // Iniciar efecto de daño (parpadeo)
        StartCoroutine(Damager());

        // ¡VERIFICACIÓN DE MUERTE CENTRALIZADA!
        if (enemy.healthPoints <= 0)
        {
            Die();
            AudioManager.instance.PlayAudio(AudioManager.instance.enemyDead);

        }
    }

    // Función centralizada de Muerte
    private void Die()
    {
        // Instanciar efecto de muerte si existe
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
            ExperiencieScript.instance.expModifier(GetComponent<Enemy>().experienceToGive);
            AudioManager.instance.PlayAudio(AudioManager.instance.enemyDead);
        }

        // Destruir al enemigo
        Destroy(gameObject);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check for collision with projectile
        if (collision.CompareTag("Projectile"))
        {
            // Definir knockback para el proyectil
            Enemy enemyScript = enemy;
            float knockbackX = enemyScript.KnockbackForceX;
            float knockbackY = enemyScript.KnockbackForceY;
            Vector2 knockbackDir;

            if (collision.transform.position.x >= transform.position.x) // Proyectil viene de la derecha
            {
                knockbackDir = new Vector2(-knockbackX, knockbackY);
            }
            else // Proyectil viene de la izquierda
            {
                knockbackDir = new Vector2(knockbackX, knockbackY);
            }

            // Llamar a la nueva función de daño centralizada
            TakeDamage(1f, knockbackDir); // El proyectil resta 1f (según tu código original)
            AudioManager.instance.PlayAudio(AudioManager.instance.hit);
        }
    }

    IEnumerator Damager()
    {
        isDamaged = true;
        sprite.material = material.blink;
        yield return new WaitForSeconds(0.5f);
        isDamaged = false;
        sprite.material = material.original;
    }
}