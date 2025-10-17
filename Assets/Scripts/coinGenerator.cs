using UnityEngine;

public class CoinSpawner : MonoBehaviour {

    public GameObject coinPrefab;
    public int numberOfCoins = 0;
    bool blocked;

    public Vector3 arenaMinBounds = new Vector3(-9f, 0.5f, -9f);
    public Vector3 arenaMaxBounds = new Vector3(9f, 0.5f, 9f);

    void Start() {
        CoinGenerator();
    }
    void CoinGenerator() {
        for (int i = 0; i < numberOfCoins - 1; i++) {
            float x = Random.Range(arenaMinBounds.x, arenaMaxBounds.x);
            float y = Random.Range(arenaMinBounds.y, arenaMaxBounds.y);
            float z = Random.Range(arenaMinBounds.z, arenaMaxBounds.z);
            Vector3 spawnPosition = new Vector3(x, y, z);

            Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
