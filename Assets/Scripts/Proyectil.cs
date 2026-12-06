using UnityEngine;

/// <summary>
/// Proyectil disparado por una torre. Viaja en línea recta hacia la derecha,
/// daña al primer enemigo que toca y desaparece. Si no toca a nadie,
/// se destruye solo pasado su tiempo de vida.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Proyectil : MonoBehaviour
{
    /// <summary>
    /// Segundos que el proyectil existe antes de destruirse solo si no golpea a nadie.
    /// </summary>
    [SerializeField] private float tiempoDeVida = 3f;

    /// <summary>
    /// Daño que inflige al enemigo que golpea. Lo define la torre al dispararlo.
    /// </summary>
    private int dano = 1;

    /// <summary>
    /// Rigidbody2D usado para mover el proyectil.
    /// </summary>
    private Rigidbody2D rb;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Guarda el Rigidbody2D y desactiva la gravedad.
    /// </summary>
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    /// <summary>
    /// Se ejecuta antes del primer frame. Programa la destrucción del proyectil
    /// cuando se cumpla su tiempo de vida.
    /// </summary>
    private void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    /// <summary>
    /// Define el daño y la velocidad del proyectil, y lo pone en movimiento hacia la derecha.
    /// La llama la torre justo después de crearlo.
    /// </summary>
    /// <param name="cantidadDano">Puntos de vida que le quita al enemigo que golpee.</param>
    /// <param name="velocidad">Velocidad de avance en unidades por segundo.</param>
    public void Configurar(int cantidadDano, float velocidad)
    {
        dano = cantidadDano;
        rb.linearVelocity = Vector2.right * velocidad;
    }

    /// <summary>
    /// Se ejecuta cuando el proyectil entra en el trigger de otro collider.
    /// Si es un enemigo, le aplica el daño y el proyectil se destruye.
    /// </summary>
    /// <param name="otro">Collider del objeto con el que se produjo el contacto.</param>
    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.TryGetComponent(out Enemigo enemigo))
        {
            enemigo.RecibirDano(dano);
            Destroy(gameObject);
        }
    }
}