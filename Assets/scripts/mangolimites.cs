using UnityEngine;

public class mangolimites : MonoBehaviour
{
    public float limiteIzquierdo = -5.5f;
    public float limiteDerecho = 5.5f;

    void Update()
    {
        Vector3 pos = transform.position;

        // Limitar movimiento del personaje en el eje X
        pos.x = Mathf.Clamp(pos.x, limiteIzquierdo, limiteDerecho);

        transform.position = pos;
    }
}
