using UnityEngine;

public class ColisionJugador : MonoBehaviour
{
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Detectar si colisionamos con un enemigo
        if (hit.gameObject.CompareTag("enemigo"))
        {
            // Perder una vida
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PerderVida();
            }

            // Destruir el enemigo con el que colisionamos
            Destroy(hit.gameObject);
        }
    }
}
