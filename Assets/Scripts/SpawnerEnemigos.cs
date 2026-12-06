using UnityEngine;

/// <summary>
/// Genera enemigos de forma periódica. En cada aparición elige al azar un tipo de enemigo
/// entre los prefabs configurados y un carril entre todos los carriles de la escena.
/// El enemigo aparece en la posición X del spawner (fuera del borde derecho de la pantalla)
/// y a la altura del carril elegido.
/// </summary>
public class SpawnerEnemigos : MonoBehaviour
{
    /// <summary>
    /// Prefabs de enemigo entre los que se elige al azar. Se asignan desde el Inspector.
    /// </summary>
    [SerializeField] private GameObject[] enemigosPrefabs;

    /// <summary>
    /// Segundos que pasan entre la aparición de un enemigo y el siguiente.
    /// </summary>
    [SerializeField] private float intervalo = 2f;

    /// <summary>
    /// Carriles disponibles en la escena. Se buscan automáticamente al iniciar,
    /// así que un carril nuevo se usa sin configurar nada.
    /// </summary>
    private Carril[] carriles;

    /// <summary>
    /// Tiempo acumulado desde el último enemigo generado.
    /// </summary>
    private float temporizador;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Busca todos los carriles de la escena
    /// y desactiva el spawner si no hay carriles o si no hay prefabs de enemigo asignados.
    /// </summary>
    private void Awake()
    {
        carriles = FindObjectsByType<Carril>(FindObjectsSortMode.None);

        if (carriles.Length == 0)
        {
            Debug.LogWarning("SpawnerEnemigos: no hay carriles en la escena, no se generarán enemigos.");
            enabled = false;
        }
        else if (enemigosPrefabs == null || enemigosPrefabs.Length == 0)
        {
            Debug.LogWarning("SpawnerEnemigos: no hay prefabs de enemigo asignados, no se generarán enemigos.");
            enabled = false;
        }
    }

    /// <summary>
    /// Se ejecuta una vez por frame. Acumula el tiempo transcurrido y,
    /// cuando alcanza el intervalo, genera un enemigo y reinicia el contador.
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
    /// Elige un enemigo y un carril al azar, e instancia el enemigo en la posición X del spawner,
    /// a la altura (Y) de ese carril.
    /// </summary>
    private void Spawnear()
    {
        GameObject prefab = enemigosPrefabs[Random.Range(0, enemigosPrefabs.Length)];
        Carril carril = carriles[Random.Range(0, carriles.Length)];
        Vector3 posicion = new Vector3(transform.position.x, carril.transform.position.y, 0f);

        Instantiate(prefab, posicion, Quaternion.identity);
    }
}