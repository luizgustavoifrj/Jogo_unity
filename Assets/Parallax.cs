using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Header("Parallax Settings")]
    public float parallaxEffect = 0.5f;
    public bool infiniteScrolling = true;

    private Transform cameraTransform;
    private Vector3 lastCameraPosition;
    private float textureUnitSize;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;

        // Obtém o tamanho do sprite
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            textureUnitSize = sr.bounds.size.x;
        }
    }

    void LateUpdate()
    {
        // Movimento parallax real
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxEffect, 0f, 0f);
        lastCameraPosition = cameraTransform.position;

        // Evita empilhamento: só move se passar um passo inteiro do tamanho do sprite
        if (infiniteScrolling)
        {
            float distanceFromCamera = cameraTransform.position.x - transform.position.x;

            if (Mathf.Abs(distanceFromCamera) >= textureUnitSize)
            {
                float direction = distanceFromCamera > 0 ? 1 : -1;
                transform.position += new Vector3(textureUnitSize * 2f * direction, 0f, 0f);
            }
        }
    }
}
