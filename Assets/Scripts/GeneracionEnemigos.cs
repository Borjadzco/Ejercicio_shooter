using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GeneracionEnemigos : MonoBehaviour
{
    [Header("Configuración Enemigos")]
    public GameObject enemigoPrefab;
    public Transform[] puntosInicio;

    [Header("Dificultad")]
    public float tasaRefresco = 3f;
    public float tasaRefrescoInicial = 3f;
    public float velocidadBase = 3.5f;
    public float incrementoVelocidad = 0.5f;
    public float incrementoTasa = 0.3f;

    void Start()
    {
        tasaRefrescoInicial = tasaRefresco;
        // Iniciar la corrutina de generación de enemigos
        StartCoroutine(GenerarEnemigosCorrutina());
    }

    // Corrutina para generar enemigos continuamente
    IEnumerator GenerarEnemigosCorrutina()
    {
        while (true)
        {
            // Esperar el tiempo de refresco antes de generar el siguiente enemigo
            yield return new WaitForSeconds(tasaRefresco);

            // Generar un enemigo
            GenerarEnemigo();

            // Aumentar la dificultad según el tiempo transcurrido
            AumentarDificultad();
        }
    }

    // Método para generar un enemigo en un punto aleatorio
    void GenerarEnemigo()
    {
        if (enemigoPrefab != null && puntosInicio.Length > 0)
        {
            // Elegir un punto de inicio aleatorio
            int indiceAleatorio = Random.Range(0, puntosInicio.Length);
            Transform puntoInicio = puntosInicio[indiceAleatorio];

            // Instanciar el enemigo en ese punto
            GameObject nuevoEnemigo = Instantiate(enemigoPrefab, puntoInicio.position, puntoInicio.rotation);

            // Ajustar la velocidad del enemigo según el tiempo transcurrido
            NavMeshAgent agente = nuevoEnemigo.GetComponent<NavMeshAgent>();
            if (agente != null && GameManager.Instance != null)
            {
                // Aumentar velocidad cada 10 segundos
                float multiplicador = Mathf.Floor(GameManager.Instance.timer / 10f);
                agente.speed = velocidadBase + (multiplicador * incrementoVelocidad);
            }
        }
    }

    // Método para aumentar la dificultad
    void AumentarDificultad()
    {
        if (GameManager.Instance != null)
        {
            // Cada 10 segundos, reducir la tasa de refresco (aparecen más rápido)
            float multiplicador = Mathf.Floor(GameManager.Instance.timer / 10f);
            tasaRefresco = Mathf.Max(0.5f, tasaRefrescoInicial - (multiplicador * incrementoTasa));
        }
    }

    // Método para reiniciar la dificultad
    public void ReiniciarDificultad()
    {
        tasaRefresco = tasaRefrescoInicial;
    }
}