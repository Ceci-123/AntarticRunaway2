using UnityEngine;

/// <summary>
/// Controla el comportamiento básico de un enemigo: avanza en línea recta
/// hacia la izquierda, daña al iglú al alcanzarlo, y muere si recibe suficiente daño.
/// </summary>
public class Enemigo : MonoBehaviour
{
    /// <summary>
    /// Velocidad de avance en unidades por segundo. Editable desde el Inspector.
    /// </summary>
    [SerializeField] private float velocidad = 2f;

    /// <summary>
    /// Posición X por debajo de la cual el enemigo se destruye, para que un enemigo que
    /// pasó de largo sin tocar el iglú no deje la oleada sin terminar.
    /// </summary>
    [SerializeField] private float limiteIzquierdo = -12f;

    /// <summary>
    /// Puntos de vida que le quita al iglú al chocar con él.
    /// </summary>
    [SerializeField] private int dano = 1;

    /// <summary>
    /// Puntos de vida del enemigo. Cuando llegan a cero, el enemigo se destruye.
    /// </summary>
    [SerializeField] private int vida = 3;

    /// <summary>
    /// Se ejecuta una vez por frame. Delega el movimiento en <see cref="Mover"/>.
    /// </summary>
    private void Update()
    {
        Mover();
    }

    /// <summary>
    /// Desplaza al enemigo hacia la izquierda según su velocidad, usando Time.deltaTime
    /// para que sea independiente de los FPS. Si sale por el lado izquierdo de la pantalla,
    /// se destruye.
    /// </summary>
    private void Mover()
    {
        transform.Translate(Vector2.left * velocidad * Time.deltaTime);

        if (transform.position.x < limiteIzquierdo)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Resta vida al enemigo. Si la vida llega a cero o menos, el enemigo se destruye.
    /// </summary>
    /// <param name="cantidad">Puntos de vida que se descuentan.</param>
    public void RecibirDano(int cantidad)
    {
        vida -= cantidad;

        if (vida <= 0)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Se ejecuta cuando este enemigo entra en el trigger de otro collider.
    /// Si el otro objeto tiene el tag "Iglu", le aplica el daño y el enemigo se destruye.
    /// </summary>
    /// <param name="otro">Collider del objeto con el que se produjo el contacto.</param>
    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Iglu") && otro.TryGetComponent(out Iglu iglu))
        {
            iglu.RecibirDano(dano);
            Destroy(gameObject);
        }
    }
}