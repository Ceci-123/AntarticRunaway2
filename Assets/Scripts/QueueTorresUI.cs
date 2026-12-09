using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Muestra en pantalla la queue de próximas torres. Cada espacio de la interfaz
/// dibuja el sprite de la torre correspondiente y se actualiza solo
/// cada vez que el spawner de torres cambia su queue.
/// Se coloca en el objeto contenedor de los espacios de la UI.
/// </summary>
public class QueueTorresUI : MonoBehaviour
{
    /// <summary>
    /// Spawner de torres cuya queue se va a mostrar. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private SpawnerTorres spawner;

    /// <summary>
    /// Imágenes de la UI donde se dibuja cada torre de la queue,
    /// ordenadas de la próxima a la más lejana. Se asignan desde el Inspector.
    /// </summary>
    [SerializeField] private Image[] espacios;

    /// <summary>
    /// Se ejecuta antes del primer frame. Muestra la queue inicial
    /// y se suscribe al evento que avisa cuando la queue cambia.
    /// </summary>
    private void Start()
    {
        ActualizarQueue(spawner.ObtenerQueue());
        spawner.QueueCambiada += ActualizarQueue;
    }

    /// <summary>
    /// Se ejecuta al destruirse el objeto. Se desuscribe del evento
    /// para evitar llamadas a un objeto que ya no existe.
    /// </summary>
    private void OnDestroy()
    {
        if (spawner != null)
        {
            spawner.QueueCambiada -= ActualizarQueue;
        }
    }

    /// <summary>
    /// Dibuja en cada espacio el sprite de la torre que le corresponde.
    /// Si hay más espacios que torres en la queue, los sobrantes se ocultan.
    /// </summary>
    /// <param name="queue">Prefabs de las próximas torres, empezando por la siguiente.</param>
    private void ActualizarQueue(GameObject[] queue)
    {
        for (int i = 0; i < espacios.Length; i++)
        {
            Torre torre = null;
            bool hayTorre = i < queue.Length && queue[i].TryGetComponent(out torre);

            espacios[i].enabled = hayTorre;

            if (hayTorre)
            {
                espacios[i].sprite = torre.Icono;
                espacios[i].color = Color.white;
                espacios[i].preserveAspect = true;
            }
        }
    }
}