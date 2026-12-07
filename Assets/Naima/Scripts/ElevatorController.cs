using UnityEngine;

/// <summary>
/// Moves the elevator platform vertically between BottomPoint and TopPoint.
/// The lever requests a trip; this component decides whether it is allowed.
/// Put this script on ElevatorPlatform.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class ElevatorController : MonoBehaviour
{
    [Header("Movement points")]
    [SerializeField] private Transform bottomPoint;
    [SerializeField] private Transform topPoint;
    [SerializeField] private float speed = 2f;

    private Rigidbody2D platformBody;
    private bool hasPower;
    private bool isMoving;
    private bool targetIsTop;

    public bool HasPower => hasPower;
    public bool IsMoving => isMoving;

    private void Awake()
    {
        platformBody = GetComponent<Rigidbody2D>();
        platformBody.bodyType = RigidbodyType2D.Kinematic;
        platformBody.gravityScale = 0f;
    }

    private void Start()
    {
        if (bottomPoint != null)
            platformBody.position = bottomPoint.position;

        targetIsTop = false;
    }

    public void SetPower(bool powered)
    {
        hasPower = powered;

        // Proposed rule from the task: stop immediately if power disappears.
        // The previous target is kept; restoring power does not auto-start a trip.
        if (!hasPower)
            isMoving = false;
    }

    public bool RequestTravel()
    {
        if (!hasPower || isMoving || bottomPoint == null || topPoint == null)
            return false;

        float bottomDistance = Vector2.Distance(platformBody.position, bottomPoint.position);
        float topDistance = Vector2.Distance(platformBody.position, topPoint.position);

        // At the bottom go up; at the top go down. If stopped between floors,
        // keep the previously selected destination.
        if (bottomDistance < 0.08f)
            targetIsTop = true;
        else if (topDistance < 0.08f)
            targetIsTop = false;

        isMoving = true;
        return true;
    }

    private void FixedUpdate()
    {
        if (!isMoving || !hasPower)
            return;

        Vector2 target = targetIsTop ? (Vector2)topPoint.position : (Vector2)bottomPoint.position;
        Vector2 nextPosition = Vector2.MoveTowards(
            platformBody.position,
            target,
            Mathf.Max(0.01f, speed) * Time.fixedDeltaTime
        );

        platformBody.MovePosition(nextPosition);

        if (Vector2.Distance(nextPosition, target) < 0.01f)
        {
            platformBody.MovePosition(target);
            isMoving = false;
        }
    }

    private void OnValidate()
    {
        if (speed < 0.01f)
            speed = 0.01f;
    }
}
