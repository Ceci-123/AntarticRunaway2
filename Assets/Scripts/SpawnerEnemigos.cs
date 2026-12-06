using UnityEngine;

/// <summary>
/// Genera enemigos de forma periódica a partir de un prefab.
/// Cada enemigo aparece en la posición X del spawner (fuera del borde derecho de la pantalla)
/// y a la altura de un carril elegido al azar entre todos los carriles de la escena.
/// </summary>
public class SpawnerEnemigos : MonoBehaviour
{
    /// <summary>
    /// Prefab del enemigo que se va a instanciar. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private GameObject enemigoPrefab;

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
    /// y desactiva el spawner si no encuentra ninguno.
    /// </summary>
    private void Awake()
    {
        carriles = FindObjectsByType<Carril>(FindObjectsSortMode.None);

        if (carriles.Length == 0)
        {
            Debug.LogWarning("SpawnerEnemigos: no hay carriles en la escena, no se generarán enemigos.");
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
    /// Elige un carril al azar e instancia un enemigo en la posición X del spawner,
    /// a la altura (Y) de ese carril.
    /// </summary>
    private void Spawnear()
    {
        Carril carril = carriles[Random.Range(0, carriles.Length)];
        Vector3 posicion = new Vector3(transform.position.x, carril.transform.position.y, 0f);

        Instantiate(enemigoPrefab, posicion, Quaternion.identity);
    }
}