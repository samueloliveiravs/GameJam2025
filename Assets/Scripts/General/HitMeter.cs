using UnityEngine;
using UnityEngine.UI;

public class HitMeter : MonoBehaviour
{
    public static HitMeter Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private Slider playerProgressSlider;  
    [SerializeField] private Slider enemySlider;          

    [Header("Avanço ao levar hit")]
    [Tooltip("Avanço mínimo (fração do percurso). Ex: 0.10 = 10%")]
    [SerializeField] private float minExtraOnHit = 0.10f;

    [Tooltip("Avanço máximo (fração do percurso). Ex: 0.15 = 15%")]
    [SerializeField] private float maxExtraOnHit = 0.15f;

    [Header("Animação")]
    [SerializeField] private float fillSpeed = 4f; 

    private float _enemyProgress;        // [0..1] real
    private float _enemyDisplayProgress; // [0..1] que o slider mostra (animado)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        // 👇 Inimigo já começa com 30% de progresso
        _enemyProgress = 0.3f;
        _enemyDisplayProgress = _enemyProgress;

        if (enemySlider != null)
        {
            enemySlider.minValue = 0f;
            enemySlider.maxValue = 1f;
            enemySlider.value = _enemyDisplayProgress;
        }
        else
        {
            Debug.LogWarning("EnemyProgressBar: enemySlider não atribuído.");
        }

        if (playerProgressSlider == null)
        {
            Debug.LogWarning("EnemyProgressBar: playerProgressSlider não atribuído.");
        }
    }

    private void Update()
    {
        // anima o slider do inimigo
        if (enemySlider != null)
        {
            if (Mathf.Abs(enemySlider.value - _enemyDisplayProgress) > 0.001f)
            {
                enemySlider.value = Mathf.Lerp(
                    enemySlider.value,
                    _enemyDisplayProgress,
                    Time.unscaledDeltaTime * fillSpeed
                );
            }
            else
            {
                enemySlider.value = _enemyDisplayProgress;
            }
        }
    }

    public void AdvanceEnemyFromHit()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState != GameState.Playing)
            return;

        if (playerProgressSlider == null)
        {
            Debug.LogWarning("EnemyProgressBar: playerProgressSlider é null, não dá pra calcular avanço.");
            return;
        }

        float playerProgress = Mathf.Clamp01(playerProgressSlider.value);
        float extra = Random.Range(minExtraOnHit, maxExtraOnHit);

        if (_enemyProgress >= playerProgress)
        {
            float target = Mathf.Clamp01(_enemyProgress + extra);
            _enemyProgress = target;
        }
        else
        {
            float baseProgress = playerProgress;

            float targetProgress = Mathf.Clamp01(baseProgress + extra);

            _enemyProgress = Mathf.Max(_enemyProgress, targetProgress);
        }

        _enemyDisplayProgress = _enemyProgress;
    }

    public void ResetEnemy()
    {
        _enemyProgress = 0.3f;     
        _enemyDisplayProgress = _enemyProgress;
        if (enemySlider != null)
            enemySlider.value = _enemyDisplayProgress;
    }

    public float CurrentEnemyProgress01 => _enemyProgress;
}
