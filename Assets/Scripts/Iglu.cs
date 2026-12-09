using System;
using UnityEngine;

/// <summary>
/// Gestiona la vida del iglú. Recibe daño de los enemigos que lo alcanzan,
/// avisa a quien esté escuchando cada vez que su vida cambia (por ejemplo, la interfaz)
/// y dispara el fin de la partida cuando la vida llega a cero.
/// Se coloca en el objeto que tiene el tag "Iglu".
/// </summary>
public class Iglu : MonoBehaviour
{
    /// <summary>
    /// Vida con la que arranca el iglú. Editable desde el Inspector.
    /// </summary>
    [SerializeField] private int vidaMaxima = 10;

    /// <summary>
    /// Vida actual del iglú. Se inicializa con el valor de <see cref="vidaMaxima"/>.
    /// </summary>
    private int vidaActual;

    /// <summary>
    /// Vida actual del iglú, de solo lectura para otros scripts.
    /// </summary>
    public int VidaActual => vidaActual;

    /// <summary>
    /// Vida máxima del iglú, de solo lectura para otros scripts.
    /// </summary>
    public int VidaMaxima => vidaMaxima;

    /// <summary>
    /// Evento que se dispara cada vez que cambia la vida del iglú.
    /// Envía la vida actual y la vida máxima, en ese orden.
    /// </summary>
    public event Action<int, int> VidaCambiada;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Deja la vida actual en su valor máximo
    /// y se asegura de que el tiempo del juego corra con normalidad.
    /// </summary>

    /// <summary>
    /// Evento que se dispara cuando la vida del iglú llega a cero y termina la partida.
    /// </summary>
    public event Action IgluDestruido;
    private void Awake()
    {
        Time.timeScale = 1f;
        vidaActual = vidaMaxima;
    }

    /// <summary>
    /// Resta vida al iglú, avisa del cambio a través de <see cref="VidaCambiada"/>
    /// y, si la vida llega a cero, llama a <see cref="GameOver"/>.
    /// </summary>
    /// <param name="cantidad">Puntos de vida que se descuentan.</param>
    public void RecibirDano(int cantidad)
    {
        vidaActual = Mathf.Max(0, vidaActual - cantidad);
        VidaCambiada?.Invoke(vidaActual, vidaMaxima);

        if (vidaActual <= 0)
        {
            GameOver();
        }
    }

    /// <summary>
    /// Termina la partida: frena el tiempo del juego y avisa a través de
    /// <see cref="IgluDestruido"/> para que la interfaz muestre la pantalla de derrota.
    /// </summary>
    private void GameOver()
    {
        Time.timeScale = 0f;
        IgluDestruido?.Invoke();
    }
}