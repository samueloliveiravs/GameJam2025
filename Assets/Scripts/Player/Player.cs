using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionAsset inputAsset;
    private InputAction moveAction;

    [Header("Configuração das Lanes")]
    [SerializeField] private float laneOffset = 2.5f;
    [SerializeField] private float laneChangeSpeed = 10f;

    private int currentLane = 0;
    private Vector3 targetPosition;

    private int lastDir = 0;

    private void OnEnable()
    {
        moveAction = inputAsset.FindActionMap("Player").FindAction("Move");

        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Start()
    {
        targetPosition = transform.position;
    }

    private void Update()
    {
        HandleLaneInput();
        MoveToLane();
    }

    private void HandleLaneInput()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();

        int dir = 0;
        if (move.x > 0.5f) dir = 1;
        else if (move.x < -0.5f) dir = -1;

        // evita trocar lane várias vezes enquanto segura o botão
        if (dir != 0 && dir != lastDir)
        {
            ChangeLane(dir);
        }

        lastDir = dir;
    }

    private void ChangeLane(int direction)
    {
        currentLane += direction;
        currentLane = Mathf.Clamp(currentLane, -1, 1);
        float newX;

        if (currentLane == 0)
        {
            newX = 0;
        }
        else
        {
            newX = currentLane * laneOffset;
        }

        targetPosition = new Vector3(newX, transform.position.y, transform.position.z);
    }

    private void MoveToLane()
    {
        Vector3 newPos = new Vector3(targetPosition.x, transform.position.y, transform.position.z);

        transform.position = Vector3.Lerp(
            transform.position,
            newPos,
            laneChangeSpeed * Time.deltaTime
        );
    }
}
