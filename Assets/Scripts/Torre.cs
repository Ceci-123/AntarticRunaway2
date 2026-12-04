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
/// Datos de una torre. Por ahora guarda su clase y el color del placeholder;
/// más adelante va a sumar alcance, daño y cadencia de disparo.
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
    /// Clase de esta torre, de solo lectura para otros scripts.
    /// </summary>
    public TipoTorre Tipo => tipo;

    /// <summary>
    /// Color de esta torre, de solo lectura para otros scripts.
    /// </summary>
    public Color ColorTorre => color;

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