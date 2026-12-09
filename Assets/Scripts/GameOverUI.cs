using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla la pantalla de game over. Mantiene el panel oculto durante la partida,
/// lo muestra cuando el iglú es destruido y permite reiniciar la escena.
/// Se coloca en un objeto que esté siempre activo (por ejemplo, el Canvas),
/// nunca en el propio panel, porque el panel arranca desactivado.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    /// <summary>
    /// Iglú cuya destrucción termina la partida. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private Iglu iglu;

    /// <summary>
    /// Panel de game over que se muestra al perder. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private GameObject panel;

    /// <summary>
    /// Se ejecuta antes del primer frame. Oculta el panel y se suscribe
    /// al evento que avisa cuando el iglú es destruido.
    /// </summary>
    private void Start()
    {
        if (iglu == null || panel == null)
        {
            Debug.LogError("GameOverUI: falta asignar el Iglu o el Panel en el Inspector.");
            return;
        }

        panel.SetActive(false);
        iglu.IgluDestruido += MostrarPanel;
    }

    /// <summary>
    /// Se ejecuta al destruirse el objeto. Se desuscribe del evento
    /// para evitar llamadas a un objeto que ya no existe.
    /// </summary>
    private void OnDestroy()
    {
        if (iglu != null)
        {
            iglu.IgluDestruido -= MostrarPanel;
        }
    }

    /// <summary>
    /// Muestra el panel de game over.
    /// </summary>
    private void MostrarPanel()
    {
        panel.SetActive(true);
    }

    /// <summary>
    /// Reinicia la partida: restablece el tiempo del juego y vuelve a cargar la escena actual.
    /// Se conecta al evento OnClick del botón de reinicio.
    /// </summary>
    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}