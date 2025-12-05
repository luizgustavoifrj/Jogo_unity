using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // Variáveis de Vida
    public float maxHealth = 100f;
    public float currentHealth;

    // Componente de Física (necessário para knockback)
    private Rigidbody2D rb;

    void Start()
    {
        // Inicializa a vida do jogador no máximo
        currentHealth = maxHealth;
        // Obtém o componente Rigidbody2D
        rb = GetComponent<Rigidbody2D>();
    }

    // Método principal para receber dano e aplicar repulsão (knockback)
    public void TakeDamage(float damage, Vector2 knockbackDirection, float knockbackForce = 10f)
    {
        currentHealth -= damage;
        Debug.Log("Player levou dano! Vida atual: " + currentHealth);

        // Aplica knockback usando Força de Impulso
        rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Método chamado quando o jogador morre
    void Die()
    {
        Debug.Log("Player morreu!");
        // Desativa o objeto de jogo do jogador
        gameObject.SetActive(false);
    }
}