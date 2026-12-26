using UnityEngine;

/// <summary>
/// Coloca enemigos en el campo cuando se lo piden. Cada enemigo aparece en la posición X
/// del spawner (fuera del borde derecho de la pantalla) y a la altura de un carril
/// elegido al azar entre todos los carriles de la escena.
/// El momento y el tipo de enemigo los decide el <see cref="ControladorOleadas"/>.
/// </summary>
public class SpawnerEnemigos : MonoBehaviour
{
    /// <summary>
    /// Carriles disponibles en la escena. Se buscan automáticamente al iniciar,
    /// así que un carril nuevo se usa sin configurar nada.
    /// </summary>
    private Carril[] carriles;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Busca todos los carriles de la escena
    /// y avisa si no encuentra ninguno.
    /// </summary>
    private void Awake()
    {
        carriles = FindObjectsByType<Carril>(FindObjectsSortMode.None);

        if (carriles.Length == 0)
        {
            Debug.LogWarning("SpawnerEnemigos: no hay carriles en la escena, no se generarán enemigos.");
        }
    }

    /// <summary>
    /// Instancia un enemigo en la posición X del spawner, a la altura (Y)
    /// de un carril elegido al azar.
    /// </summary>
    /// <param name="prefab">Prefab del enemigo que se quiere generar.</param>
    public void Spawnear(GameObject prefab)
    {
        if (prefab == null || carriles.Length == 0)
        {
            return;
        }

        Carril carril = carriles[Random.Range(0, carriles.Length)];
        Vector3 posicion = new Vector3(transform.position.x, carril.transform.position.y, 0f);

        Instantiate(prefab, posicion, Quaternion.identity);
    }
}