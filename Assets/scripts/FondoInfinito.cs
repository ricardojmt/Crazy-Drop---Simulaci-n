using UnityEngine;

public class FondoInfinito : MonoBehaviour
{
    public bool loopVertical = true;         // true para caída (vertical)
    public float extraOffset = 0.01f;       // corrige errores de precisión
    private float spriteHeight;
    private Camera cam;

    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) {
            Debug.LogError("FondoInfinito requiere SpriteRenderer");
            enabled = false;
            return;
        }
        spriteHeight = sr.bounds.size.y;
        cam = Camera.main;
    }

    void Update()
    {
        if (!loopVertical || cam == null) return;

        // si la cámara bajó más que la posición del fondo - spriteHeight, movemos el fondo hacia abajo
        float camY = cam.transform.position.y;
        if (camY < transform.position.y - spriteHeight + extraOffset)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y - spriteHeight * 2f, transform.position.z);
        }
        // Si usas 2 copias, cada una se teleportará cuando la cam la sobrepase.
    }
}
