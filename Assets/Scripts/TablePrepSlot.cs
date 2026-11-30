using UnityEngine;

// Single instrument placement slot on the draped Mayo stand (Table 2).
public class TablePrepSlot : MonoBehaviour
{
    [Header("Slot Identification")]
    [Tooltip("Slot index (1 to 6).")]
    public int slotNumber = 1;
    public string slotLabel = "Slot 1";

    [Header("Assigned Tool (Configure in Inspector)")]
    [Tooltip("Drag the ToolItem that belongs in this slot here.")]
    public ToolItem assignedTool;
    [Tooltip("Alternatively, specify the toolID string (e.g., 'Mayo_Scissors', 'Kelly_Clamp_1').")]
    public string assignedToolID;

    [Header("Snap Configuration")]
    public Transform snapTransform;
    [Tooltip("Optional dedicated child transform that can be freely moved and rotated in Scene View.")]
    public Transform customSnapPoint;
    public float snapRadius = 0.18f;
    public float proximityRadius = 0.25f;

    [Header("Manual Snap Orientation & Position Setup")]
    [Tooltip("Position offset relative to snapTransform.")]
    public Vector3 snapPositionOffset = Vector3.zero;
    [Tooltip("Euler rotation in degrees applied to the tool so it lies flat on the tray (e.g., 90, 0, 0 or 0, 90, 0).")]
    public Vector3 snapEulerAngles = Vector3.zero;
    [Tooltip("If true, uses snapEulerAngles as absolute world rotation; if false, combines with snapTransform rotation.")]
    public bool useAbsoluteSnapRotation = false;

    [Header("Visual Circle Plate Ghost (No Hint)")]
    public GameObject ghostPlateObject;
    public Material ghostMaterial;
    [Tooltip("Material used when player is hovering a tool over this slot.")]
    public Material activeCircleMat;
    [Tooltip("Material used when this slot is idle/waiting.")]
    public Material inactiveCircleMat;
    [Tooltip("Scale of the circular holographic plate (X/Z diameter, Y thickness).")]
    public Vector3 ghostPlateSize = new Vector3(0.09f, 0.002f, 0.09f);

    private MeshRenderer plateRenderer;
    private MaterialPropertyBlock hintPropBlock;
    private bool isHovered = false;
    private bool isShowingHint = false;

    public bool IsShowingHint => isShowingHint;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly Color HintGoldColor = new Color(1.0f, 0.82f, 0.16f, 0.94f);
    private static readonly Color HintAmberColor = new Color(1.0f, 0.58f, 0.08f, 0.74f);

    [Header("State")]
    public bool isFilled = false;
    public ToolItem currentPlacedTool = null;

    private void Awake()
    {
        if (snapTransform == null) snapTransform = transform;
        CreateGhostPlateIfNull();
    }

    private void Start()
    {
        if (assignedTool != null && string.IsNullOrEmpty(assignedToolID))
        {
            assignedToolID = assignedTool.toolID;
        }

        CreateGhostPlateIfNull();
        HideGhost();
    }

    public void SetHoverState(bool hovered, bool showCircle, bool isHintTarget = false)
    {
        isHovered = hovered;

        if (isFilled || !showCircle)
        {
            ClearHintVisuals();
            if (ghostPlateObject != null && ghostPlateObject.activeSelf)
                ghostPlateObject.SetActive(false);
            return;
        }

        if (ghostPlateObject != null && !ghostPlateObject.activeSelf)
            ghostPlateObject.SetActive(true);

        if (plateRenderer == null && ghostPlateObject != null)
        {
            plateRenderer = ghostPlateObject.GetComponent<MeshRenderer>();
        }

        if (isHintTarget && plateRenderer != null)
        {
            isShowingHint = true;
            if (activeCircleMat != null && plateRenderer.sharedMaterial != activeCircleMat)
            {
                plateRenderer.sharedMaterial = activeCircleMat;
            }

            float wave = 0.5f + 0.5f * Mathf.Sin(Time.time * 5.8f);
            Color gold = Color.Lerp(HintAmberColor, HintGoldColor, wave);

            if (hintPropBlock == null) hintPropBlock = new MaterialPropertyBlock();
            plateRenderer.GetPropertyBlock(hintPropBlock);
            hintPropBlock.SetColor(BaseColorId, gold);
            hintPropBlock.SetColor(ColorId, gold);
            hintPropBlock.SetColor(EmissionColorId, gold * Mathf.Lerp(0.8f, 1.5f, wave));
            plateRenderer.SetPropertyBlock(hintPropBlock);

            if (ghostPlateObject != null)
            {
                float scaleBoost = Mathf.Lerp(1.06f, 1.22f, wave);
                ghostPlateObject.transform.localScale = new Vector3(
                    ghostPlateSize.x * scaleBoost,
                    ghostPlateSize.y,
                    ghostPlateSize.z * scaleBoost);
            }
            return;
        }

        if (isShowingHint)
        {
            ClearHintVisuals();
        }

        if (plateRenderer != null)
        {
            if (hovered && activeCircleMat != null)
            {
                plateRenderer.sharedMaterial = activeCircleMat;
            }
            else if (!hovered && inactiveCircleMat != null)
            {
                plateRenderer.sharedMaterial = inactiveCircleMat;
            }
        }
    }

    private void ClearHintVisuals()
    {
        isShowingHint = false;
        if (plateRenderer != null)
        {
            plateRenderer.SetPropertyBlock(null);
        }
        if (ghostPlateObject != null)
        {
            ghostPlateObject.transform.localScale = ghostPlateSize;
        }
    }
    public Vector3 GetTargetSnapPosition()
    {
        if (customSnapPoint != null) return customSnapPoint.position;
        Transform root = snapTransform != null ? snapTransform : transform;
        return root.position + root.TransformDirection(snapPositionOffset);
    }

    public Quaternion GetTargetSnapRotation()
    {
        if (customSnapPoint != null) return customSnapPoint.rotation;
        if (useAbsoluteSnapRotation) return Quaternion.Euler(snapEulerAngles);
        Transform root = snapTransform != null ? snapTransform : transform;
        return root.rotation * Quaternion.Euler(snapEulerAngles);
    }

    [System.Serializable]
    public struct PerToolSnapReference
    {
        public string toolID;
        public Transform referenceTransform;
        public Vector3 positionOffset;
        public Vector3 eulerAngles;
        public bool useLocalRotation;
    }

    [Header("Per-Tool Snap References (Multi-Tool / Blind Slotting)")]
    [SerializeField] private System.Collections.Generic.List<PerToolSnapReference> perToolReferences = new System.Collections.Generic.List<PerToolSnapReference>();

    public System.Collections.Generic.IReadOnlyList<PerToolSnapReference> PerToolReferences => perToolReferences;

    public bool HasPerToolReference(string toolID)
    {
        if (perToolReferences == null || string.IsNullOrEmpty(toolID)) return false;
        string targetKey = CanonicalizeToolKey(toolID);
        for (int i = 0; i < perToolReferences.Count; i++)
        {
            if (CanonicalizeToolKey(perToolReferences[i].toolID) == targetKey) return true;
        }
        return false;
    }

    public void SetPerToolReference(string toolID, Vector3 positionOffset, Vector3 eulerAngles, bool useLocalRotation = true)
    {
        if (string.IsNullOrEmpty(toolID)) return;
        if (perToolReferences == null)
        {
            perToolReferences = new System.Collections.Generic.List<PerToolSnapReference>();
        }

        string targetKey = CanonicalizeToolKey(toolID);
        PerToolSnapReference entry = new PerToolSnapReference
        {
            toolID = toolID,
            referenceTransform = null,
            positionOffset = positionOffset,
            eulerAngles = eulerAngles,
            useLocalRotation = useLocalRotation
        };

        for (int i = 0; i < perToolReferences.Count; i++)
        {
            if (CanonicalizeToolKey(perToolReferences[i].toolID) == targetKey)
            {
                perToolReferences[i] = entry;
                return;
            }
        }

        perToolReferences.Add(entry);
    }

    /// <summary>
    /// Resolves the target world position and rotation for the supplied instrument:
    /// 1) Explicit perToolReferences entry, 2) User-placed duplicate child inside this slot,
    /// 3) Cross-slot home pose fallback for assigned instruments without a local duplicate,
    /// 4) Slot/tray-flat fallback.
    /// </summary>
    public void GetTargetSnapPose(ToolItem tool, out Vector3 snapPos, out Quaternion snapRot)
    {
        GetTargetSnapPoseInternal(tool, out snapPos, out snapRot, true);
    }

    private void GetTargetSnapPoseInternal(ToolItem tool, out Vector3 snapPos, out Quaternion snapRot, bool allowCrossSlotLookup)
    {
        if (tool != null && perToolReferences != null)
        {
            for (int i = 0; i < perToolReferences.Count; i++)
            {
                PerToolSnapReference entry = perToolReferences[i];
                if (!DoesToolMatchIdentifier(tool, entry.toolID)) continue;

                if (entry.referenceTransform != null)
                {
                    snapPos = entry.referenceTransform.position;
                    snapRot = entry.referenceTransform.rotation;
                    return;
                }

                Transform refRoot = snapTransform != null ? snapTransform : transform;
                snapPos = refRoot.position + refRoot.TransformDirection(entry.positionOffset);
                snapRot = entry.useLocalRotation
                    ? refRoot.rotation * Quaternion.Euler(entry.eulerAngles)
                    : Quaternion.Euler(entry.eulerAngles);
                return;
            }
        }

        Transform childRef = FindReferenceChildForTool(tool);
        if (childRef != null)
        {
            snapPos = childRef.position;
            snapRot = childRef.rotation;
            return;
        }

        if (allowCrossSlotLookup && tool != null)
        {
            TablePrepSlot homeSlot = FindHomeSlotForTool(tool);
            if (homeSlot != null && homeSlot != this)
            {
                homeSlot.GetTargetSnapPoseInternal(tool, out Vector3 homePos, out Quaternion homeRot, false);
                Transform homeRoot = homeSlot.snapTransform != null ? homeSlot.snapTransform : homeSlot.transform;
                Transform destRoot = snapTransform != null ? snapTransform : transform;
                Quaternion homeRotInv = Quaternion.Inverse(homeRoot.rotation);
                Vector3 relOffset = homeRotInv * (homePos - homeRoot.position);
                Quaternion relRot = homeRotInv * homeRot;
                snapPos = destRoot.position + destRoot.rotation * relOffset;
                snapRot = destRoot.rotation * relRot;
                return;
            }
        }

        if (tool == null || DoesToolMatchSlotAssignment(tool))
        {
            snapPos = GetTargetSnapPosition();
            snapRot = GetTargetSnapRotation();
            return;
        }

        Transform fallbackRoot = snapTransform != null ? snapTransform : transform;
        snapPos = fallbackRoot.position;
        snapRot = fallbackRoot.rotation;
    }

    private Transform FindReferenceChildForTool(ToolItem tool)
    {
        if (tool == null) return null;

        string targetKey = CanonicalizeToolKey(tool.toolID);
        string fallbackNameKey = CanonicalizeToolKey(tool.gameObject.name);
        if (string.IsNullOrEmpty(targetKey) && string.IsNullOrEmpty(fallbackNameKey)) return null;

        Transform bestMatch = null;
        Transform[] descendants = GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < descendants.Length; i++)
        {
            Transform child = descendants[i];
            if (child == null || child == transform || child == customSnapPoint) continue;
            if (ghostPlateObject != null && (child == ghostPlateObject.transform || child.IsChildOf(ghostPlateObject.transform))) continue;
            if (child == tool.transform || child.IsChildOf(tool.transform)) continue;
            if (child.parent != transform && child.parent != snapTransform) continue;

            bool matched = false;
            ToolItem childTool = child.GetComponent<ToolItem>();
            if (childTool != null && DoesToolMatchIdentifier(tool, childTool.toolID))
            {
                matched = true;
            }
            else
            {
                string childKey = CanonicalizeToolKey(child.name);
                if (!string.IsNullOrEmpty(childKey) && (childKey == targetKey || childKey == fallbackNameKey))
                {
                    matched = true;
                }
            }

            if (!matched) continue;

            // Prefer inactive user-placed duplicate references (m_IsActive: 0).
            if (!child.gameObject.activeSelf) return child;
            if (bestMatch == null) bestMatch = child;
        }

        return bestMatch;
    }

    private static TablePrepSlot FindHomeSlotForTool(ToolItem tool)
    {
        if (tool == null) return null;
        TablePrepSlot[] allSlots = FindObjectsByType<TablePrepSlot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < allSlots.Length; i++)
        {
            TablePrepSlot candidate = allSlots[i];
            if (candidate != null && candidate.CanAccept(tool))
            {
                return candidate;
            }
        }
        return null;
    }

    private bool DoesToolMatchSlotAssignment(ToolItem tool)
    {
        if (tool == null) return false;
        if (assignedTool != null && tool == assignedTool) return true;
        return DoesToolMatchIdentifier(tool, assignedToolID);
    }

    private static bool DoesToolMatchIdentifier(ToolItem tool, string identifier)
    {
        if (tool == null || string.IsNullOrEmpty(identifier)) return false;
        string expectedKey = CanonicalizeToolKey(identifier);
        if (string.IsNullOrEmpty(expectedKey)) return false;

        string toolIdKey = CanonicalizeToolKey(tool.toolID);
        if (!string.IsNullOrEmpty(toolIdKey) && toolIdKey == expectedKey) return true;

        string toolNameKey = CanonicalizeToolKey(tool.gameObject.name);
        return !string.IsNullOrEmpty(toolNameKey) && toolNameKey == expectedKey;
    }

    /// <summary>
    /// Maps slot identifiers and user-duplicated reference names (e.g. "gauze (1)", "KidneyBasin_01")
    /// to canonical instrument keys without false matches across distinct forceps/scissors.
    /// </summary>
    public static string CanonicalizeToolKey(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;

        string trimmed = raw.Trim();
        int openParen = trimmed.LastIndexOf('(');
        if (openParen > 0 && trimmed.EndsWith(")"))
        {
            string inner = trimmed.Substring(openParen + 1, trimmed.Length - openParen - 2).Trim();
            if (int.TryParse(inner, out _))
            {
                trimmed = trimmed.Substring(0, openParen).Trim();
            }
        }

        string compact = trimmed.ToLowerInvariant().Replace("_", "").Replace("-", "").Replace(" ", "");
        switch (compact)
        {
            case "forceps":
            case "arteryforcep":
            case "arteryforceps":
                return "artery_forceps";
            case "umbiclamp":
            case "umbiclamp01":
                return "umbi_clamp";
            case "scissor":
            case "scissors":
            case "spongeforcep":
            case "spongeforceps":
                return "sponge_forceps";
            case "kidneybasin":
            case "kidneybasin01":
                return "kidney_basin";
            case "straightcatheter":
                return "straight_catheter";
            case "gauze":
            case "gauzepack":
                return "gauze_pack";
            case "scalpel":
            case "scalpel01":
                return "scalpel";
            case "curette":
            case "curette01":
                return "curette";
            case "tongs":
            case "thumbforcep":
            case "thumbforceps":
                return "thumb_forceps";
            case "bandagescissor":
            case "bandagescissors":
            case "bandagescissors01":
                return "bandage_scissors";
            default:
                return compact;
        }
    }

    public void CreateGhostPlateIfNull()
    {
        if (ghostPlateObject != null) return;

        Transform root = snapTransform != null ? snapTransform : transform;
        Transform existing = root.Find($"Slot_{slotNumber}_GhostPlate");
        if (existing != null)
        {
            ghostPlateObject = existing.gameObject;
            return;
        }

        LoadGhostMaterialIfNull();

        // Check if there was an old box ghost and clean it up
        Transform oldBox = root.Find($"Slot_{slotNumber}_GhostBox");
        if (oldBox != null)
        {
            if (Application.isPlaying) Destroy(oldBox.gameObject);
            else DestroyImmediate(oldBox.gameObject);
        }

        // Create a flat circular disc / plate (Cylinder primitive with flat thickness)
        ghostPlateObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ghostPlateObject.name = $"Slot_{slotNumber}_GhostPlate";
        ghostPlateObject.transform.SetParent(root, false);
        ghostPlateObject.transform.localPosition = Vector3.zero;
        ghostPlateObject.transform.localRotation = Quaternion.identity;
        ghostPlateObject.transform.localScale = ghostPlateSize;

        // Remove collider so it does not block VR physics / raycasts
        var col = ghostPlateObject.GetComponent<Collider>();
        if (col != null)
        {
            if (Application.isPlaying) Destroy(col);
            else DestroyImmediate(col);
        }

        var mr = ghostPlateObject.GetComponent<MeshRenderer>();
        if (mr != null)
        {
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            if (ghostMaterial != null) mr.material = ghostMaterial;
        }

        ghostPlateObject.SetActive(false);
    }

    private void LoadGhostMaterialIfNull()
    {
#if UNITY_EDITOR
        if (inactiveCircleMat == null)
            inactiveCircleMat = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Zone_Guide_Blue_Inactive_Mat.mat");
        if (activeCircleMat == null)
            activeCircleMat = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Zone_Guide_Blue_Active_Mat.mat");
        if (ghostMaterial == null)
            ghostMaterial = inactiveCircleMat != null ? inactiveCircleMat : activeCircleMat;
#endif
    }

    public bool CanAccept(ToolItem tool)
    {
        if (tool == null) return false;
        if (tool.GetComponent<TwoHandedLinenCloth>() != null) return false;
        if (assignedTool != null) return tool == assignedTool;

        if (!string.IsNullOrEmpty(assignedToolID))
        {
            return string.Equals(assignedToolID.Trim(), (tool.toolID ?? string.Empty).Trim(), System.StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public void ShowGhost()
    {
        if (!isFilled && ghostPlateObject != null)
        {
            ghostPlateObject.SetActive(true);
        }
    }

    public void HideGhost()
    {
        ClearHintVisuals();
        if (ghostPlateObject != null)
        {
            ghostPlateObject.SetActive(false);
        }
    }

    public void SnapCorrectTool(ToolItem tool)
    {
        if (tool == null) return;

        isFilled = true;
        currentPlacedTool = tool;
        HideGhost();

        GetTargetSnapPose(tool, out Vector3 snapPos, out Quaternion snapRot);

        tool.RestoreColors();
        tool.transform.position = snapPos;
        tool.transform.rotation = snapRot;
        tool.transform.localScale = tool.HomeScale;

        tool.MarkCorrect(snapPos, snapRot);

        Debug.Log($"[TablePrepSlot] Slot {slotNumber} ({slotLabel}) successfully locked correct tool: {tool.toolID}");
    }

    public void RejectWrongTool(ToolItem tool)
    {
        if (tool == null) return;

        Debug.Log($"[TablePrepSlot] Slot {slotNumber} rejected placement of '{tool.toolID}' (undraped or invalid).");
        tool.HandleWrongPlacement(null, 1.0f);
    }

    public void ClearSlot()
    {
        isFilled = false;
        currentPlacedTool = null;
        isHovered = false;
        ClearHintVisuals();
        if (plateRenderer != null && inactiveCircleMat != null)
            plateRenderer.sharedMaterial = inactiveCircleMat;
        ShowGhost();
    }

#if UNITY_EDITOR
    [ContextMenu("Capture Assigned Tool Transform As Snap Settings")]
    public void CaptureAssignedToolTransform()
    {
        if (assignedTool == null)
        {
            Debug.LogWarning($"[TablePrepSlot] Slot {slotNumber}: Please assign a ToolItem to capture its transform.");
            return;
        }

        Transform root = snapTransform != null ? snapTransform : transform;
        snapPositionOffset = root.InverseTransformPoint(assignedTool.transform.position);
        snapEulerAngles = (Quaternion.Inverse(root.rotation) * assignedTool.transform.rotation).eulerAngles;
        useAbsoluteSnapRotation = false;

        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"[TablePrepSlot] Slot {slotNumber}: Successfully captured {assignedTool.name}'s transform as snap settings! (Offset: {snapPositionOffset}, Angles: {snapEulerAngles})");
    }

    [ContextMenu("Preview Snap Position (Snap Tool in Editor)")]
    public void PreviewSnapToolInEditor()
    {
        if (assignedTool == null) return;

        UnityEditor.Undo.RecordObject(assignedTool.transform, $"Preview Snap for Slot {slotNumber}");
        assignedTool.transform.position = GetTargetSnapPosition();
        assignedTool.transform.rotation = GetTargetSnapRotation();
        assignedTool.transform.localScale = assignedTool.HomeScale;
        UnityEditor.EditorUtility.SetDirty(assignedTool.gameObject);
        Debug.Log($"[TablePrepSlot] Slot {slotNumber}: Placed {assignedTool.name} at snap position for visual preview.");
    }

    [ContextMenu("Create SnapPoint Child")]
    public void CreateSnapPointChild()
    {
        if (customSnapPoint != null) return;

        GameObject sp = new GameObject($"Slot_{slotNumber}_SnapPoint");
        sp.transform.SetParent(transform, false);
        sp.transform.localPosition = snapPositionOffset;
        sp.transform.localRotation = Quaternion.Euler(snapEulerAngles);
        customSnapPoint = sp.transform;

        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"[TablePrepSlot] Created SnapPoint child for Slot {slotNumber}. You can now move and rotate it freely with Scene gizmos.");
    }
#endif

    private void OnDrawGizmos()
    {
        Vector3 pos = snapTransform != null ? snapTransform.position : transform.position;
        Gizmos.color = isFilled ? new Color(0.2f, 1f, 0.4f, 0.6f) : new Color(0.15f, 0.85f, 1f, 0.7f);
        Gizmos.DrawWireSphere(pos, ghostPlateSize.x * 0.5f);

        Vector3 snapPos = GetTargetSnapPosition();
        Quaternion snapRot = GetTargetSnapRotation();

        // Draw coordinate axes showing tool orientation
        Gizmos.color = Color.red;
        Gizmos.DrawRay(snapPos, snapRot * Vector3.right * 0.05f);
        Gizmos.color = Color.green;
        Gizmos.DrawRay(snapPos, snapRot * Vector3.up * 0.05f);
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(snapPos, snapRot * Vector3.forward * 0.08f);

#if UNITY_EDITOR
        string label = $"[Slot {slotNumber}] {(assignedTool != null ? assignedTool.name : (string.IsNullOrEmpty(assignedToolID) ? "Unassigned" : assignedToolID))}";
        UnityEditor.Handles.Label(pos + Vector3.up * 0.04f, label);
#endif
    }
}
