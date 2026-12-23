using UnityEngine;

public class MagnetSpawner : MonoBehaviour
{
    [SerializeField] private GameObject magnetPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnInterval = 18f;
    [SerializeField] private float spawnAheadZ = 12f;
    [SerializeField] private float yOffset = 0.5f;

    private float[] lanes = { -0.722f, -0.364f, 0f };
    private float timer;

    private void Update()
    {
        if (magnetPrefab == null || player == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            float laneX = lanes[UnityEngine.Random.Range(0, lanes.Length)];
            Vector3 pos = new Vector3(laneX, player.position.y + yOffset, player.position.z + spawnAheadZ);
            Instantiate(magnetPrefab, pos, Quaternion.identity);
        }
    }
}