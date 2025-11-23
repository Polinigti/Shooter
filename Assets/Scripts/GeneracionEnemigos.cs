using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GeneracionEnemigos : MonoBehaviour
{
    [Header("Puntos inicio enemigos")]
    public Transform parentObjectEnemigos;
    public Transform[] puntosInicio;
    public GameObject enemigo1;
    public GameObject enemigo2;

    [Header("Ajustes (dificultad fija - menor)")]
    public float refrescoEnemigos = 3.0f;
    public float velocidadEnemigo = 2.5f;

    void Start()
    {
        refrescoEnemigos = 3.0f;
        velocidadEnemigo = 2.5f;

        StartCoroutine(DificultadCreacionEnemigo());
    }

    IEnumerator DificultadCreacionEnemigo()
    {
        while (true)
        {
            yield return new WaitForSeconds(refrescoEnemigos);
            CreaEnemigo();
        }
    }

    void CreaEnemigo()
    {
        if (puntosInicio == null || puntosInicio.Length == 0)
        {
            Debug.LogWarning("No hay puntos de inicio asignados.");
            return;
        }

        int aleatorioPuntosInicio = Random.Range(0, puntosInicio.Length);

        GameObject enemigoSeleccionado = Random.Range(0, 2) == 0 ? enemigo1 : enemigo2;
        if (enemigoSeleccionado == null)
        {
            Debug.LogWarning("Prefab de enemigo no asignado.");
            return;
        }

        GameObject nuevoEnemigo = Instantiate(
            enemigoSeleccionado,
            puntosInicio[aleatorioPuntosInicio].position,
            puntosInicio[aleatorioPuntosInicio].rotation,
            parentObjectEnemigos
        );

        NavMeshAgent agent = nuevoEnemigo.GetComponent<NavMeshAgent>();
        if (agent != null)
            agent.speed = velocidadEnemigo;
    }

    public void DestruirTodosLosEnemigos()
    {
        if (parentObjectEnemigos != null)
        {
            Transform[] children = new Transform[parentObjectEnemigos.childCount];
            for (int i = 0; i < children.Length; i++)
                children[i] = parentObjectEnemigos.GetChild(i);

            for (int i = 0; i < children.Length; i++)
                Destroy(children[i].gameObject);
        }
    }
}


