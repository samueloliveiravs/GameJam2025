using System.Collections;
using UnityEngine;
using TMPro; // precisa ter TMP no projeto

public class RaceCountdown : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private float countdownTime = 3f; // em segundos (3 -> 3,2,1)

    [Header("Scripts que só ligam quando a corrida começa")]
    [SerializeField] private MonoBehaviour[] scriptsToEnableOnStart;

    [Header("Opções")]
    [Tooltip("Esconder o texto depois do 'GO!'")]
    [SerializeField] private bool hideTextAfterGo = true;

    private void Start()
    {
        // Desliga os scripts de movimento/controle
        foreach (var script in scriptsToEnableOnStart)
        {
            if (script != null)
                script.enabled = false;
        }

        // Pausa o jogo lógico (estado + timescale)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }
        else
        {
            Time.timeScale = 0f;
        }

        StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        float timeLeft = countdownTime;

        while (timeLeft > 0f)
        {
            int displayNumber = Mathf.CeilToInt(timeLeft);
            if (countdownText != null)
                countdownText.text = displayNumber.ToString();

            timeLeft -= Time.unscaledDeltaTime;
            yield return null;
        }

        if (countdownText != null)
            countdownText.text = "JÁ!";

        // Libera o jogo no GameManager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartRace();
        }
        else
        {
            Time.timeScale = 1f;
        }

        // Liga os scripts de movimento
        foreach (var script in scriptsToEnableOnStart)
        {
            if (script != null)
                script.enabled = true;
        }

        yield return new WaitForSecondsRealtime(0.6f);

        if (hideTextAfterGo && countdownText != null)
            countdownText.gameObject.SetActive(false);
    }
}
