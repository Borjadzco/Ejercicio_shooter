using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Vidas")]
    public int vidas = 3;
    public TextMeshProUGUI textoVidas;

    [Header("Timer")]
    public TextMeshProUGUI textoTimer;
    public float timer = 0f;

    [Header("Puntuación")]
    public int puntuacion = 0;
    public TextMeshProUGUI textoPuntuacion;

    [Header("Respawn")]
    public Transform puntoRespawn;
    public GameObject jugador;

    [Header("Referencias")]
    public GeneracionEnemigos generacionEnemigos;

    private static GameManager instance;

    public static GameManager Instance
    {
        get { return instance; }
    }

    void Awake()
    {
        // Singleton para acceder desde otros scripts
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ActualizarUI();
    }

    void Update()
    {
        // Incrementar el timer
        timer += Time.deltaTime;

        if (textoTimer != null)
        {
            textoTimer.text = "Tiempo: " + Mathf.FloorToInt(timer).ToString() + "s";
        }
    }

    // Método para perder una vida
    public void PerderVida()
    {
        vidas--;
        ActualizarUI();

        if (vidas <= 0)
        {
            // Game Over
            GameOver();
        }
        else
        {
            // Reiniciar posición y dificultad
            ReiniciarJugador();
        }
    }

    // Método para reiniciar al jugador después de perder una vida
    void ReiniciarJugador()
    {
        // Destruir todos los enemigos
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("enemigo");
        foreach (GameObject enemigo in enemigos)
        {
            Destroy(enemigo);
        }

        // Reiniciar timer de dificultad
        timer = 0f;

        // Reiniciar generación de enemigos
        if (generacionEnemigos != null)
        {
            generacionEnemigos.ReiniciarDificultad();
        }

        // Mover jugador al punto de respawn
        if (jugador != null && puntoRespawn != null)
        {
            CharacterController controller = jugador.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
                jugador.transform.position = puntoRespawn.position;
                jugador.transform.rotation = puntoRespawn.rotation;
                controller.enabled = true;
            }
        }
    }

    // Método para sumar puntos
    public void SumarPuntos(int puntos)
    {
        puntuacion += puntos;
        ActualizarUI();
    }

    // Actualizar interfaz
    void ActualizarUI()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidas.ToString();
        }

        if (textoPuntuacion != null)
        {
            textoPuntuacion.text = "Puntos: " + puntuacion.ToString();
        }
    }

    // Game Over
    void GameOver()
    {
        // Cargar escena de Game Over (asegúrate de tenerla creada)
        SceneManager.LoadScene("GameOver");
    }
}