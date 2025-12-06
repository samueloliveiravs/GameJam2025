using UnityEngine;

public class HareRun : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private HitMeter enemyProgressBar;
    [SerializeField] private PlatformSpawner platformSpawner;
    [SerializeField] private Transform player;

    [Header("Posicionamento na pista")]
    [SerializeField] private bool lockToPlayerX = true;
    [SerializeField] private float xOffsetFromPlayer = 1.5f;
    [SerializeField] private float fixedX = 0f;

    [Header("Animação do movimento")]
    [SerializeField] private float moveLerpSpeed = 4f;

    private float _currentT; 
    private bool _hareFinished;

    private void Start()
    {
        if (enemyProgressBar == null)
        {
            Debug.LogError("HareRun: HitMeter (enemyProgressBar) não atribuído.");
            enabled = false;
            return;
        }

        if (platformSpawner == null)
        {
            Debug.LogError("HareRun: PlatformSpawner não atribuído.");
            enabled = false;
            return;
        }

        if (player == null)
        {
            Debug.LogError("HareRun: Player não atribuído.");
            enabled = false;
            return;
        }

        float startY = platformSpawner.LevelStartY;
        float goalY  = platformSpawner.GoalY;

        if (Mathf.Approximately(startY, goalY))
            return;

        // lebre começa alinhada ao player na largada
        float playerT = Mathf.InverseLerp(startY, goalY, player.position.y);
        _currentT = Mathf.Clamp01(playerT);

        ApplyPosition(_currentT);
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            (GameManager.Instance.CurrentState == GameState.GameOver ||
             GameManager.Instance.CurrentState == GameState.Victory))
            return;

        float startY = platformSpawner.LevelStartY;
        float goalY  = platformSpawner.GoalY;

        if (Mathf.Approximately(startY, goalY))
            return;

        float targetT = Mathf.Clamp01(enemyProgressBar.CurrentEnemyProgress01);

        _currentT = Mathf.Lerp(
            _currentT,
            targetT,
            Time.deltaTime * moveLerpSpeed
        );

        ApplyPosition(_currentT);

        if (!_hareFinished &&
            GameManager.Instance != null &&
            GameManager.Instance.CurrentState == GameState.Playing &&
            _currentT >= 0.999f)
        {
            _hareFinished = true;
            GameManager.Instance.SetGameOver();
        }
    }

    private void ApplyPosition(float t)
    {
        float startY = platformSpawner.LevelStartY;
        float goalY  = platformSpawner.GoalY;

        float enemyY = Mathf.Lerp(startY, goalY, t);

        float enemyX;
        if (lockToPlayerX && player != null)
        {
            enemyX = player.position.x + xOffsetFromPlayer;
        }
        else
        {
            enemyX = fixedX;
        }

        Vector3 pos = transform.position;
        pos.x = enemyX;
        pos.y = enemyY;
        transform.position = pos;
    }
}
