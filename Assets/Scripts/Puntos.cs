using UnityEngine;
using TMPro;

public class Puntos : MonoBehaviour
{
    private int puntos;
    public TMP_Text textoPuntosValor;

    void Start()
    {
        puntos = 0;
        if (textoPuntosValor != null)
            textoPuntosValor.text = puntos.ToString();
    }

    public void SumaPunto()
    {
        puntos++;
        if (textoPuntosValor != null)
            textoPuntosValor.text = puntos.ToString();
    }
}

