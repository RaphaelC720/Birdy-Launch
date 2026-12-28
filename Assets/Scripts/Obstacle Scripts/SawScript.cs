using UnityEngine;

public class SawScript : MonoBehaviour
{
    public float timer;
    public float SawSpeed = 1;
    private Rigidbody2D SawRB;

    void Start()
    {
        SawRB = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        timer += 1 * Time.deltaTime;
        if (timer >= 4f)
        {
            timer = 0f;
        }
        if (timer <= 2f)
        {
            transform.Translate(transform.right * -SawSpeed * Time.deltaTime);
        }
        if (timer >= 2f)
        {
            transform.Translate(transform.right * SawSpeed * Time.deltaTime);
        }
    }
}
