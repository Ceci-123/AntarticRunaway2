using UnityEngine;

/// <summary>
/// Representa un carril del campo donde se pueden colocar torres.
/// El área del carril la define su BoxCollider2D. Se encarga de calcular
/// en qué posición exacta queda una torre soltada sobre él.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class Carril : MonoBehaviour
{
    /// <summary>
    /// Distancia que se deja libre en cada extremo del carril, para que una torre
    /// colocada en el borde no quede mitad afuera. Editable desde el Inspector.
    /// </summary>
    [SerializeField] private float margen = 0.5f;

    /// <summary>
    /// Collider que define el área del carril. Se obtiene del mismo objeto.
    /// </summary>
    private BoxCollider2D area;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Guarda la referencia al collider del carril.
    /// </summary>
    private void Awake()
    {
        area = GetComponent<BoxCollider2D>();
    }

    /// <summary>
    /// Calcula dónde queda una torre soltada sobre este carril: centrada
    /// verticalmente en el carril y con la posición X limitada al ancho del carril.
    /// </summary>
    /// <param name="posicion">Posición en el mundo donde se soltó la torre.</param>
    /// <returns>Posición final de la torre, ajustada al carril.</returns>
    public Vector3 AjustarPosicion(Vector3 posicion)
    {
        Bounds limites = area.bounds;
        float x = Mathf.Clamp(posicion.x, limites.min.x + margen, limites.max.x - margen);

        return new Vector3(x, limites.center.y, 0f);
    }
}