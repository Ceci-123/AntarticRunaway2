using UnityEngine;

/// <summary>
/// Controla el panel de "Nivel completado". Se suscribe al evento de fin de nivel
/// del ControladorOleadas, muestra el panel y pausa el juego, salvo que el iglú
/// ya haya sido destruido (en ese caso solo debe verse el panel de Game Over).
/// Debe estar en un objeto siempre activo (el Canvas), nunca dentro del panel.
/// </summary>
public class NivelCompletadoUI : MonoBehaviour
{
    [SerializeField] private ControladorOleadas controlador;
    [SerializeField] private GameObject panel;
    [SerializeField] private Iglu iglu;

    /// <summary>
    /// Oculta el panel al comenzar la partida y se suscribe al evento NivelCompletado.
    /// </summary>
    private void Start()
    {
        panel.SetActive(false);
        controlador.NivelCompletado += MostrarPanel;
    }

    /// <summary>
    /// Se desuscribe del evento para evitar llamadas a un objeto destruido
    /// (por ejemplo, al reiniciar la escena).
    /// </summary>
    private void OnDestroy()
    {
        if (controlador != null)
        {
            controlador.NivelCompletado -= MostrarPanel;
        }
    }

    /// <summary>
    /// Muestra el panel de nivel completado y pausa el juego.
    /// No hace nada si el iglú ya fue destruido, para no superponerse con el Game Over.
    /// </summary>
    private void MostrarPanel()
    {
        if (iglu.VidaActual <= 0)
        {
            return;
        }

        panel.SetActive(true);
        Time.timeScale = 0f;
    }
}