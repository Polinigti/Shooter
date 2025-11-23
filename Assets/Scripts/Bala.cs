using UnityEngine;

public class Bala : MonoBehaviour
{
    private Puntos puntosManager;

    void Start()
    {
        puntosManager = FindObjectOfType<Puntos>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            if (puntosManager != null)
                puntosManager.SumaPunto();

            Destroy(collision.gameObject);
        }

        Destroy(gameObject);
    }
}

