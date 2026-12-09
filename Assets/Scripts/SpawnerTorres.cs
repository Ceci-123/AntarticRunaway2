using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Genera torres de forma periódica en un área ubicada arriba de la pantalla.
/// Mantiene una queue con las próximas torres a aparecer: cada vez que se genera una,
/// se toma la primera de la queue y se agrega una nueva elegida al azar al final.
/// Avisa mediante un evento cada vez que la queue cambia, para que la UI la dibuje.
/// </summary>
public class SpawnerTorres : MonoBehaviour
{
    /// <summary>
    /// Prefabs de torre entre los que se elige al azar. Se asignan desde el Inspector.
    /// </summary>
    [SerializeField] private GameObject[] torresPrefabs;

    /// <summary>
    /// Segundos que pasan entre la aparición de una torre y la siguiente.
    /// </summary>
    [SerializeField] private float intervalo = 5f;

    /// <summary>
    /// Ancho del área de aparición, centrada en la posición del spawner.
    /// La torre aparece en una posición X aleatoria dentro de ese ancho.
    /// </summary>
    [SerializeField] private float anchoArea = 2f;

    /// <summary>
    /// Cantidad de torres que se ven en la queue de próximas apariciones.
    /// </summary>
    [SerializeField] private int tamanoQueue = 3;

    /// <summary>
    /// Queue con los prefabs de las próximas torres a generar. El primero es el siguiente en aparecer.
    /// </summary>
    private readonly Queue<GameObject> queue = new Queue<GameObject>();

    /// <summary>
    /// Tiempo acumulado desde la última torre generada.
    /// </summary>
    private float temporizador;

    /// <summary>
    /// Evento que se dispara cada vez que cambia la queue.
    /// Envía el contenido actual de la queue, de la próxima torre a la más lejana.
    /// </summary>
    public event Action<GameObject[]> QueueCambiada;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Llena la queue inicial con torres aleatorias.
    /// </summary>
    private void Awake()
    {
        for (int i = 0; i < tamanoQueue; i++)
        {
            queue.Enqueue(ElegirTorreAleatoria());
        }
    }

    /// <summary>
    /// Se ejecuta una vez por frame. Acumula el tiempo transcurrido y,
    /// cuando alcanza el intervalo, genera una torre y reinicia el contador.
    /// </summary>
    private void Update()
    {
        temporizador += Time.deltaTime;

        if (temporizador >= intervalo)
        {
            Spawnear();
            temporizador = 0f;
        }
    }

    /// <summary>
    /// Devuelve una copia del contenido actual de la queue.
    /// </summary>
    /// <returns>Arreglo con los prefabs de las próximas torres, empezando por la siguiente.</returns>
    public GameObject[] ObtenerQueue()
    {
        return queue.ToArray();
    }

    /// <summary>
    /// Saca la primera torre de la queue y la instancia dentro del área.
    /// Después agrega una nueva torre aleatoria al final y avisa del cambio.
    /// </summary>
    private void Spawnear()
    {
        GameObject prefab = queue.Dequeue();

        float desplazamientoX = UnityEngine.Random.Range(-anchoArea / 2f, anchoArea / 2f);
        Vector3 posicion = transform.position + new Vector3(desplazamientoX, 0f, 0f);
        Instantiate(prefab, posicion, Quaternion.identity);

        queue.Enqueue(ElegirTorreAleatoria());
        QueueCambiada?.Invoke(ObtenerQueue());
    }

    /// <summary>
    /// Elige al azar uno de los prefabs de torre configurados.
    /// </summary>
    /// <returns>Prefab de la torre elegida.</returns>
    private GameObject ElegirTorreAleatoria()
    {
        return torresPrefabs[UnityEngine.Random.Range(0, torresPrefabs.Length)];
    }

    /// <summary>
    /// Dibuja el área de aparición en la Scene view para poder ubicarla visualmente.
    /// No tiene efecto en el juego.
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(anchoArea, 1f, 0f));
    }
}