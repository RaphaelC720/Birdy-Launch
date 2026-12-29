using UnityEngine;

public class ArrowScript : MonoBehaviour
{
    private Rigidbody2D arrowRB;
    public float speed;

    private void Start()
    {
        arrowRB = GetComponent<Rigidbody2D>();
        arrowRB.linearVelocity = -transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("wall") || other.gameObject.CompareTag("Player"))
        {
           Destroy(gameObject);
        }
    }
}
