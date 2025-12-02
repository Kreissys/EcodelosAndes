using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float health; // Current health
    public float maxHealth; // Maximum health
    public Image healthImg; // Health bar image
    bool isInmune; // Immunity status
    public float inmunityTime; // Immunity duration
    Blink material; // Blink effect material
    SpriteRenderer sprite; // Player sprite renderer
    public float KnockbackForceX; // Knockback force in X
    public float KnockbackForceY; // Knockback force in Y
    Rigidbody2D rb; // Player rigidbody

    public static PlayerHealth instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start() 
    {   
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        material = GetComponent<Blink>();
        health = maxHealth;
        material.original = sprite.material;
    }

    private void Update()
    {
        healthImg.fillAmount = health / maxHealth;

        // Clamp health to maxHealth
        if (health > maxHealth)
        {
            health = maxHealth;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check for collision with enemy
        if (collision.CompareTag("Enemy") && !isInmune)
        {
            health -= collision.GetComponent<Enemy>().DamageToGive;
            StartCoroutine(Inmunity());

            if (collision.transform.position.x >= transform.position.x) // Enemy is to the right of player
            {
                rb.AddForce(new Vector2(-KnockbackForceX, KnockbackForceY), ForceMode2D.Force);
            }
            else
            {
                rb.AddForce(new Vector2(KnockbackForceX, KnockbackForceY), ForceMode2D.Force);
            }

            if (health < 0)
            {
                //Aparece la pantalla de Game Over
                print("Player Died");
            }
        }
    }

    IEnumerator Inmunity() 
    {
        isInmune = true; // Start immunity
        sprite.material = material.blink; // Change to blink material
        yield return new WaitForSeconds(inmunityTime); // Wait for immunity duration
        isInmune = false; // End immunity
        sprite.material = material.original; // Revert to original material
    }
}
