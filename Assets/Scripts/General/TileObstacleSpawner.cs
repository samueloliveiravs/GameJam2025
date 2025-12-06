using UnityEngine;

public class TileObstacleSpawner : MonoBehaviour
{
    [Header("Prefabs de obstáculos (cada um cobre as 3 lanes)")]
    [SerializeField] private GameObject[] obstaclePrefabs;

    [Header("Ponto onde o obstáculo vai nascer")]
    [SerializeField] private Transform spawnPoint;

    private GameObject _currentObstacle;

    private void Start()
    {
        SpawnObstacle();
    }
    public void SpawnObstacle()
    {
        ClearObstacle();

        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning($"[{name}] TileObstacleSpawner: Nenhum obstaclePrefab configurado.");
            return;
        }

        Transform point = spawnPoint != null ? spawnPoint : transform;
        GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

        _currentObstacle = Instantiate(prefab, point.position, point.rotation);
    }

    public void ClearObstacle()
    {
        if (_currentObstacle != null)
        {
            Destroy(_currentObstacle);
            _currentObstacle = null;
        }
    }
}
