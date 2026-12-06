using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Permite arrastrar una torre con el mouse (o con el dedo) y soltarla sobre un carril.
/// Si se suelta sobre un carril, la torre se acomoda ahí y queda fija.
/// Si se suelta afuera, vuelve a la posición de la que salió.
/// Requiere un Collider2D en la torre y un Physics 2D Raycaster en la cámara.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class TorreArrastrable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    /// <summary>
    /// Cámara principal, usada para convertir la posición del mouse a posición del mundo.
    /// </summary>
    private Camera camara;

    /// <summary>
    /// Posición de la torre al empezar a arrastrarla. A este punto vuelve si se suelta fuera de un carril.
    /// </summary>
    private Vector3 posicionOrigen;

    /// <summary>
    /// Diferencia entre el centro de la torre y el punto donde se la agarró,
    /// para que no "salte" hacia el cursor al empezar a arrastrar.
    /// </summary>
    private Vector3 desfase;

    /// <summary>
    /// Indica si la torre ya fue colocada en un carril. Una vez colocada, ya no se puede arrastrar.
    /// </summary>
    private bool colocada;

    /// <summary>
    /// Indica si la torre ya fue colocada en un carril, de solo lectura para otros scripts.
    /// </summary>
    public bool Colocada => colocada;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Guarda la referencia a la cámara principal.
    /// </summary>
    private void Awake()
    {
        camara = Camera.main;
    }

    /// <summary>
    /// Se ejecuta cuando empieza el arrastre. Guarda la posición de origen
    /// y el desfase entre el cursor y el centro de la torre.
    /// </summary>
    /// <param name="eventData">Datos del puntero, incluida su posición en pantalla.</param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (colocada)
        {
            return;
        }

        posicionOrigen = transform.position;
        desfase = transform.position - PosicionEnMundo(eventData);
    }

    /// <summary>
    /// Se ejecuta en cada frame mientras se arrastra. Mueve la torre siguiendo al cursor.
    /// </summary>
    /// <param name="eventData">Datos del puntero, incluida su posición en pantalla.</param>
    public void OnDrag(PointerEventData eventData)
    {
        if (colocada)
        {
            return;
        }

        transform.position = PosicionEnMundo(eventData) + desfase;
    }

    /// <summary>
    /// Se ejecuta al soltar. Si la torre quedó sobre un carril, se acomoda en él y se marca como colocada;
    /// si no, vuelve a su posición de origen.
    /// </summary>
    /// <param name="eventData">Datos del puntero, incluida su posición en pantalla.</param>
    public void OnEndDrag(PointerEventData eventData)
    {
        if (colocada)
        {
            return;
        }

        Carril carril = BuscarCarril(transform.position);

        if (carril != null)
        {
            transform.position = carril.AjustarPosicion(transform.position);
            colocada = true;
        }
        else
        {
            transform.position = posicionOrigen;
        }
    }

    /// <summary>
    /// Convierte la posición del puntero en pantalla a una posición en el mundo del juego (con Z en 0).
    /// </summary>
    /// <param name="eventData">Datos del puntero, incluida su posición en pantalla.</param>
    /// <returns>Posición del puntero en coordenadas del mundo.</returns>
    private Vector3 PosicionEnMundo(PointerEventData eventData)
    {
        Vector3 posicion = camara.ScreenToWorldPoint(eventData.position);
        posicion.z = 0f;

        return posicion;
    }

    /// <summary>
    /// Busca si hay un carril en la posición indicada.
    /// </summary>
    /// <param name="posicion">Posición del mundo donde se quiere buscar.</param>
    /// <returns>El carril que está en esa posición, o null si no hay ninguno.</returns>
    private Carril BuscarCarril(Vector3 posicion)
    {
        Collider2D[] colliders = Physics2D.OverlapPointAll(posicion);

        foreach (Collider2D collider in colliders)
        {
            if (collider.TryGetComponent(out Carril carril))
            {
                return carril;
            }
        }

        return null;
    }
}