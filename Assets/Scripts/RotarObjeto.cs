using UnityEngine;

public class RotarObjeto : MonoBehaviour
{
    public float velocidadRotacion = 50f;

    void Update()
    {
        // Rotar el objeto sobre su eje Y
        transform.Rotate(0, velocidadRotacion * Time.deltaTime, 0);
    }
}
