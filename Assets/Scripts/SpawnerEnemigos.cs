using UnityEngine;

/// <summary>
/// Genera enemigos de forma periódica a partir de un prefab.
/// Se coloca en un objeto vacío ubicado fuera del borde derecho de la pantalla;
/// cada enemigo aparece en la posición del spawner con una altura aleatoria
/// dentro de un rango configurable.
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
    /// Variación máxima en Y respecto a la posición del spawner.
    /// El enemigo aparece entre -rangoY y +rangoY. Con 0 siempre aparece en la misma línea.
    /// </summary>
    [SerializeField] private float rangoY = 1f;

    /// <summary>
    /// Tiempo acumulado desde el último enemigo generado.
    /// </summary>
    private float temporizador;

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
    /// Instancia un enemigo en la posición del spawner, desplazado en Y
    /// por un valor aleatorio dentro de [-rangoY, rangoY].
    /// </summary>
    private void Spawnear()
    {
        float desplazamientoY = Random.Range(-rangoY, rangoY);
        Vector3 posicion = transform.position + new Vector3(0f, desplazamientoY, 0f);

        Instantiate(enemigoPrefab, posicion, Quaternion.identity);
    }
}