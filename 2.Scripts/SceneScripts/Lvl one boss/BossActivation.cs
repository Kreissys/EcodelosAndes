using System.Collections;
using UnityEngine;

public class BossActivation : MonoBehaviour
{
    public GameObject bossGo;

    private void Start()
    {
        bossGo.SetActive(false);
    }
    // Activa la UI del jefe cuando el jugador entra en el área designada
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica si el objeto que entra en el trigger es el jugador
        if (collision.CompareTag("Player"))
        {
            // Llama al método para activar la UI del jefe
            BossUI.instance.BossActivator();
            // Inicia la corrutina para pausar al jugador
            StartCoroutine(WaitForBoss());

        }
    }

    // Coroutine para pausar al jugador por un tiempo determinado
    IEnumerator WaitForBoss() 
    {
        
        var currentSpeed = PlayerController.instance.speed;
         PlayerController.instance.speed = 0;
         bossGo.SetActive(true);
         yield return new WaitForSeconds(3f);
         PlayerController.instance.speed = 2f;
         // Destruye este objeto para evitar múltiples activaciones
         Destroy(gameObject);
    }
}
