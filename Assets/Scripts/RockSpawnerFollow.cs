using UnityEngine;

public class RockSpawnerFollow : MonoBehaviour
{
    [Header("Seguimiento al carro")]
    public Transform target;
    public Vector3 offset = new Vector3(0f, 9f, 14f);
    public float moveSmooth = 10f;

    [Header("Lanzamiento de obstáculos")]
    public GameObject obstaclePrefab;
    public float dropInterval = 1.8f;
    public float laneSpreadX = 3.5f;
    public float lifeTime = 7f;

    private float timer;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, moveSmooth * Time.deltaTime);

        Quaternion desiredRot = Quaternion.LookRotation(target.forward, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, moveSmooth * Time.deltaTime);
    }

    void Update()
    {
        if (obstaclePrefab == null || target == null) return;

        timer += Time.deltaTime;
        if (timer >= dropInterval)
        {
            timer = 0f;
            DropObstacle();
        }
    }

    void DropObstacle()
    {
        float randomX = Random.Range(-laneSpreadX, laneSpreadX);
        Vector3 spawnPos = transform.position + transform.right * randomX;

        GameObject rock = Instantiate(obstaclePrefab, spawnPos, Random.rotation);
        Destroy(rock, lifeTime);
    }
}