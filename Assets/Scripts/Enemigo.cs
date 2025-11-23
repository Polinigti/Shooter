using UnityEngine;

public class Enemigo : MonoBehaviour
{
    private UnityEngine.AI.NavMeshAgent navMeshAgent;
    public Transform playerTransform;

    void Start()
    {
        navMeshAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();

        if (playerTransform == null)
        {
            Jugador jugador = FindObjectOfType<Jugador>();
            if (jugador != null)
                playerTransform = jugador.transform;
        }
    }

    void Update()
    {
        if (navMeshAgent != null && playerTransform != null)
            navMeshAgent.destination = playerTransform.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Jugador"))
        {
            Vida vidaManager = FindObjectOfType<Vida>();
            if (vidaManager != null)
            {
                vidaManager.QuitarVida();
            }
        }
    }
}

