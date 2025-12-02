using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 2f; // Velocidad de movimiento 2f
    public float jumpHeight; // Altura del salto

    // Proyectil (Pistola)
    public GameObject projectilePrefab; // Prefab del proyectil
    public Transform firePoint; // Punto desde donde se dispara el proyectil
    public int projectileDamage;
    public float projectileSpeed;
    public float projectileLife;

    // Ataque Cuerpo a Cuerpo (Espada)
    public Transform meleeAttackPoint; // Punto donde se detecta el ataque cuerpo a cuerpo
    public float meleeAttackRange; // Rango del ataque cuerpo a cuerpo
    public int meleeDamage; // Daño del ataque cuerpo a cuerpo
    public LayerMask enemyLayers; // Capas de enemigos

    public float attackDuration;
    public float attackCooldown;

    Rigidbody2D rb; // Referencia al Rigidbody2D del jugador
    Animator anim; // Referencia al Animator del jugador

    InputAction moveAction; // Acción de movimiento 
    InputAction meleeAttackAction; // Acción de ataque cuerpo a cuerpo (click izquierdo)
    InputAction rangedAttackAction; // Acción de ataque a distancia (click derecho)
    InputAction subWeaponAction; // <--- NUEVA ACCIÓN PARA ARMA SECUNDARIA (Flecha)

    SubWeapons subWeapons;

    public Transform groundCheck; // Punto para verificar si está en el suelo
    public bool isGrounded; // Estado de si está en el suelo
    public float groundCheckRadius = 0.1f; // Radio para la verificación del suelo
    public LayerMask whatIsGround; // Capa que define qué es suelo

    public static PlayerController instance;


    bool isAttacking;




    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }


        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // OBTENER REFERENCIA AL SUBWEAPONS (Asume que está en el mismo objeto)
        subWeapons = GetComponent<SubWeapons>();
        if (subWeapons == null)
            Debug.LogError("SubWeapons script no encontrado en el PlayerController GameObject. Asegúrate de adjuntarlo.");

        // Configurar movimiento (CON ZONA MUERTA)
        moveAction = new InputAction("Move", InputActionType.Value);

        // Aplica el procesador StickDeadzone(min=0.1) a las entradas combinadas (Teclado)
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d")
            .With("Processor", "StickDeadzone(min=0.1)");

        // Aplica el procesador StickDeadzone(min=0.1) al joystick de Gamepad (y a tu Joystick Táctil)
        moveAction.AddBinding("<Gamepad>/leftStick")
            .WithProcessor("StickDeadzone(min=0.1)");

        // Configurar ataque cuerpo a cuerpo (Click izquierdo o Espacio)
        meleeAttackAction = new InputAction("MeleeAttack", InputActionType.Button);
        meleeAttackAction.AddBinding("<Mouse>/leftButton");
        meleeAttackAction.AddBinding("<Keyboard>/space");
        meleeAttackAction.AddBinding("<Gamepad>/buttonSouth");

        // Configurar ataque a distancia (Click derecho)
        rangedAttackAction = new InputAction("RangedAttack", InputActionType.Button);
        rangedAttackAction.AddBinding("<Mouse>/rightButton");
        rangedAttackAction.AddBinding("<Gamepad>/buttonWest");

        // subWeaponAction configuración (Tecla 'Q' o Botón Este)
        subWeaponAction = new InputAction("SubWeapon", InputActionType.Button);
        subWeaponAction.AddBinding("<Keyboard>/q"); // Usamos 'Q' como tecla por defecto
        subWeaponAction.AddBinding("<Gamepad>/buttonEast"); // Botón Este (Círculo/B)
    }

    void OnEnable()
    {
        moveAction.Enable();

        meleeAttackAction.performed += OnMeleeAttackPerformed;
        meleeAttackAction.Enable();

        rangedAttackAction.performed += OnRangedAttackPerformed;
        rangedAttackAction.Enable();

        subWeaponAction.performed += OnSubWeaponPerformed;
        subWeaponAction.Enable();
    }

    void OnDisable()
    {
        meleeAttackAction.performed -= OnMeleeAttackPerformed;
        meleeAttackAction.Disable();

        rangedAttackAction.performed -= OnRangedAttackPerformed;
        rangedAttackAction.Disable();

        subWeaponAction.performed -= OnSubWeaponPerformed;
        subWeaponAction.Disable();

        moveAction.Disable();
    }

    void Update()
    {
        // Verificar si está en el suelo
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);

        FlipCharacter();

        // Actualizar animaciones
        if (anim != null)
            anim.SetBool("Jump", !isGrounded);
    }

    void FixedUpdate()
    {
        Movement();
        Jump();
    }

    // Callback para ataque cuerpo a cuerpo (Click izquierdo / Espacio)
    void OnMeleeAttackPerformed(InputAction.CallbackContext ctx)
    {
        if (!isAttacking)
            StartCoroutine(MeleeAttackRoutine());
    }

    // Callback para ataque a distancia (Click derecho)
    void OnRangedAttackPerformed(InputAction.CallbackContext ctx)
    {
        if (!isAttacking)
            StartCoroutine(RangedAttackRoutine());
    }

    // Callback para ataque con arma secundaria (Flecha)
    void OnSubWeaponPerformed(InputAction.CallbackContext ctx)
    {
        if (!isAttacking)
            StartCoroutine(SubWeaponAttackRoutine());
    }

    // Rutina de ataque cuerpo a cuerpo (Espada)
    IEnumerator MeleeAttackRoutine()
    {
        isAttacking = true;

        // Iniciar animación de ataque
        if (anim != null)
        {
            anim.SetTrigger("Attack");
            anim.SetBool("Attack", true);
        }

        // Ejecutar ataque cuerpo a cuerpo
        MeleeAttack();

        // Esperar duración del ataque
        yield return new WaitForSeconds(attackDuration);

        // Finalizar animación de ataque
        if (anim != null)
            anim.SetBool("Attack", false);

        // Esperar cooldown antes de permitir otro ataque
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    // Rutina de ataque a distancia (Pistola)
    IEnumerator RangedAttackRoutine()
    {
        isAttacking = true;

        // Iniciar animación de ataque
        if (anim != null)
        {
            anim.SetTrigger("Attack");
            anim.SetBool("Attack", true);
        }

        // Disparar proyectil
        Shoot();

        // Esperar duración del ataque
        yield return new WaitForSeconds(attackDuration);

        // Finalizar animación de ataque
        if (anim != null)
            anim.SetBool("Attack", false);

        // Esperar cooldown antes de permitir otro ataque
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    IEnumerator SubWeaponAttackRoutine()
    {
        if (subWeapons == null) yield break; // Salir si el componente no existe

        isAttacking = true;

        // Iniciar animación (quizás una diferente)
        if (anim != null)
        {
            // Puedes usar el mismo trigger "Attack" o crear uno específico como "SubAttack"
            anim.SetTrigger("Attack");
            anim.SetBool("Attack", true);
        }

        // Determinar la dirección de disparo
        // Vector2.right si transform.localScale.x es positivo, Vector2.left si es negativo.
        Vector2 direction = transform.localScale.x >= 0 ? Vector2.right : Vector2.left;

        // Llamar a la función de SubWeapons para disparar
        subWeapons.ShootArrow(firePoint.position, direction); // Usamos firePoint para mejor precisión

        // Esperar duración del ataque
        yield return new WaitForSeconds(attackDuration);

        // Finalizar animación
        if (anim != null)
            anim.SetBool("Attack", false);

        // Esperar cooldown
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }


    // Ataque cuerpo a cuerpo (Espada) - LÓGICA MODIFICADA
    void MeleeAttack()
    {
        if (meleeAttackPoint == null)
        {
            Debug.LogWarning("PlayerController: meleeAttackPoint no asignado.");
            return;
        }

        Debug.Log("PlayerController: Ataque cuerpo a cuerpo ejecutado");

        // Detectar enemigos en el rango de ataque
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(meleeAttackPoint.position, meleeAttackRange, enemyLayers);

        float damage = meleeDamage / 10f; // Asumiendo que quieres el daño como float

        // Aplicar daño a cada enemigo detectado
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log($"Golpeó a: {enemy.name}");

            EnemyHeatlh enemyHealth = enemy.GetComponent<EnemyHeatlh>();
            Enemy enemyScript = enemy.GetComponent<Enemy>();

            if (enemyHealth != null && enemyScript != null)
            {
                // 1. Calcular la dirección y fuerza del knockback
                Vector2 knockbackDir = enemy.transform.position.x > transform.position.x ?
                    new Vector2(enemyScript.KnockbackForceX, enemyScript.KnockbackForceY) :
                    new Vector2(-enemyScript.KnockbackForceX, enemyScript.KnockbackForceY);

                // 2. LLAMAR A LA FUNCIÓN CENTRALIZADA DE DAÑO Y MUERTE
                enemyHealth.TakeDamage(damage, knockbackDir);
            }
        }
    }

    // Ataque a distancia (Pistola)
    void Shoot()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("PlayerController: projectilePrefab o firePoint no asignados.");
            return;
        }

        Debug.Log("PlayerController: Shoot() - instanciando proyectil");
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile p = proj.GetComponent<Projectile>();
        Vector2 dir = transform.localScale.x >= 0 ? Vector2.right : Vector2.left;

        if (p != null)
        {
            p.Initialize(projectileDamage, dir, projectileSpeed, projectileLife);
        }
        else
        {
            var r = proj.GetComponent<Rigidbody2D>();
            if (r != null) r.linearVelocity = dir * projectileSpeed;
            Destroy(proj, projectileLife);
        }
    }

    public void Jump()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        // La zona muerta ahora garantiza que input.y solo será > 0 si el stick se mueve significativamente.
        if (input.y > 0 && isGrounded)
        {
            rb.AddForce(new Vector2(0, jumpHeight), ForceMode2D.Impulse);
        }
    }

    public void Movement()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        float velY = rb.linearVelocity.y;
        // La zona muerta garantiza que input.x solo será diferente de cero si el stick se mueve significativamente.
        rb.linearVelocity = new Vector2(input.x * speed, velY);

        if (anim != null)
            anim.SetBool("Walk", Mathf.Abs(rb.linearVelocity.x) > 0.01f);
    }

    public void FlipCharacter()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        if (input.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (input.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    void OnDrawGizmosSelected()
    {
        // Dibujar el punto de disparo (pistola)
        if (firePoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(firePoint.position, 0.05f);
        }

        // Dibujar el rango de ataque cuerpo a cuerpo (espada)
        if (meleeAttackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(meleeAttackPoint.position, meleeAttackRange);
        }

        // Dibujar el groundCheck
        if (groundCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}