using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Vida : MonoBehaviour
{
    private int vida;
    public TMP_Text textoVidaValor;
    public TimerEnemigo timerEnemigo;
    public Jugador jugador;
    public GameObject puntoInicial;
    public GeneracionEnemigos generadorEnemigos;

    void Start()
    {
        vida = 2;
        if (textoVidaValor != null)
            textoVidaValor.text = vida.ToString();
    }

    public void QuitarVida()
    {
        vida--;
        if (textoVidaValor != null)
            textoVidaValor.text = vida.ToString();

        if (vida <= 0)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None; 
            SceneManager.LoadScene(4);
            return;
        }

        if (jugador != null && jugador.characterController != null && puntoInicial != null)
        {
            jugador.characterController.enabled = false;
            jugador.transform.position = puntoInicial.transform.position;
            jugador.characterController.enabled = true;
        }

        DestruirTodosLosEnemigos();

        if (timerEnemigo != null)
            timerEnemigo.ReiniciarTimer();
    }

    void DestruirTodosLosEnemigos()
    {
        if (generadorEnemigos != null)
        {
            generadorEnemigos.DestruirTodosLosEnemigos();
        }
    }

    public void AñadirVida()
    {
        vida++;
        if (textoVidaValor != null)
            textoVidaValor.text = vida.ToString();
    }
}

