using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Drop slot for one phrase category on the Step 1 briefing board.
public class PhraseDropSlot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    [Header("Slot Configuration")]
    public PhraseSlotCategory targetCategory;
    [Range(0f, 1f)] public float stageWeight = 0.33f;
    public string slotTitle = "1. Greeting";

    [Header("UI Visual Components")]
    public Transform chipContainer;
    public TMP_Text slotHeaderLabel;
    public TMP_Text placeholderText;
    public Image slotBackground;
    public Outline slotOutline;

    [Header("Slot Colors")]
    public Color normalBgColor = new Color(0.08f, 0.12f, 0.18f, 0.85f);
    public Color normalBorderColor = new Color(0.20f, 0.30f, 0.45f, 0.70f);
    public Color occupiedBorderColor = new Color(0.22f, 0.74f, 0.97f, 0.95f);
    public Color rejectColor = new Color(0.95f, 0.25f, 0.25f, 0.95f);

    [HideInInspector] public DraggablePhraseChip currentSlottedChip = null;

    public bool IsOccupied => currentSlottedChip != null && currentSlottedChip.tokenData != null;

    public event Action<PhraseDropSlot, DraggablePhraseChip> OnChipSlotted;
    public event Action<PhraseDropSlot> OnChipRemoved;

    private void Start()
    {
        UpdateVisualState();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (PhraseDecisionMatrix.Instance != null && PhraseDecisionMatrix.Instance.IsEvaluationLocked) return;

        GameObject droppedObj = eventData.pointerDrag;
        if (droppedObj == null) return;

        DraggablePhraseChip chip = droppedObj.GetComponent<DraggablePhraseChip>();
        if (chip == null || chip.tokenData == null) return;

        // 1. Category Validation: Ensure chip matches slot category
        if (chip.tokenData.category != targetCategory)
        {
            Debug.Log($"[PhraseDropSlot] Category mismatch: Slot '{slotTitle}' requires {targetCategory}, chip was {chip.tokenData.category}.");
            FlashRejection();
            chip.NotifyDroppedSuccessfully();
            chip.ReturnToPool();
            return;
        }

        // 2. Accept and Slot Chip
        AcceptChip(chip);
    }

    public bool AcceptChip(DraggablePhraseChip newChip)
    {
        if (newChip == null || newChip.tokenData == null) return false;

        if (newChip.tokenData.category != targetCategory)
        {
            FlashRejection();
            return false;
        }

        // If slot is already occupied, return old chip to its home bank
        if (currentSlottedChip != null && currentSlottedChip != newChip)
        {
            currentSlottedChip.ReturnToPool();
        }

        // If new chip was in another slot, clear that slot
        if (newChip.currentSlot != null && newChip.currentSlot != this)
        {
            newChip.currentSlot.currentSlottedChip = null;
            newChip.currentSlot.UpdateVisualState();
        }

        currentSlottedChip = newChip;
        newChip.NotifyDroppedSuccessfully();
        newChip.SnapIntoSlot(this);

        UpdateVisualState();
        OnChipSlotted?.Invoke(this, newChip);
        return true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (PhraseDecisionMatrix.Instance != null && PhraseDecisionMatrix.Instance.IsEvaluationLocked) return;

        if (currentSlottedChip != null)
        {
            currentSlottedChip.ReturnToPool();
            if (PhraseDecisionMatrix.Instance != null)
            {
                PhraseDecisionMatrix.Instance.UpdateLivePreview();
            }
        }
    }

    public void ClearSlot()
    {
        var prevChip = currentSlottedChip;
        currentSlottedChip = null;
        if (prevChip != null && prevChip.currentSlot == this)
        {
            prevChip.currentSlot = null;
            prevChip.ReturnToPool();
        }
        UpdateVisualState();
        OnChipRemoved?.Invoke(this);
    }

    public void UpdateVisualState()
    {
        if (placeholderText != null)
        {
            placeholderText.gameObject.SetActive(!IsOccupied);
        }

        if (slotBackground != null)
        {
            slotBackground.color = normalBgColor;
        }

        if (slotOutline != null)
        {
            slotOutline.effectColor = IsOccupied ? occupiedBorderColor : normalBorderColor;
            slotOutline.effectDistance = IsOccupied ? new Vector2(1.8f, -1.8f) : new Vector2(1f, -1f);
        }
    }

    private void FlashRejection()
    {
        if (slotOutline != null)
        {
            slotOutline.effectColor = rejectColor;
            CancelInvoke(nameof(ResetBorderColor));
            Invoke(nameof(ResetBorderColor), 0.65f);
        }
    }

    private void ResetBorderColor()
    {
        UpdateVisualState();
    }
}
