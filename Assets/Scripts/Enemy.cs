using UnityEngine;
using System.Collections.Generic; // Necessário para List<T>

public class EnemyWaypointMovement : MonoBehaviour
{
    // --- Variáveis Públicas (Configurações no Inspector) ---

    [Header("Waypoints")]
    public List<Transform> waypoints; // Atribua seus waypoints no Inspector

    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float waypointReachedDistance = 0.1f;
    public bool loop = true;

    [Header("Combat Settings")]
    public float damage = 10f;
    public float attackCooldown = 1f;
    public float knockbackForce = 15f;

    // --- Variáveis Privadas ---

    private Rigidbody2D rb;
    private int currentWaypointIndex = 0;
    private Vector2 movementDirection;
    private float lastAttackTime; // Para controlar o tempo entre ataques

    // --- Funções Principais da Unity ---

    void Start()
    {
        // Certifique-se de que o inimigo tem um Rigidbody2D
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D component missing on enemy! Cannot move or jump.");
            enabled = false;
            return;
        }

        // Validação de waypoints
        if (waypoints == null || waypoints.Count == 0)
        {
            Debug.LogError("No waypoints assigned to the enemy!");
            enabled = false;
            return;
        }

        // Começa a mover em direção ao primeiro waypoint
        SetTargetWaypoint(currentWaypointIndex);
    }

    void FixedUpdate()
    {
        MoveTowardsWaypoint();
        CheckIfWaypointReached();
    }

    // --- Funções de Movimento ---

    void SetTargetWaypoint(int index)
    {
        if (waypoints.Count == 0) return;

        currentWaypointIndex = index;
        
        Vector2 targetPosition = waypoints[currentWaypointIndex].position;
        // Calcula e normaliza a direção
        movementDirection = (targetPosition - (Vector2)transform.position).normalized;
    }

    /// <summary>
    /// Move o inimigo em direção ao waypoint, preservando a velocidade vertical (Y).
    /// </summary>
    void MoveTowardsWaypoint()
    {
        if (waypoints.Count == 0) return;

        // Recalcula a direção em cada frame para melhor correção de caminho
        Vector2 targetPosition = waypoints[currentWaypointIndex].position;
        movementDirection = (targetPosition - (Vector2)transform.position).normalized;

        // Modifica apenas a velocidade X, preservando a velocidade Y (para o salto/gravidade)
        rb.linearVelocity = new Vector2(movementDirection.x * moveSpeed, rb.linearVelocity.y);
    }

    void CheckIfWaypointReached()
    {
        if (waypoints.Count == 0) return;

        float distanceToWaypoint = Vector2.Distance(transform.position, waypoints[currentWaypointIndex].position);

        // Se a distância for menor que a distância limite, avança para o próximo waypoint
        if (distanceToWaypoint <= waypointReachedDistance)
        {
            GoToNextWaypoint();
        }
    }

    void GoToNextWaypoint()
    {
        currentWaypointIndex++;

        // Lida com o final da lista de waypoints
        if (currentWaypointIndex >= waypoints.Count)
        {
            if (loop)
            {
                currentWaypointIndex = 0; // Volta para o início se o loop estiver ativo
            }
            else
            {
                enabled = false; // Desativa o movimento se não estiver em loop
                rb.linearVelocity = Vector2.zero;
                return;
            }
        }

        // Define o próximo alvo
        SetTargetWaypoint(currentWaypointIndex);
    }

    // --- FUNÇÃO DE SALTO (Recebe a mensagem do EnemyJump) ---

    /// <summary>
    /// Recebe a mensagem 'Jump' (do outro script) para fazer o inimigo saltar.
    /// É chamada via SendMessage("Jump", ...)
    /// </summary>
    public void Jump(float jumpForce)
    {
        if (rb == null) return;
        
        // Define a nova velocidade linear:
        // Mantém a velocidade X atual (movimento lateral)
        // Define a velocidade Y como 'jumpForce', aplicando o salto.
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    // --- Funções de Colisão e Combate ---

    // Chamado no frame em que a colisão com outro Collider2D começa
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            TryAttackPlayer(collision.gameObject);
        }
    }

    // Chamado em cada frame enquanto a colisão com outro Collider2D persiste
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            TryAttackPlayer(collision.gameObject);
        }
    }

    void TryAttackPlayer(GameObject player)
    {
        // Verifica o cooldown de ataque usando Time.time
        if (Time.time > lastAttackTime + attackCooldown)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                // Calcula a direção do knockback (do inimigo para o jogador)
                Vector2 knockbackDirection = (player.transform.position - transform.position).normalized;

                // Chama a função TakeDamage no script do jogador
                playerHealth.TakeDamage(damage, knockbackDirection, knockbackForce);
                
                // Atualiza o tempo do último ataque
                lastAttackTime = Time.time;
            }
        }
    }
}