using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPerder : MonoBehaviour
{
   public void reintentar()
    {
        SceneManager.LoadScene("GameScene");
    }
}
