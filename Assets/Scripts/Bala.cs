using UnityEngine;

public class Bala : MonoBehaviour
{
    public float tiempoDeVida = 5f;
    public int puntosAlDestruir = 10;

    void Start()
    {
        // Destruir la bala después de un tiempo para no saturar la escena
        Destroy(gameObject, tiempoDeVida);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Si colisiona con un enemigo, destruirlo y sumar puntos
        if (collision.gameObject.CompareTag("enemigo"))
        {
            Destroy(collision.gameObject);

            // Sumar puntos
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SumarPuntos(puntosAlDestruir);
            }
        }

        // Destruir la bala cuando colisione con cualquier objeto
        Destroy(gameObject);
    }
}