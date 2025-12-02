using System.Collections;
using UnityEngine;
public class EnemyMovements : MonoBehaviour
{
    float speed; // Velocidad del enemigo
    Rigidbody2D rb; // Componente Rigidbody2D del enemigo
    Animator anim; // Componente Animator del enemigo

    public bool isStatic; // Indica si el enemigo es estático
    public bool isWalker; // Indica si el enemigo es un caminante
    public bool isPatrol; // Indica si el enemigo patrulla entre dos puntos
    public bool isWaiting; // Estado de espera del enemigo
    public bool walksRight; // Indica si el enemigo camina hacia la derecha
    public bool shouldWaid; // Indica si el enemigo debe esperar al llegar a los puntos de patrulla
    public float timeToWait; // Tiempo que el enemigo espera en los puntos de patrulla
    


    public Transform wallCheck, pitCheck, groundCheck; // Puntos de chequeo para paredes, precipicios y suelo
    public bool wallDetected, pitDetected, isGround; // Estados de detección
    public float detetectionRadius = 0.2f; // Radio de detección (aumentado por defecto)
    public LayerMask whatIsGround; // Capa que define qué es suelo

    public Transform pointA, pointB; // Puntos de patrulla 
    bool goToA, goToB; // Estados de patrulla

    void Start()
    {
        speed = GetComponent<Enemy>().speed;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // NUEVO: Inicializar la patrulla
        if (isPatrol)
        {
            goToA = true; // Empezar yendo hacia el punto B
        }
    }

    void Update()
    {
        // Verificar detecciones solo si los transforms están asignados
        isGround = Physics2D.OverlapCircle(groundCheck.position, detetectionRadius, whatIsGround);

        if (pitCheck != null)
        {
            // Si NO hay suelo delante = hay un precipicio
            pitDetected = !Physics2D.OverlapCircle(pitCheck.position, detetectionRadius, whatIsGround);
        }
        if (wallCheck != null)
        {
            // Si hay suelo en el wallCheck = hay una pared
            wallDetected = Physics2D.OverlapCircle(wallCheck.position, detetectionRadius, whatIsGround);
        }
        // Girar si detecta obstáculo
        if ((pitDetected || wallDetected) && isGround)
        {
            Flip();
        }
    }

    private void FixedUpdate()
    {
        if (isStatic)
        {
            anim.SetBool("Idle", true);
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            return;
        }
        if (isWalker)
        {
            anim.SetBool("Idle", false);
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            // Calcular velocidad sin Time.deltaTime (FixedUpdate ya lo maneja)
            float moveSpeed = walksRight ? speed : -speed;
            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
        }
        if (isPatrol)
        {
            
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            if (goToA)
            {

                if (!isWaiting)
                {
                    anim.SetBool("Idle", false);
                    // Mover hacia el punto A
                    Vector2 direction = (pointA.position - transform.position).normalized;
                    rb.velocity = new Vector2(direction.x * speed, rb.velocity.y);
                }
                
                // Verificar si llegó al punto A
                if (Vector2.Distance(transform.position, pointA.position) < 0.2f)
                {

                    if (shouldWaid)
                    {
                        StartCoroutine(Waiting());
                    }


                    goToA = false;
                    goToB = true;
                    
                }
            }
            else if (goToB)
            {

                if (!isWaiting)
                {
                    anim.SetBool("Idle", false);
                    // Mover hacia el punto B
                    Vector2 direction = (pointB.position - transform.position).normalized;
                    rb.velocity = new Vector2(direction.x * speed, rb.velocity.y);
                }
                    
                // Verificar si llegó al punto B
                if (Vector2.Distance(transform.position, pointB.position) < 0.2f)
                {

                    if (shouldWaid)
                    {
                        StartCoroutine(Waiting());
                    }

                    goToB = false;
                    goToA = true;
                   
                }
            }
        }
    }

    IEnumerator Waiting() 
    {
        anim.SetBool("Idle", true);
        isWaiting = true;
        yield return new WaitForSeconds(timeToWait);
        Flip();

        isWaiting = false;        
        anim.SetBool("Idle", false);
    }

    public void Flip()
    {
        walksRight = !walksRight;
        // Corregir el flip: solo invertir el eje X
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // Visualizar los puntos de detección en el editor
    private void OnDrawGizmosSelected()
    {
        if (pitCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(pitCheck.position, detetectionRadius);
        }
        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(wallCheck.position, detetectionRadius);
        }
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, detetectionRadius);
        }

        // NUEVO: Visualizar puntos de patrulla
        if (isPatrol && pointA != null && pointB != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.3f);
            Gizmos.DrawWireSphere(pointB.position, 0.3f);
        }
    }
}