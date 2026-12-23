using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class GameManager : MonoBehaviour
{
    [Header("Yol ve Oyuncu Ayarlarý")]
    [SerializeField] private List<GameObject> Roads = new List<GameObject>();
    [SerializeField] private Transform playerPrefab;
    [SerializeField] private Transform carSpawn;
    [SerializeField] private float roadLength = 3.194f;
    [SerializeField] private float roadOverlap = 0.05f;
    [SerializeField] private float zOffset = 0f;
    [SerializeField] private int initialRoadCount = 14;
    [SerializeField] private int aheadRoadsToKeep = 10;
    [SerializeField] private float behindCleanupDistance = 12f;

    [Header("Skor ve Bonus")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private int bonusScoreTotal = 0;

    private readonly List<GameObject> spawnedRoads = new List<GameObject>();
    private float nextSpawnZ = 0f;
    private float previousPlayerZ = 0f;

    void Start()
    {
        UpdateScoreUI();

        if (playerPrefab != null)
        {
            previousPlayerZ = playerPrefab.position.z;
        }

        if (Roads.Count == 0) return;

        for (int i = 0; i < initialRoadCount; i++)
        {
            if (i == 0)
            {
                GameObject prefab = Roads[0];
                Vector3 firstPos = new Vector3(0f, 0f, zOffset);
                GameObject firstRoad = Instantiate(prefab, firstPos, prefab.transform.rotation);
                firstRoad.transform.localScale = prefab.transform.localScale;
                spawnedRoads.Add(firstRoad);
                nextSpawnZ = zOffset + GetEffectiveRoadLength();
            }
            else
            {
                CreateRoad();
            }
        }
    }

    void Update()
    {
        if (playerPrefab == null || Roads.Count == 0) return;

        float effectiveLength = GetEffectiveRoadLength();

        while (playerPrefab.position.z + (effectiveLength * aheadRoadsToKeep) > nextSpawnZ)
        {
            CreateRoad();
        }

        CleanupBehindRoads();
    }

    private void FixedUpdate()
    {
        if (playerPrefab == null || carSpawn == null) return;

        float deltaZ = playerPrefab.position.z - previousPlayerZ;
        carSpawn.position += new Vector3(0f, 0f, deltaZ);
        previousPlayerZ = playerPrefab.position.z;
    }

    void CreateRoad()
    {
        GameObject prefab = Roads[UnityEngine.Random.Range(0, Roads.Count)];
        Vector3 spawnPosition = new Vector3(0f, 0f, nextSpawnZ);
        GameObject road = Instantiate(prefab, spawnPosition, prefab.transform.rotation);
        road.transform.localScale = prefab.transform.localScale;
        spawnedRoads.Add(road);
        nextSpawnZ += GetEffectiveRoadLength();
    }

    private float GetEffectiveRoadLength()
    {
        return Mathf.Max(0.1f, roadLength - roadOverlap);
    }

    private void CleanupBehindRoads()
    {
        if (playerPrefab == null) return;

        for (int i = spawnedRoads.Count - 1; i >= 0; i--)
        {
            GameObject road = spawnedRoads[i];
            if (road == null)
            {
                spawnedRoads.RemoveAt(i);
                continue;
            }

            if (road.transform.position.z + roadLength < playerPrefab.position.z - behindCleanupDistance)
            {
                Destroy(road);
                spawnedRoads.RemoveAt(i);
            }
        }
    }

    public void AddBonusScore(int amount)
    {
        bonusScoreTotal += amount;
        Debug.Log($"AddBonusScore calisti! Yeni bonusScoreTotal: {bonusScoreTotal}");
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE : {bonusScoreTotal}";
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }
}