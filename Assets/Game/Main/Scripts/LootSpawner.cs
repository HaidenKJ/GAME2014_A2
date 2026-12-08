using UnityEngine;

public class LootSpawner : MonoBehaviour
{
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] GameObject[] CoinPrefab;
    [Range(0f, 1f)] [SerializeField] float spawnChance = 0.6f; // 60% chance each point gets something

    void Start()
    {
        if (CoinPrefab.Length == 0) return;

        foreach (Transform point in spawnPoints)
        {
            if (Random.value > spawnChance) continue; // This point stays empty this time

            GameObject prefab = CoinPrefab[Random.Range(0, CoinPrefab.Length)];
            Instantiate(prefab, point.position, Quaternion.identity);
        }
    }

    void OnDrawGizmos() // Shows spawn points in the Scene view
    {
        if (spawnPoints == null) return;
        Gizmos.color = Color.yellow;
        foreach (Transform p in spawnPoints)
        {
            if (p != null) 
            {
                Gizmos.DrawWireSphere(p.position, 0.3f);
            }
        }
    }
}