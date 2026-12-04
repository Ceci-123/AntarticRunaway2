using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Muestra en pantalla la cola de próximas torres. Cada espacio de la interfaz
/// se pinta con el color de la torre correspondiente y se actualiza solo
/// cada vez que el spawner de torres cambia su cola.
/// Se coloca en el objeto contenedor de los espacios de la UI.
/// </summary>
public class QueueTorresUI : MonoBehaviour
{
    /// <summary>
    /// Spawner de torres cuya cola se va a mostrar. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private SpawnerTorres spawner;

    /// <summary>
    /// Imágenes de la UI donde se dibuja cada torre de la cola,
    /// ordenadas de la próxima a la más lejana. Se asignan desde el Inspector.
    /// </summary>
    [SerializeField] private Image[] espacios;

    /// <summary>
    /// Se ejecuta antes del primer frame. Muestra la cola inicial
    /// y se suscribe al evento que avisa cuando la cola cambia.
    /// </summary>
    private void Start()
    {
        ActualizarQueue(spawner.ObtenerQueue());
        spawner.ColaCambiada += ActualizarQueue;
    }

    /// <summary>
    /// Se ejecuta al destruirse el objeto. Se desuscribe del evento
    /// para evitar llamadas a un objeto que ya no existe.
    /// </summary>
    private void OnDestroy()
    {
        if (spawner != null)
        {
            spawner.ColaCambiada -= ActualizarQueue;
        }
    }

    /// <summary>
    /// Pinta cada espacio con el color de la torre que le corresponde.
    /// Si hay más espacios que torres en la cola, los sobrantes se ocultan.
    /// </summary>
    /// <param name="cola">Prefabs de las próximas torres, empezando por la siguiente.</param>
    private void ActualizarQueue(GameObject[] cola)
    {
        for (int i = 0; i < espacios.Length; i++)
        {
            bool hayTorre = i < cola.Length && cola[i].TryGetComponent(out Torre torre);

            espacios[i].enabled = hayTorre;

            if (hayTorre)
            {
                espacios[i].color = cola[i].GetComponent<Torre>().ColorTorre;
            }
        }
    }
}