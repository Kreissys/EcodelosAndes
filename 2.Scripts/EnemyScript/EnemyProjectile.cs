using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public GameObject projectile;

    public float tiemToShoot;
    private float shootCooldown;

    public bool freqShooter;
    public bool watcher;

    void Start()
    {
        shootCooldown = tiemToShoot;
    }

    void Update()
    {
        if (freqShooter) 
        {
            shootCooldown -= Time.deltaTime;

            if (shootCooldown <= 0)
            {
                Shoot();

            }
        }
        
        if (watcher) 
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) 
            {
                if (Mathf.Abs(player.transform.position.y - transform.position.y) < 0.5f) 
                {
                    shootCooldown -= Time.deltaTime;
                    if (shootCooldown <= 0)
                    {
                        Shoot();
                    }
                }
            }
        }

    }


    public void Shoot() 
    {
        GameObject cross = Instantiate(projectile, transform.position, Quaternion.identity);

        if (transform.localScale.x < 0)
        {
            cross.GetComponent<Rigidbody2D>().AddForce(new Vector2(300f, 0f), ForceMode2D.Force);
        }
        else
        {
            cross.GetComponent<Rigidbody2D>().AddForce(new Vector2(-300f, 0f), ForceMode2D.Force);
        }

        shootCooldown = tiemToShoot;
    }

}
