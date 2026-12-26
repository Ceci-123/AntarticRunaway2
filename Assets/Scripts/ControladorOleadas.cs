using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Ejecuta un nivel: lanza sus oleadas en orden, espera a que se elimine a todos los enemigos
/// de cada una, respeta las pausas configuradas y avisa cuando el nivel termina.
/// Se coloca en un objeto vacío de la escena.
/// </summary>
public class ControladorOleadas : MonoBehaviour
{
    /// <summary>
    /// Datos del nivel que se va a jugar. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private DatosNivel nivel;

    /// <summary>
    /// Spawner que coloca a los enemigos en el campo. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private SpawnerEnemigos spawner;

    /// <summary>
    /// Evento que se dispara cada vez que empieza una oleada.
    /// Envía el número de la oleada actual (empezando en 1) y la cantidad total de oleadas.
    /// </summary>
    public event Action<int, int> OleadaIniciada;

    /// <summary>
    /// Evento que se dispara cuando se lanzaron todas las oleadas y no queda ningún enemigo.
    /// </summary>
    public event Action NivelCompletado;

    /// <summary>
    /// Nombre del nivel que se está jugando, de solo lectura para otros scripts.
    /// Devuelve un texto vacío si todavía no se asignó un nivel.
    /// </summary>
    public string NombreNivel => nivel != null ? nivel.Nombre : string.Empty;


    /// <summary>
    /// Se ejecuta antes del primer frame. Verifica la configuración e inicia el nivel.
    /// </summary>
    private void Start()
    {
        if (nivel == null || spawner == null)
        {
            Debug.LogError("ControladorOleadas: falta asignar el Nivel o el Spawner en el Inspector.");
            return;
        }

        StartCoroutine(EjecutarNivel());
    }

    /// <summary>
    /// Recorre las oleadas del nivel: lanza cada una, espera a que no quede ningún enemigo
    /// y descansa antes de la siguiente. Al terminar la última, avisa que el nivel se completó.
    /// </summary>
    /// <returns>Corrutina que Unity avanza cuadro a cuadro.</returns>
    private IEnumerator EjecutarNivel()
    {
        yield return new WaitForSeconds(nivel.PausaInicial);

        int total = nivel.Oleadas.Length;

        for (int i = 0; i < total; i++)
        {
            OleadaIniciada?.Invoke(i + 1, total);
            Debug.Log("Oleada " + (i + 1) + " de " + total);

            yield return LanzarOleada(nivel.Oleadas[i]);
            yield return new WaitUntil(NoHayEnemigos);

            if (i < total - 1)
            {
                yield return new WaitForSeconds(nivel.PausaEntreOleadas);
            }
        }

        Debug.Log("Nivel completado");
        NivelCompletado?.Invoke();
    }

    /// <summary>
    /// Lanza todos los enemigos de una oleada: grupo por grupo, uno cada cierto intervalo.
    /// </summary>
    /// <param name="oleada">Oleada que se va a lanzar.</param>
    /// <returns>Corrutina que Unity avanza cuadro a cuadro.</returns>
    private IEnumerator LanzarOleada(Oleada oleada)
    {
        foreach (GrupoEnemigos grupo in oleada.Grupos)
        {
            for (int i = 0; i < grupo.Cantidad; i++)
            {
                spawner.Spawnear(grupo.EnemigoPrefab);
                yield return new WaitForSeconds(grupo.Intervalo);
            }
        }
    }

    /// <summary>
    /// Revisa si ya no queda ningún enemigo vivo en la escena.
    /// </summary>
    /// <returns>True si no hay enemigos; false si queda al menos uno.</returns>
    private bool NoHayEnemigos()
    {
        return FindObjectsByType<Enemigo>(FindObjectsSortMode.None).Length == 0;
    }
}