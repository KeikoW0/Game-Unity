using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    public GameObject bossPrefab;       // Prefab boss (drag di Inspector)
    public Transform spawnPoint;        // Lokasi spawn boss
    public float spawnInterval = 10f;   // Berapa detik sekali spawn boss
    public float bossLifetime = 5f;     // Berapa detik boss hidup sebelum hilang

    private GameObject currentBoss;     // Referensi boss yang sedang ada

    void Start()
    {
        // Jalankan spawn berulang-ulang
        InvokeRepeating("SpawnBoss", 0f, spawnInterval);
    }

    void SpawnBoss()
    {
        // Kalau masih ada boss hidup, jangan spawn lagi
        if (currentBoss != null) return;

        // Spawn boss
        currentBoss = Instantiate(bossPrefab, spawnPoint.position, Quaternion.identity);

        // Hapus boss setelah beberapa detik
        Destroy(currentBoss, bossLifetime);
    }
}
