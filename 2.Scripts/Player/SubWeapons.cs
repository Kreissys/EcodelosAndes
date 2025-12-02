// SubWeapons.cs (COMPLETO Y MODIFICADO)
using UnityEngine;

public class SubWeapons : MonoBehaviour
{

    public int HeartCost; // Asumiendo un costo por defecto de 1
    public GameObject arrow;
    public float arrowForce; // Nueva variable para la fuerza

    // NO necesitamos Start ni Update aquí, la activación vendrá desde PlayerController

    // NUEVA FUNCIÓN PÚBLICA llamada por PlayerController
    public void ShootArrow(Vector3 position, Vector2 direction)
    {
        // 1. Verificar si hay suficientes "corazones" (recurso/munición)
        if (Hearts.instance != null && arrow != null && HeartCost <= Hearts.instance.heartsAmount)
        {
            // 2. Consumir el recurso
            Hearts.instance.SubItem(-HeartCost);
            AudioManager.instance.PlayAudio(AudioManager.instance.arrow);
            // 3. Instanciar la flecha (subitem)
            // Usamos la posición del PlayerController, no la del propio SubWeapons (que es solo un componente)
            GameObject subitem = Instantiate(arrow, position, Quaternion.Euler(0,0,-47));

            

            // 4. Aplicar la fuerza en la dirección del jugador
            // La dirección puede ser (1f, 0f) o (-1f, 0f) dependiendo de si el jugador mira a la derecha o izquierda.
            subitem.GetComponent<Rigidbody2D>().AddForce(direction * arrowForce, ForceMode2D.Force);
            //subitem.transform.localScale = new Vector2(-1, -1);
        }
    }
}