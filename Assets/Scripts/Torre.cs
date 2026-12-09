using UnityEngine;

/// <summary>
/// Clases de torre disponibles. Los nombres son provisorios:
/// se pueden renombrar cuando se definan los roles reales de cada una.
/// </summary>
public enum TipoTorre
{
    Basica,
    Rapida,
    Pesada
}

/// <summary>
/// Datos de una torre: su clase, el color del placeholder y sus estadísticas de combate.
/// Se coloca en cada prefab de torre.
/// </summary>
public class Torre : MonoBehaviour
{
    /// <summary>
    /// Clase de esta torre. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private TipoTorre tipo;

    /// <summary>
    /// Color del placeholder. También se usa para dibujar la torre en la cola de la UI.
    /// </summary>
    [SerializeField] private Color color = Color.white;

    /// <summary>
    /// Distancia hacia la derecha, en unidades, a la que la torre detecta enemigos.
    /// </summary>
    [Header("Disparo")]
    [SerializeField] private float alcance = 6f;

    /// <summary>
    /// Cantidad de disparos por segundo.
    /// </summary>
    [SerializeField] private float cadencia = 1f;

    /// <summary>
    /// Puntos de vida que cada proyectil le quita a un enemigo.
    /// </summary>
    [SerializeField] private int dano = 1;

    /// <summary>
    /// Velocidad de los proyectiles, en unidades por segundo.
    /// </summary>
    [SerializeField] private float velocidadProyectil = 8f;

    /// <summary>
    /// Clase de esta torre, de solo lectura para otros scripts.
    /// </summary>
    public TipoTorre Tipo => tipo;

    /// <summary>
    /// Color de esta torre, de solo lectura para otros scripts.
    /// </summary>
    public Color ColorTorre => color;

    /// <summary>
    /// Alcance de detección de la torre, de solo lectura para otros scripts.
    /// </summary>

    /// <summary>
    /// Sprite de esta torre, tomado de su Sprite Renderer. Se usa para dibujarla en la cola de la UI.
    /// </summary>
    public Sprite Icono => TryGetComponent(out SpriteRenderer sr) ? sr.sprite : null;
    public float Alcance => alcance;

    /// <summary>
    /// Segundos que pasan entre un disparo y el siguiente, calculados a partir de la cadencia.
    /// </summary>
    public float Intervalo => 1f / Mathf.Max(cadencia, 0.01f);

    /// <summary>
    /// Daño de cada proyectil, de solo lectura para otros scripts.
    /// </summary>
    public int Dano => dano;

    /// <summary>
    /// Velocidad de los proyectiles, de solo lectura para otros scripts.
    /// </summary>
    public float VelocidadProyectil => velocidadProyectil;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Pinta el sprite con el color configurado.
    /// </summary>
    private void Awake()
    {
        if (TryGetComponent(out SpriteRenderer sr))
        {
            sr.color = color;
        }
    }
}