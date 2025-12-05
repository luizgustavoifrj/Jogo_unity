using UnityEngine;

public class EnemyJump : MonoBehaviour
{
    // [Unity Serialized Field]
    public float jumpForce;

    // [Unity Message]
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se o objeto que entrou no gatilho tem a tag "Enemy"
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Envia uma mensagem chamada "Jump" para o objeto "Enemy",
            // passando o valor de 'jumpForce' como parâmetro.
            // O objeto "Enemy" deve ter um método público chamado 'Jump' para receber isso.
            collision.gameObject.SendMessage("Jump", jumpForce);
        }
    }
}
