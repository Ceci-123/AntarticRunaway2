using UnityEngine;

/// <summary>
/// Controla el comportamiento básico de un enemigo: avanza en línea recta
/// hacia la izquierda y se destruye al chocar con el iglu.
/// </summary>
public class Enemigo : MonoBehaviour
{
    /// <summary>
    /// Velocidad de avance en unidades por segundo. Editable desde el Inspector.
    /// </summary>
    [SerializeField] private float velocidad = 2f;

    /// <summary>
    /// Se ejecuta una vez por frame. Delega el movimiento en <see cref="Mover"/>.
    /// </summary>
    private void Update()
    {
        Mover();
    }

    /// <summary>
    /// Desplaza al enemigo hacia la izquierda según su velocidad,
    /// usando Time.deltaTime para que sea independiente de los FPS.
    /// </summary>
    private void Mover()
    {
        transform.Translate(Vector2.left * velocidad * Time.deltaTime);
    }

    /// <summary>
    /// Se ejecuta cuando este enemigo entra en el trigger de otro collider.
    /// Si el otro objeto tiene el tag "Casa", el enemigo se destruye.
    /// </summary>
    /// <param name="otro">Collider del objeto con el que se produjo el contacto.</param>
    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Iglu"))
        {
            Destroy(gameObject);
        }
    }
}