// 31/08/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.AI;
using System.Collections; // Necessário para coroutines
using System.Collections.Generic; // Necessário para listas

public class ClickToMove : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    [SerializeField] private GameObject markerPrefab; // Prefab do marcador
    [SerializeField] private int maxMarkers = 3; // Número máximo de marcadores permitidos

    private List<GameObject> activeMarkers = new List<GameObject>(); // Lista para armazenar os marcadores ativos

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        agent.updateRotation = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Botão esquerdo do mouse
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                agent.SetDestination(hit.point);

                if (markerPrefab != null)
                {
                    CreateMarker(hit.point);
                }
            }
        }

        if (animator != null)
        {
            float speed = agent.velocity.magnitude;
            animator.SetFloat("Speed", speed);
        }

        RotateTowardsMovementDirection();
    }

    private void CreateMarker(Vector3 position)
    {
        GameObject marker = Instantiate(markerPrefab, position + Vector3.up * 0.01f, Quaternion.Euler(90, 0, 0));
        activeMarkers.Add(marker);

        if (activeMarkers.Count > maxMarkers)
        {
            GameObject oldestMarker = activeMarkers[0];
            activeMarkers.RemoveAt(0);
            Destroy(oldestMarker);
        }

        // Inicia o desvanecimento do marcador
        StartCoroutine(FadeAndDestroy(marker, 1f)); // 1 segundo para desaparecer
    }

    private IEnumerator FadeAndDestroy(GameObject marker, float fadeDuration)
    {
        // Obtém o material do marcador
        Renderer renderer = marker.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogWarning("O marcador não possui um Renderer!");
            Destroy(marker);
            yield break;
        }

        Material material = renderer.material;
        Color originalColor = material.color;

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            // Calcula o novo valor de opacidade
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            material.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null; // Espera até o próximo frame
        }

        // Garante que o marcador seja completamente invisível
        material.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);

        // Destroi o marcador
        Destroy(marker);
    }

    private void RotateTowardsMovementDirection()
    {
        if (agent.velocity.sqrMagnitude > 0.01f)
        {
            Vector3 direction = agent.velocity.normalized;
            direction.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }
}