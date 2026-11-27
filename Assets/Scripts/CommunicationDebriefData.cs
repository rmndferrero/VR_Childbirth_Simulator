using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueDecisionEntry
{
    public PhraseSlotCategory category;
    public string slotLabel;
    public string promptQuestion;
    public string selectedPhrase;
    public float selectedScore;
    public bool isSuboptimalOrWrong;
    public string whyWrongNote;
    public string recommendedPhrase;
    public string clinicalRationale;
}

// Stores the Step 1 communication scores and debrief text until the Step 8 summary screen.
[System.Serializable]
public class CommunicationDebriefData
{
    public float professionalismPercent;
    public float empathyPercent;
    public float clarityPercent;
    public float compositeScore;
    public int dialogueDeduction;

    public string tierRating = "Optimal";
    public string archetypeTitle = "Exemplary Clinical Communication";
    public string personalizedInstructorDebrief = "";
    public List<string> specificTokenCritiques = new List<string>();
    public List<DialogueDecisionEntry> decisionEntries = new List<DialogueDecisionEntry>();

    public static CommunicationDebriefData CreateFromEvaluation(
        float pScore, float eScore, float cScore, float composite,
        DialoguePhraseTokenSO introToken, DialoguePhraseTokenSO idToken, DialoguePhraseTokenSO explainToken,
        IEnumerable<DialoguePhraseTokenSO> availableTokens = null, int deductionApplied = 0)
    {
        var data = new CommunicationDebriefData
        {
            professionalismPercent = Mathf.Clamp(pScore, 0f, 100f),
            empathyPercent = Mathf.Clamp(eScore, 0f, 100f),
            clarityPercent = Mathf.Clamp(cScore, 0f, 100f),
            compositeScore = Mathf.Clamp(composite, 0f, 100f),
            dialogueDeduction = Mathf.Max(0, deductionApplied)
        };

        // Collect specific token critiques
        if (introToken != null && !string.IsNullOrEmpty(introToken.clinicalCritiqueNote))
            data.specificTokenCritiques.Add($"Introduction: {introToken.clinicalCritiqueNote}");
        if (idToken != null && !string.IsNullOrEmpty(idToken.clinicalCritiqueNote))
            data.specificTokenCritiques.Add($"Patient ID: {idToken.clinicalCritiqueNote}");
        if (explainToken != null && !string.IsNullOrEmpty(explainToken.clinicalCritiqueNote))
            data.specificTokenCritiques.Add($"Explanation: {explainToken.clinicalCritiqueNote}");

        data.decisionEntries.Add(BuildDecisionEntry(
            PhraseSlotCategory.Introduction,
            "1. Nurse Introduction",
            "How did you introduce yourself and establish your role?",
            introToken,
            FindBestToken(availableTokens, PhraseSlotCategory.Introduction),
            "Clear self-introduction establishes accountability, builds patient trust, and confirms who is performing care before touching the mother."));

        data.decisionEntries.Add(BuildDecisionEntry(
            PhraseSlotCategory.PatientIdentification,
            "2. Patient Identification",
            "How did you verify the mother's identity before treatment?",
            idToken,
            FindBestToken(availableTokens, PhraseSlotCategory.PatientIdentification),
            "Two-identifier verification prevents wrong-patient interventions and is a core Joint Commission / obstetrics safety check."));

        data.decisionEntries.Add(BuildDecisionEntry(
            PhraseSlotCategory.ProcedureExplanation,
            "3. Procedure & Sensory Explanation",
            "How did you explain perineal cleansing and expected sensations?",
            explainToken,
            FindBestToken(availableTokens, PhraseSlotCategory.ProcedureExplanation),
            "Explaining each step and expected sensations (warm water, antiseptic clean) reduces maternal anxiety and secures valid informed consent."));

        // Delegate archetype, tier label, and objective debrief directly to Tree 1 (single source of truth).
        var slotInputs = new List<CommunicationSlotInput>(data.decisionEntries.Count);
        for (int i = 0; i < data.decisionEntries.Count; i++)
        {
            var entry = data.decisionEntries[i];
            slotInputs.Add(new CommunicationSlotInput
            {
                slotIndex = i,
                slotLabel = entry.slotLabel,
                selectedPhrase = entry.selectedPhrase,
                isWeak = entry.isSuboptimalOrWrong
            });
        }

        var commFeedback = SummaryFeedbackEngine.EvaluateCommunication(
            data.professionalismPercent,
            data.empathyPercent,
            data.clarityPercent,
            data.compositeScore,
            slots: slotInputs);

        data.tierRating = commFeedback.levelLabel;
        data.archetypeTitle = commFeedback.archetypeTitle;
        data.personalizedInstructorDebrief = commFeedback.rationale;

        return data;
    }

    private static DialoguePhraseTokenSO FindBestToken(IEnumerable<DialoguePhraseTokenSO> tokens, PhraseSlotCategory category)
    {
        if (tokens == null) return null;
        DialoguePhraseTokenSO best = null;
        foreach (var t in tokens)
        {
            if (t == null || t.category != category) continue;
            if (best == null || t.RawScore > best.RawScore)
            {
                best = t;
            }
        }
        return best;
    }

    private static DialogueDecisionEntry BuildDecisionEntry(
        PhraseSlotCategory category,
        string slotLabel,
        string promptQuestion,
        DialoguePhraseTokenSO selected,
        DialoguePhraseTokenSO recommended,
        string fallbackRationale)
    {
        float selectedRaw = selected != null ? selected.RawScore : 0f;
        bool isWrong = selected == null || selectedRaw < 4.5f;
        string recText = recommended != null && !string.IsNullOrEmpty(recommended.fullPhraseText)
            ? recommended.fullPhraseText
            : (selected != null ? selected.fullPhraseText : "Provide a clear, empathetic clinical statement.");
        string rationale = recommended != null && !string.IsNullOrEmpty(recommended.clinicalCritiqueNote)
            ? recommended.clinicalCritiqueNote
            : fallbackRationale;

        return new DialogueDecisionEntry
        {
            category = category,
            slotLabel = slotLabel,
            promptQuestion = promptQuestion,
            selectedPhrase = selected != null ? selected.fullPhraseText : "No phrase selected",
            selectedScore = selectedRaw,
            isSuboptimalOrWrong = isWrong,
            whyWrongNote = selected != null && !string.IsNullOrEmpty(selected.clinicalCritiqueNote)
                ? selected.clinicalCritiqueNote
                : (isWrong ? "Lacks complete therapeutic clarity, empathy, or protocol specificity." : "Meets clinical communication standards."),
            recommendedPhrase = recText,
            clinicalRationale = rationale
        };
    }
}
