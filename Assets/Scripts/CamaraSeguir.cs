using UnityEngine;
 
// Sesión 32 · La cámara sigue al jugador (solución del reto)
public class CamaraSeguir : MonoBehaviour
{
    public Transform objetivo;
    public Vector3 desplazamiento = new Vector3(0f, 1f, -10f);
    public float suavizado = 5f;   // mayor = sigue más rápido
 
    void LateUpdate()
    {
        if (objetivo == null) return;
        Vector3 destino = objetivo.position + desplazamiento;
        transform.position = Vector3.Lerp(transform.position, destino, suavizado * Time.deltaTime);
    }
}
