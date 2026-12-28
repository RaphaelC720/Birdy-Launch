using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    private float timer;
    public float Speed = 1;
    public float halftime;
    public float totaltime;
    private Rigidbody2D PlaformRB;

    void Start()
    {
        PlaformRB = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        timer += 1 * Time.deltaTime;
        if (timer >= totaltime)
        {
            timer = 0f;
        }
        if (timer <= halftime)
        {
            transform.Translate(transform.right * -Speed * Time.deltaTime);
        }
        if (timer >= halftime)
        {
            transform.Translate(transform.right * Speed * Time.deltaTime);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.contacts[0].normal.y < -0.5f)
            {
                collision.transform.SetParent(transform);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
            collision.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
        }
    }
}
