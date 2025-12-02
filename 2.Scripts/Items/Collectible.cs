using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int arrowsToGive;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Hearts.instance.SubItem(arrowsToGive);
            Destroy(gameObject);
        }
    }
}
