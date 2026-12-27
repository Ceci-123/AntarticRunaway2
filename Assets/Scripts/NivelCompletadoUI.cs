using UnityEngine;

/// <summary>
/// Controla la pantalla de nivel completado. Mantiene el panel oculto durante la partida
/// y lo muestra, frenando el juego, cuando el controlador de oleadas avisa que el nivel terminó.
/// Se coloca en un objeto que esté siempre activo (por ejemplo, el Canvas),
/// nunca en el propio panel, porque el panel arranca desactivado.
/// </summary>
public class NivelCompletadoUI : MonoBehaviour
{
    /// <summary>
    /// Controlador de oleadas que avisa cuando el nivel termina. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private ControladorOleadas controlador;

    /// <summary>
    /// Panel que se muestra al completar el nivel. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private GameObject panel;

    /// <summary>
    /// Se ejecuta antes del primer frame. Oculta el panel y se suscribe
    /// al evento que avisa cuando el nivel se completa.
    /// </summary>
    private void Start()
    {
        if (controlador == null || panel == null)
        {
            Debug.LogError("NivelCompletadoUI: falta asignar el Controlador o el Panel en el Inspector.");
            return;
        }

        panel.SetActive(false);
        controlador.NivelCompletado += MostrarPanel;
        Debug.Log("NivelCompletadoUI: listo y escuchando.");
    }

    /// <summary>
    /// Se ejecuta al destruirse el objeto. Se desuscribe del evento
    /// para evitar llamadas a un objeto que ya no existe.
    /// </summary>
    private void OnDestroy()
    {
        if (controlador != null)
        {
            controlador.NivelCompletado -= MostrarPanel;
        }
    }

    /// <summary>
    /// Muestra el panel de nivel completado y frena el tiempo del juego.
    /// Deja en la Console su estado de activación y el de cada objeto padre,
    /// para diagnosticar por qué no se ve.
    /// </summary>
    private void MostrarPanel()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;

        Debug.Log("NivelCompletadoUI: activeSelf = " + panel.activeSelf + ", activeInHierarchy = " + panel.activeInHierarchy, panel);

        Transform padre = panel.transform.parent;

        while (padre != null)
        {
            Debug.Log("   padre: " + padre.name + ", activo = " + padre.gameObject.activeSelf);
            padre = padre.parent;
        }
    }
}