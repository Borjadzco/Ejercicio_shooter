using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void jugar() {
        SceneManager.LoadScene("GameScene");
    }
    public void creditos() {
        SceneManager.LoadScene("Credits");
    }
    public void Salir() {
        Application.Quit();
        Debug.Log("saliendo...");
    }
}
