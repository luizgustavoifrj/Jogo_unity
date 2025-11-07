using UnityEngine;

public class ColetarMoeda2D : MonoBehaviour
{
    // Esta função é chamada pela Unity sempre que
    // outro objeto com um Collider 2D entra neste trigger.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verificamos se o objeto que entrou tem a tag "Player"
        if (other.CompareTag("Player"))
        {
            // Se for o jogador, faça alguma coisa!
            // (Mais tarde, você pode adicionar +1 na pontuação aqui)
            Debug.Log("Moeda 2D coletada!");

            // Destrói o objeto da moeda
            Destroy(gameObject);
        }
    }
}