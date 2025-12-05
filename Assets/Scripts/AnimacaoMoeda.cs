using UnityEngine;

public class AnimacaoMoeda : MonoBehaviour
{
    // Você pode ajustar esses valores no Inspector da Unity
    public float velocidade = 1f;   // Velocidade da flutuação
    public float altura = 0.25f;    // Altura que a moeda vai subir e descer

    private Vector2 posInicial;

    void Start()
    {
        // Guarda a posição inicial da moeda
        posInicial = transform.position;
    }

    void Update()
    {
        // Calcula a nova posição Y usando uma onda de Seno (Mathf.Sin)
        // Isso cria um movimento suave de "sobe e desce"
        // Time.time faz o movimento ser contínuo e baseado no tempo
        float novoY = posInicial.y + (Mathf.Sin(Time.time * velocidade) * altura);

        // Aplica a nova posição, mantendo o X e Z originais
        transform.position = new Vector2(posInicial.x, novoY);
    }
}