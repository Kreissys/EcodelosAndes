using UnityEngine;

public class ObjectDestroyer : MonoBehaviour
{
    public float secondsToDestroy; // Time in seconds before the object is destroyed
    private void Start()
    {
        Destroy(gameObject, secondsToDestroy); // Destroy the object after 2 seconds
    }
}
