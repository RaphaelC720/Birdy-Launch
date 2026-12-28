using UnityEngine;

public class FallingSpike : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("hazard"))
        {
            Destroy(gameObject);
        }
    }
}
