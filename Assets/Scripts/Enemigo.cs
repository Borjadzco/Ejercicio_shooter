using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemigo : MonoBehaviour
{
    private Transform jugador;
    private NavMeshAgent agente;

    void Start()
    {
        // Buscar al jugador por su etiqueta
        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        // Obtener el componente NavMeshAgent
        agente = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Si el jugador existe, seguirlo
        if (jugador != null && agente != null)
        {
            agente.SetDestination(jugador.position);
        }
    }
}
