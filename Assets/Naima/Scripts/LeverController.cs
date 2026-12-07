using UnityEngine;

/// <summary>
/// Checks whether the player is near the lever and sends a travel request.
/// Put this script on the InteractionZone object, which has a Trigger Collider2D.
/// </summary>
public class LeverController : MonoBehaviour
{
    [Header("Connection")]
    [SerializeField] private ElevatorController elevator;

    [Header("Interaction")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    [Header("Visual")]
    [SerializeField] private Transform leverHandle;
    [SerializeField] private float idleAngle = -25f;
    [SerializeField] private float activatedAngle = 25f;

    private bool playerIsNearby;
    private bool handleActivated;

    private void Update()
    {
        if (!playerIsNearby || elevator == null || !Input.GetKeyDown(interactionKey))
            return;

        if (elevator.RequestTravel())
        {
            handleActivated = !handleActivated;
            UpdateHandle();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (HasPlayerTag(other))
            playerIsNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (HasPlayerTag(other))
            playerIsNearby = false;
    }

    private bool HasPlayerTag(Collider2D other)
    {
        return other.gameObject.tag == playerTag || other.transform.root.gameObject.tag == playerTag;
    }

    private void UpdateHandle()
    {
        if (leverHandle == null)
            return;

        float angle = handleActivated ? activatedAngle : idleAngle;
        leverHandle.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
