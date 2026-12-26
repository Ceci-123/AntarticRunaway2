using TMPro;
using UnityEngine;

/// <summary>
/// Muestra en pantalla el nombre del nivel y la oleada actual, con el formato
/// "Nivel 1 - Oleada 2 de 3". Se actualiza solo cada vez que empieza una oleada.
/// Se coloca en el objeto de texto de la UI.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class OleadaUI : MonoBehaviour
{
    /// <summary>
    /// Controlador de oleadas cuyo avance se va a mostrar. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private ControladorOleadas controlador;

    /// <summary>
    /// Componente de texto donde se escribe el avance. Se obtiene del mismo objeto.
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
    /// Se ejecuta antes del primer frame. Muestra el nombre del nivel
    /// y se suscribe al evento que avisa cuando empieza cada oleada.
    /// </summary>
    private void Start()
    {
        if (controlador == null)
        {
            Debug.LogError("OleadaUI: falta asignar el Controlador en el Inspector.");
            return;
        }

        texto.text = controlador.NombreNivel;
        controlador.OleadaIniciada += ActualizarTexto;
    }

    /// <summary>
    /// Se ejecuta al destruirse el objeto. Se desuscribe del evento
    /// para evitar llamadas a un objeto que ya no existe.
    /// </summary>
    private void OnDestroy()
    {
        if (controlador != null)
        {
            controlador.OleadaIniciada -= ActualizarTexto;
        }
    }

    /// <summary>
    /// Escribe en pantalla el nivel y la oleada actual.
    /// </summary>
    /// <param name="oleadaActual">Número de la oleada que empieza (desde 1).</param>
    /// <param name="totalOleadas">Cantidad total de oleadas del nivel.</param>
    private void ActualizarTexto(int oleadaActual, int totalOleadas)
    {
        texto.text = controlador.NombreNivel + " - Oleada " + oleadaActual + " de " + totalOleadas;
    }
}