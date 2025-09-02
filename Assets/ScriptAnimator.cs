// 31/08/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.AI;

public class CharacterMovementWithAnimator : MonoBehaviour
{
    private Animator animator; // Referência ao Animator
    private NavMeshAgent agent; // Referência ao NavMeshAgent
    private Vector3 lastPosition; // Para calcular a velocidade manualmente

    void Start()
    {
        // Obtém os componentes necessários
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        // Inicializa a posição anterior
        lastPosition = transform.position;
    }

    void Update()
    {
        // Calcula a velocidade do personagem com base no movimento real
        float speed = (transform.position - lastPosition).magnitude / Time.deltaTime;

        // Atualiza o parâmetro "Speed" no Animator
        if (animator != null)
        {
            animator.SetFloat("Speed", speed);
        }

        // Atualiza a posição anterior
        lastPosition = transform.position;
    }
}