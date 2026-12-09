using UnityEngine;

/// <summary>
/// Hace que una torre dispare proyectiles cuando hay un enemigo en su carril, delante de ella.
/// Solo funciona una vez que la torre fue colocada. Usa las estadísticas del componente Torre.
/// </summary>
[RequireComponent(typeof(Torre))]
[RequireComponent(typeof(TorreArrastrable))]
public class TorreDisparo : MonoBehaviour
{
    /// <summary>
    /// Prefab del proyectil que dispara esta torre. Se asigna desde el Inspector.
    /// </summary>
    [SerializeField] private GameObject proyectilPrefab;

    /// <summary>
    /// Alto de la zona de detección. Tiene que ser menor que el alto de un carril
    /// para que la torre no detecte enemigos de carriles vecinos.
    /// </summary>
    [SerializeField] private float altoDeteccion = 0.8f;

    /// <summary>
    /// Estadísticas de la torre (alcance, cadencia, daño).
    /// </summary>
    private Torre torre;

    /// <summary>
    /// Componente que informa si la torre ya fue colocada.
    /// </summary>
    private TorreArrastrable arrastrable;

    /// <summary>
    /// Tiempo acumulado desde el último disparo.
    /// </summary>
    private float temporizador;

    /// <summary>
    /// Se ejecuta al crearse el objeto. Guarda las referencias a los componentes de la torre.
    /// </summary>
    private void Awake()
    {
        torre = GetComponent<Torre>();
        arrastrable = GetComponent<TorreArrastrable>();
        temporizador = torre.Intervalo;
    }

    /// <summary>
    /// Se ejecuta una vez por frame. Si la torre está colocada, acumula tiempo
    /// y dispara cuando pasó el intervalo y hay un enemigo al frente.
    /// </summary>
    private void Update()
    {
        if (!arrastrable.Colocada)
        {
            return;
        }

        temporizador += Time.deltaTime;

        if (temporizador >= torre.Intervalo && HayEnemigoAlFrente())
        {
            Disparar();
            temporizador = 0f;
        }
    }

    /// <summary>
    /// Revisa si hay algún enemigo dentro de la zona de detección, a la derecha de la torre.
    /// </summary>
    /// <returns>True si hay al menos un enemigo en la zona; false si no.</returns>
    private bool HayEnemigoAlFrente()
    {
        Collider2D[] colliders = Physics2D.OverlapBoxAll(CentroDeteccion(), TamanoDeteccion(), 0f);

        foreach (Collider2D otro in colliders)
        {
            if (otro.TryGetComponent(out Enemigo _))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Crea un proyectil en la posición de la torre y le indica su daño y velocidad.
    /// </summary>
    private void Disparar()
    {
        GameObject objeto = Instantiate(proyectilPrefab, transform.position, Quaternion.identity);

        if (objeto.TryGetComponent(out Proyectil proyectil))
        {
            proyectil.Configurar(torre.Dano, torre.VelocidadProyectil);
        }
    }

    /// <summary>
    /// Calcula el centro de la zona de detección: a la derecha de la torre, a la mitad del alcance.
    /// </summary>
    /// <returns>Centro de la zona de detección en coordenadas del mundo.</returns>
    private Vector2 CentroDeteccion()
    {
        return new Vector2(transform.position.x + torre.Alcance / 2f, transform.position.y);
    }

    /// <summary>
    /// Calcula el tamaño de la zona de detección: ancho igual al alcance y alto configurable.
    /// </summary>
    /// <returns>Tamaño de la zona de detección.</returns>
    private Vector2 TamanoDeteccion()
    {
        return new Vector2(torre.Alcance, altoDeteccion);
    }

    /// <summary>
    /// Dibuja la zona de detección en la Scene view cuando la torre está seleccionada,
    /// para poder ajustar el alcance visualmente. No tiene efecto en el juego.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (!TryGetComponent(out Torre datos))
        {
            return;
        }

        Gizmos.color = Color.red;
        Vector3 centro = new Vector3(transform.position.x + datos.Alcance / 2f, transform.position.y, 0f);
        Gizmos.DrawWireCube(centro, new Vector3(datos.Alcance, altoDeteccion, 0f));
    }
}