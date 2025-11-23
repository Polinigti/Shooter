using System.Collections.Generic;
using UnityEngine;

public class GeneracionCajaVida : MonoBehaviour
{
    public Transform parentObjectCajaVida;

    public Transform[] puntosCajaVida;
    public GameObject cajaVidaPrefab;

    public List<int> puntosDisponibles = new List<int>();
    private int ultPunto = -1;
    private GameObject cajaActual;
    public int maxCajas = 1;
    public int cajasActuales = 0;

    void Start()
    {
        puntosDisponibles.Clear();
        if (puntosCajaVida != null)
        {
            for (int i = 0; i < puntosCajaVida.Length; i++)
            {
                puntosDisponibles.Add(i);
            }
        }
        SpawnCaja();
    }

    public void CajaRecogida()
    {
        if (ultPunto != -1)
            puntosDisponibles.Add(ultPunto);

        ultPunto = -1;

        if (cajaActual != null)
            Destroy(cajaActual);

        cajasActuales = Mathf.Max(0, cajasActuales - 1);

        SpawnCaja();
    }

    public void SpawnCaja()
    {
        if (cajasActuales >= maxCajas) return;
        if (puntosDisponibles == null || puntosDisponibles.Count == 0) return;
        if (puntosCajaVida == null || puntosCajaVida.Length == 0) return;
        if (cajaVidaPrefab == null) return;

        List<int> puntosValidos = new List<int>(puntosDisponibles);

        if (ultPunto != -1)
        {
            puntosValidos.Remove(ultPunto);
            if (puntosValidos.Count == 0)
                puntosValidos = new List<int>(puntosDisponibles); // fallback
        }

        int puntoRandom = puntosValidos[Random.Range(0, puntosValidos.Count)];
        ultPunto = puntoRandom;

        cajaActual = Instantiate(
            cajaVidaPrefab,
            puntosCajaVida[puntoRandom].position,
            puntosCajaVida[puntoRandom].rotation,
            parentObjectCajaVida
        );

        puntosDisponibles.Remove(puntoRandom);
        cajasActuales++;
    }
}

