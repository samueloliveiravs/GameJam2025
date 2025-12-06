using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance == null)
            return;

        if (other.CompareTag("Player"))
        {
            GameManager.Instance.SetVictory();
            return;
        }

        if (other.CompareTag("Hare"))
        {
            GameManager.Instance.SetGameOver();
            return;
        }
    }
}
