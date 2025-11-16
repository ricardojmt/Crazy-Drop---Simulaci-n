using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform mango;

    public float minX = -5f;  // límite izquierdo
    public float maxX = 5f;   // límite derecho

    void Update()
    {
        if (mango != null)
        {
            Vector3 pos = transform.position;

            // seguir en X y Y
            pos.x = Mathf.Clamp(mango.position.x, minX, maxX);
            pos.y = mango.position.y;

            transform.position = pos;
        }
    }
}
