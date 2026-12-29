using UnityEngine;

public class PushableBlock : MonoBehaviour
{
    public Vector2 Spawnpoint;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("hazard"))
        {
            transform.position = Spawnpoint;
        }
    }
}
