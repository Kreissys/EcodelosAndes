using UnityEngine;

public class UICamera : MonoBehaviour
{
    public Transform player; // Reference to the player transform
    public float xPos; // Offset in the x-axis
    public float yPos; // Offset in the y-axis
    public float zPos; // Fixed z-axis position

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(player.position.x + xPos, player.position.y + yPos, zPos);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(player.position.x + xPos, player.position.y + yPos, zPos);
    }
}
