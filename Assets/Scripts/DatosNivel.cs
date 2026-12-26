using System;
using UnityEngine;

/// <summary>
/// Describe un grupo de enemigos del mismo tipo dentro de una oleada: cuál es,
/// cuántos salen y cada cuántos segundos aparece uno.
/// No es un componente: se edita desde el Inspector dentro de una <see cref="Oleada"/>.
/// Un nivel se describe como una lista de oleadas, y cada oleada como grupos de enemigos que salen uno después de otro (por ejemplo, 5 del A y después 3 del B).
/// </summary>
[Serializable]
public class GrupoEnemigos
{
    /// <summary>
    /// Prefab del enemigo que se genera en este grupo.
    /// </summary>
    [SerializeField] private GameObject enemigoPrefab;

    /// <summary>
    /// Cantidad de enemigos que salen en este grupo.
    /// </summary>
    [SerializeField] private int cantidad = 5;

    /// <summary>
    /// Segundos que pasan entre un enemigo del grupo y el siguiente.
    /// </summary>
    [SerializeField] private float intervalo = 2f;

    /// <summary>
    /// Prefab del enemigo del grupo, de solo lectura para otros scripts.
    /// </summary>
    public GameObject EnemigoPrefab => enemigoPrefab;

    /// <summary>
    /// Cantidad de enemigos del grupo, de solo lectura para otros scripts.
    /// </summary>
    public int Cantidad => cantidad;

    /// <summary>
    /// Segundos entre enemigos del grupo, de solo lectura para otros scripts.
    /// </summary>
    public float Intervalo => intervalo;
}

/// <summary>
/// Una oleada: una lista de grupos de enemigos que se lanzan en orden,
/// un grupo después del otro.
/// </summary>
[Serializable]
public class Oleada
{
    /// <summary>
    /// Grupos de enemigos de esta oleada, en el orden en que se lanzan.
    /// </summary>
    [SerializeField] private GrupoEnemigos[] grupos;

    /// <summary>
    /// Grupos de la oleada, de solo lectura para otros scripts.
    /// </summary>
    public GrupoEnemigos[] Grupos => grupos;
}

/// <summary>
/// Datos de un nivel: sus oleadas y los tiempos de espera. Es un archivo que se crea
/// desde el menú del proyecto y se edita en el Inspector, sin tocar código,
/// así que armar un nivel nuevo es completar los datos de uno nuevo.
/// </summary>
[CreateAssetMenu(fileName = "Nivel", menuName = "Tower Defense/Nivel")]
public class DatosNivel : ScriptableObject
{
    /// <summary>
    /// Nombre del nivel, para mostrar en pantalla más adelante.
    /// </summary>
    [SerializeField] private string nombre = "Nivel";

    /// <summary>
    /// Segundos de espera desde que empieza el nivel hasta que sale la primera oleada.
    /// </summary>
    [SerializeField] private float pausaInicial = 3f;

    /// <summary>
    /// Segundos de descanso entre que se elimina a todos los enemigos de una oleada
    /// y empieza la siguiente.
    /// </summary>
    [SerializeField] private float pausaEntreOleadas = 6f;

    /// <summary>
    /// Oleadas del nivel, en el orden en que se lanzan.
    /// </summary>
    [SerializeField] private Oleada[] oleadas;

    /// <summary>
    /// Nombre del nivel, de solo lectura para otros scripts.
    /// </summary>
    public string Nombre => nombre;

    /// <summary>
    /// Espera inicial del nivel, de solo lectura para otros scripts.
    /// </summary>
    public float PausaInicial => pausaInicial;

    /// <summary>
    /// Descanso entre oleadas, de solo lectura para otros scripts.
    /// </summary>
    public float PausaEntreOleadas => pausaEntreOleadas;

    /// <summary>
    /// Oleadas del nivel, de solo lectura para otros scripts.
    /// </summary>
    public Oleada[] Oleadas => oleadas;
}