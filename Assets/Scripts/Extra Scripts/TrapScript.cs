using UnityEngine;

public class TrapScript : MonoBehaviour
{
    public float shootTime;
    public float shootInterval = 2f;
    public GameObject Object;
    public Vector3 ObjectPosition = new Vector3(-1.5f,0,0);
    private void Update()
    {
        shootTime -= Time.deltaTime;

        if (shootTime <= 0)
        {
            Shoot();
            shootTime = shootInterval;
        }
    }
    public void Shoot()
    {
        Vector3 spawnPos = transform.position + transform.up * 0.75f; 
        Quaternion rot = transform.rotation * Quaternion.Euler(0, 0, -90);
        Instantiate(Object, spawnPos, rot);
    }
}
