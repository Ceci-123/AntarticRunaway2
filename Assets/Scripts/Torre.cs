using UnityEngine;

/// <summary>
/// Define los atributos de combate de una torre (alcance, cadencia, daño y velocidad
/// del proyectil) y expone su ícono para la cola de próximas torres.
/// No contiene lógica de disparo ni de arrastre: eso lo hacen TorreDisparo y TorreArrastrable.
/// </summary>
public class Torre : MonoBehaviour
{
    /// <summary>
    /// Etiqueta de clasificación de la torre. No modifica el comportamiento:
    /// las diferencias entre torres vienen solo de sus valores numéricos.
    /// </summary>
    public enum TipoTorre { Basica, Rapida, Pesada }

    [Header("Identidad")]
    [SerializeField] private TipoTorre tipo = TipoTorre.Basica;

    [Header("Combate")]
    [SerializeField] private float alcance = 6f;
    [SerializeField] private float cadencia = 1f;
    [SerializeField] private int dano = 1;
    [SerializeField] private float velocidadProyectil = 8f;

    private SpriteRenderer spriteRenderer;

    /// <summary>Etiqueta de clasificación de la torre.</summary>
    public TipoTorre Tipo => tipo;

    /// <summary>Distancia hacia la derecha en la que la torre detecta enemigos.</summary>
    public float Alcance => alcance;

    /// <summary>Disparos por segundo.</summary>
    public float Cadencia => cadencia;

    /// <summary>Daño que causa cada proyectil.</summary>
    public int Dano => dano;

    /// <summary>Velocidad con la que viaja el proyectil.</summary>
    public float VelocidadProyectil => velocidadProyectil;

    /// <summary>
    /// Segundos entre disparos (1 / cadencia). Se limita la cadencia a un mínimo de
    /// 0.01 para evitar divisiones por cero.
    /// </summary>
    public float Intervalo => 1f / Mathf.Max(cadencia, 0.01f);

    /// <summary>
    /// Sprite de la torre, tomado de su SpriteRenderer. Se usa para mostrar la torre
    /// en la cola de próximas torres. Devuelve null si el objeto no tiene SpriteRenderer.
    /// </summary>
    public Sprite Icono
    {
        get
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            return spriteRenderer != null ? spriteRenderer.sprite : null;
        }
    }
}