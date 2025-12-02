using UnityEngine;

public class GoldCoins : MonoBehaviour
{

    public float cashToGive;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            BankAccount.instance.Money(cashToGive);
            AudioManager.instance.PlayAudio(AudioManager.instance.gems);
            Destroy(gameObject);
        }
    }
}
