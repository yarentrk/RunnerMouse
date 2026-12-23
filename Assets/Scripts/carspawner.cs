using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class carspawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject[] carPrefabs;

    [SerializeField] private float minSpawnTime = 1f;
    [SerializeField] private float maxSpawnTime = 3f;

    // Üretilecek peynirler
    [SerializeField] private GameObject[] cheeses;

    // Minimum ve maksimum peynir üretme aralýðý
    [SerializeField] private float cheesesSpawnMin = 3f;
    [SerializeField] private float cheesesSpawnMax = 10f;

    [SerializeField] private CharacterController playerController;

    void Start()
    {
        if (playerController == null)
        {
            playerController = FindObjectOfType<CharacterController>();
        }

        StartCoroutine(SpawnCars());
        StartCoroutine(SpawnCheeses());
    }

    IEnumerator SpawnCars()
    {
        while (playerController != null && playerController.isAlive)
        {
            float randomTime = UnityEngine.Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(randomTime);

            if (playerController == null || !playerController.isAlive)
                yield break;

            if (spawnPoints.Length > 0 && carPrefabs.Length > 0)
            {
                int spawnIndex = UnityEngine.Random.Range(0, spawnPoints.Length);
                Transform selectedSpawnPoint = spawnPoints[spawnIndex];

                int carIndex = UnityEngine.Random.Range(0, carPrefabs.Length);
                Instantiate(carPrefabs[carIndex], selectedSpawnPoint.position, selectedSpawnPoint.rotation);
            }
        }
    }

    IEnumerator SpawnCheeses()
    {
        while (playerController != null && playerController.isAlive)
        {
            // Rastgele bir süre bekletelim
            float randomTime = UnityEngine.Random.Range(cheesesSpawnMin, cheesesSpawnMax);
            yield return new WaitForSeconds(randomTime);

            if (playerController == null || !playerController.isAlive)
                yield break;

            // Rastgele bir referans noktasý seçelim
            if (spawnPoints.Length > 0 && cheeses.Length > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, spawnPoints.Length);
                Transform spawnPoint = spawnPoints[randomIndex];

                // Peyniri üretmek
                Instantiate(cheeses[0], spawnPoint.position, spawnPoint.rotation);
            }
        }
    }
}