using UnityEngine;

public class CajaVida : MonoBehaviour
{
    private GeneracionCajaVida spawn;
    private Vida vidaManager;

    void Start()
    {
        spawn = FindObjectOfType<GeneracionCajaVida>();
        vidaManager = FindObjectOfType<Vida>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Jugador"))
        {
            if (vidaManager != null)
                vidaManager.AñadirVida();

            if (spawn != null)
                spawn.CajaRecogida();

            Destroy(gameObject);
        }
    }
}

