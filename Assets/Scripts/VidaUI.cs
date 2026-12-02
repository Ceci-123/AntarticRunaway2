using TMPro;
using UnityEngine;

/// <summary>
/// Muestra en pantalla la vida del iglú. Se coloca en el objeto de texto de la UI
/// y se actualiza automáticamente cada vez que el iglú cambia su vida.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class VidaUI : MonoBehaviour
{
    /// <summary>
    /// Iglú cuya vida se va a mostrar. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private Iglu iglu;

    /// <summary>
    /// Componente de texto donde se escribe la vida. Se obtiene del mismo objeto.
    /// </summary>
    private TMP_Text texto;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Guarda la referencia al componente de texto.
    /// </summary>
    private void Awake()
    {
        texto = GetComponent<TMP_Text>();
    }

    /// <summary>
    /// Se ejecuta antes del primer frame. Muestra la vida inicial
    /// y se suscribe al evento que avisa cuando la vida cambia.
    /// </summary>
    private void Start()
    {
        ActualizarTexto(iglu.VidaActual, iglu.VidaMaxima);
        iglu.VidaCambiada += ActualizarTexto;
    }

    /// <summary>
    /// Se ejecuta al destruirse el objeto. Se desuscribe del evento
    /// para evitar llamadas a un objeto que ya no existe.
    /// </summary>
    private void OnDestroy()
    {
        if (iglu != null)
        {
            iglu.VidaCambiada -= ActualizarTexto;
        }
    }

    /// <summary>
    /// Escribe en pantalla la vida con el formato "Vida: actual / máxima".
    /// </summary>
    /// <param name="vidaActual">Vida que tiene el iglú en este momento.</param>
    /// <param name="vidaMaxima">Vida máxima del iglú.</param>
    private void ActualizarTexto(int vidaActual, int vidaMaxima)
    {
        texto.text = "Vida: " + vidaActual + " / " + vidaMaxima;
    }
}