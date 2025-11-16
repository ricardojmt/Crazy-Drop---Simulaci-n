using UnityEngine;

public class TilemapInfinito : MonoBehaviour
{
    public Transform camara;
    public float alturaChunk;
    public float offset = -20f; // Distancia antes del teletransporte

    private void Update()
    {
        // Si la cámara ya pasó este bloque...
        if (camara.position.y < transform.position.y + offset)
        {
            // ...mueve el bloque más abajo
            transform.position = new Vector3(
                transform.position.x,
                transform.position.y - alturaChunk,
                transform.position.z
            );
        }
    }
}