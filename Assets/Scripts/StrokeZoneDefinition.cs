using UnityEngine;

// Data asset defining one perineal stroke zone's label, order index, and direction parameters.
[CreateAssetMenu(menuName = "PeriCare/Stroke Zone Definition")]
public class StrokeZoneDefinition : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Anatomical zone name shown in logs and UI, e.g. 'Right Labia Majora'.")]
    public string zoneName;

    [Tooltip("Zero-based index in the clean-to-dirty sequence.")]
    public int expectedOrderIndex;

    [Header("Stroke Shape")]
    [Tooltip("Expected wipe direction in local space, e.g. (0, -1, 0) for top-to-bottom.")]
    public Vector3 idealDirectionLocal = Vector3.down;

    [Tooltip("Maximum angular deviation (degrees) allowed from the ideal wipe direction.")]
    public float directionToleranceDegrees = 35f;

    [Tooltip("Maximum backward movement (meters) tolerated to absorb hand jitter.")]
    public float maxBacktrackDistance = 0.004f;
}