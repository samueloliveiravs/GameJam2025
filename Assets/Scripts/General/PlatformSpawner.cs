using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // se estiver usando Slider

public class PlatformSpawner : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform player;               // Player
    [SerializeField] private GameObject platformPrefab;      // Tile "normal"
    [SerializeField] private GameObject startPlatformPrefab; // Tile inicial
    [SerializeField] private GameObject endPlatformPrefab;   // Tile final (linha de chegada)

    [Header("Configuração de Plataforma")]
    [SerializeField] private float platformHeight = 5f;      // Distância entre plataformas no eixo Y
    [SerializeField] private int initialPlatformCount = 8;   // Quantas plataformas normais no início
    [SerializeField] private float spawnAheadDistance = 30f; // Até quantas unidades acima do player gerar

    [Header("Meta / Progresso")]
    [Tooltip("Quantos degraus (tiles) acima do tile inicial até a meta (incluindo o tile final).")]
    [SerializeField] private int totalTilesToGoal = 50;
    [SerializeField] private Slider progressSlider;

    private readonly Queue<Transform> _platforms = new Queue<Transform>();

    private Transform _startPlatform;
    private float _nextSpawnY;    // próxima posição Y para spawn/reciclagem
    private float _levelStartY;   // Y do tile inicial
    private float _goalY;         // Y do tile final (linha de chegada)

    private int _tilesSpawned;    // quantos "degraus" já foram usados acima do start (normais + final)
    private bool _finalSpawned;

    private void Start()
    {
        if (platformPrefab == null ||
            startPlatformPrefab == null ||
            endPlatformPrefab == null)
        {
            Debug.LogError("PlatformSpawner: algum prefab (normal/start/end) não foi atribuído.");
            enabled = false;
            return;
        }

        if (player == null)
        {
            Debug.LogError("PlatformSpawner: Player não atribuído.");
            enabled = false;
            return;
        }

        // Começa um degrau abaixo do player (como antes)
        _nextSpawnY = 0f;

        // ---------- TILE INICIAL (NÃO entra na fila) ----------
        Vector3 startPos = new Vector3(transform.position.x, _nextSpawnY, 0f);
        _startPlatform = Instantiate(startPlatformPrefab, startPos, Quaternion.identity, transform).transform;

        _levelStartY = startPos.y;   // início do progresso
        _nextSpawnY += platformHeight;

        _tilesSpawned = 0;           // ainda não contamos tiles acima do start

        // ---------- TILES NORMAIS INICIAIS ----------
        int initialToSpawn = Mathf.Min(initialPlatformCount, totalTilesToGoal - 1);
        // "-1" porque o último degrau será o tile final

        for (int i = 0; i < initialToSpawn; i++)
        {
            SpawnNormalPlatform();
        }

        // meta teórica (usada para o slider; o Y real do final será alinhado com isso)
        _goalY = _levelStartY + totalTilesToGoal * platformHeight;

        // Slider
        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;
            progressSlider.value = 0f;
        }
    }

    private void Update()
    {
        // Recicla/spawna enquanto precisar de chão à frente do player
        while (!_finalSpawned &&
               _nextSpawnY < player.position.y + spawnAheadDistance &&
               _tilesSpawned < totalTilesToGoal)
        {
            // Se o próximo degrau é o último → coloca o tile final
            if (_tilesSpawned + 1 >= totalTilesToGoal)
            {
                PlaceFinalTile();
            }
            else
            {
                ReuseOldestPlatform();
            }
        }

        UpdateProgress();
    }

    // Spawna um tile normal NOVO (só usado no início)
    private void SpawnNormalPlatform()
    {
        if (_tilesSpawned >= totalTilesToGoal - 1) return; // último é o final

        Vector3 spawnPos = new Vector3(transform.position.x, _nextSpawnY, 0f);

        GameObject platformGO = Instantiate(platformPrefab, spawnPos, Quaternion.identity, transform);
        _platforms.Enqueue(platformGO.transform);

        _nextSpawnY += platformHeight;
        _tilesSpawned++;
    }

    // Recicla um tile normal para a próxima posição
    private void ReuseOldestPlatform()
    {
        if (_platforms.Count == 0)
        {
            SpawnNormalPlatform();
            return;
        }

        Transform oldestPlatform = _platforms.Dequeue();

        Vector3 newPos = new Vector3(transform.position.x, _nextSpawnY, oldestPlatform.position.z);
        oldestPlatform.position = newPos;

        // Regenera obstáculo, se tiver o script no tile
        var obstacleSpawner = oldestPlatform.GetComponent<TileObstacleSpawner>();
        if (obstacleSpawner != null)
        {
            obstacleSpawner.SpawnObstacle();
        }

        _platforms.Enqueue(oldestPlatform);

        _nextSpawnY += platformHeight;
        _tilesSpawned++;
    }

    // Substitui um tile normal pelo tile final na posição da META
    private void PlaceFinalTile()
    {
        Transform baseTransform = null;

        if (_platforms.Count > 0)
        {
            baseTransform = _platforms.Dequeue();
        }

        Vector3 finalPos;

        if (baseTransform != null)
        {
            finalPos = new Vector3(transform.position.x, _nextSpawnY, baseTransform.position.z);
            Destroy(baseTransform.gameObject);
        }
        else
        {
            finalPos = new Vector3(transform.position.x, _nextSpawnY, 0f);
        }

        GameObject finalGO = Instantiate(endPlatformPrefab, finalPos, Quaternion.identity, transform);
        _platforms.Enqueue(finalGO.transform);

        _goalY = finalPos.y;         // garante que o slider usa o Y real do final
        _nextSpawnY += platformHeight;
        _tilesSpawned++;
        _finalSpawned = true;
    }

    private void UpdateProgress()
    {
        if (progressSlider == null) return;

        float t = Mathf.InverseLerp(_levelStartY, _goalY, player.position.y);
        t = Mathf.Clamp01(t);
        progressSlider.value = t;
    }

    public void SetPlatformHeight(float newHeight)
    {
        platformHeight = newHeight;
    }

    public float LevelStartY => _levelStartY;
    public float GoalY => _goalY;

}
