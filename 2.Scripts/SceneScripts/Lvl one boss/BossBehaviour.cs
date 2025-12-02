using UnityEngine;
using UnityEngine.UI;

public class BossBehaviour : MonoBehaviour
{
    public Transform [] transforms; // Positions where the boss can teleport
    public GameObject flame; // Projectile to shoot at the player

    public float timeToShoot, countdown; // Shooting interval
    public float timeToTP, countdownToTP; // Teleportation interval

    public float bossHealth, currentHealth; // Boss health values
    public Image healthImg; // UI element to display boss health

    private void Start()
    {
        transform.position = transforms[1].position;
        countdown = timeToShoot;
        countdownToTP = timeToTP;
    }

    private void Update()
    {
                   
        DamageBoss();
        Countdowns();
        BossScale();
    }

    // Manage the countdowns for shooting and teleporting
    public void Countdowns() 
    {
        countdown -= Time.deltaTime;
        countdownToTP -= Time.deltaTime;
        if (countdown < 0)
        {
            ShootPlayer();
            countdown = timeToShoot;
            Teleport();
        }

        if (countdownToTP <= 0)
        {

            countdownToTP = timeToTP;
            Teleport();

        }
    }

    public void ShootPlayer() 
    {
        GameObject spell = Instantiate(flame, transform.position, Quaternion.identity);
    }

    public void Teleport() 
    {
        var initialPosition = Random.Range(0, transforms.Length);
        transform.position = transforms[initialPosition].position;
    }

    public void DamageBoss() 
    {
        currentHealth = GetComponent<Enemy>().healthPoints;
        healthImg.fillAmount = currentHealth / bossHealth;
    }

    private void OnDestroy()
    {
        BossUI.instance.BossDeActivator();
    }

    public void BossScale() 
    {
        if (transform.position.x > PlayerController.instance.transform.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameObject spell = Instantiate(flame, transform.position, Quaternion.identity);
        }
    }
}
