using UnityEngine;
using UnityEngine.InputSystem; // novo Input System

public class PauseInput : MonoBehaviour
{
    [Header("Input System")]
    [Tooltip("Arrasta aqui a action 'Pause' do seu Input Actions.")]
    [SerializeField] private InputActionReference pauseAction;

   private void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.performed += OnPausePerformed;
            pauseAction.action.Enable();
        }
        else
        {
            Debug.LogWarning("PauseInput: pauseAction não atribuída.");
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.performed -= OnPausePerformed;
            pauseAction.action.Disable();
        }
    }

    private void OnPausePerformed(InputAction.CallbackContext ctx)
    {
        if (GameManager.Instance == null) return;

        var state = GameManager.Instance.CurrentState;

        if (state == GameState.Playing)
        {
            GameManager.Instance.PauseGame();
        }
        else if (state == GameState.Paused)
        {
            GameManager.Instance.ResumeGame();
        }
    }
}