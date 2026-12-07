using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Detects heavy boxes on the pressure plate and sends power state to the elevator.
/// Put this script on the PressurePlate object.
/// </summary>
public class PressurePlate : MonoBehaviour
{
    [Header("Connection")]
    [SerializeField] private ElevatorController elevator;

    [Header("Detection")]
    [SerializeField] private string heavyBoxTag = "HeavyBox";

    [Header("Indicator")]
    [SerializeField] private SpriteRenderer indicator;
    [SerializeField] private Color offColor = Color.red;
    [SerializeField] private Color onColor = Color.green;

    // One box may have several colliders. Store colliders per box to avoid
    // switching power off while another collider of the same box is still inside.
    private readonly Dictionary<GameObject, HashSet<Collider2D>> boxes = new();

    private bool HasPower => boxes.Count > 0;

    private void Start()
    {
        UpdateState();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject box = GetBoxObject(other);
        if (box == null || (other.gameObject.tag != heavyBoxTag && box.tag != heavyBoxTag))
            return;

        if (!boxes.ContainsKey(box))
            boxes.Add(box, new HashSet<Collider2D>());

        boxes[box].Add(other);
        UpdateState();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        GameObject box = GetBoxObject(other);
        if (box == null || !boxes.ContainsKey(box))
            return;

        boxes[box].Remove(other);

        if (boxes[box].Count == 0)
            boxes.Remove(box);

        UpdateState();
    }

    private GameObject GetBoxObject(Collider2D other)
    {
        if (other.attachedRigidbody != null)
            return other.attachedRigidbody.gameObject;

        return other.transform.root.gameObject;
    }

    private void UpdateState()
    {
        if (indicator != null)
            indicator.color = HasPower ? onColor : offColor;

        if (elevator != null)
            elevator.SetPower(HasPower);
    }
}
