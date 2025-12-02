using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyname; //Nombre del enemigo
    public float healthPoints; //Vida del enemigo
    public float speed; //Velocidad del enemigo
    public float KnockbackForceX; //Fuerza de retroceso en X
    public float KnockbackForceY; //Fuerza de retroceso en Y
    public float DamageToGive; //Daño que inflige el enemigo
    public float experienceToGive; //Experiencia que otorga al ser derrotado
}
