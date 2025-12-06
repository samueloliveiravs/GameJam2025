using UnityEngine;

public class ObstacleHit : MonoBehaviour
{
    [Tooltip("Se true, o obstáculo é destruído após o player encostar.")]
    [SerializeField] private bool destroyOnHit = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (HitMeter.Instance != null)
        {
            HitMeter.Instance.AdvanceEnemyFromHit();
        }

        if (destroyOnHit)
        {
            Destroy(gameObject);
        }
    }
}
