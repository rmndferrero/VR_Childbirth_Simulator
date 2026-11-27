using System;
using System.Collections.Generic;
using System.Linq;

public enum CommunicationArchetype
{
    ExemplaryTherapeutic = 0,
    IncompleteConsentCritical = 1,
    ClinicallyDirectLowerEmpathy = 2,
    WarmIncompleteProtocolOrClarity = 3,
    AcceptableToneIncompletePrep = 4
}

[Serializable]
public class CommunicationSlotInput
{
    public int slotIndex;          // 0 = Introduction, 1 = Patient ID, 2 = Explanation
    public string slotLabel;
    public string selectedPhrase;
    public bool isWeak;
    public string focusTip;
}

[Serializable]
public class CommunicationFeedbackResult
{
    public CompetencyLevel level = CompetencyLevel.Optimal;
    public string levelLabel = "Optimal";
    public bool isCritical;
    public int overallSegments = 4;

    public CommunicationArchetype archetype = CommunicationArchetype.ExemplaryTherapeutic;
    public string ruleId = "CM-1";
    public string archetypeTitle = "Exemplary Therapeutic Communication";
    public string rationale = string.Empty;
    public string pillarCardSummary = string.Empty;

    public CriterionBarLevel professionalismLevel = CriterionBarLevel.Strong;
    public CriterionBarLevel empathyLevel = CriterionBarLevel.Strong;
    public CriterionBarLevel clarityLevel = CriterionBarLevel.Strong;

    public string professionalismLabel = "Strong";
    public string empathyLabel = "Strong";
    public string clarityLabel = "Strong";

    public List<string> nextRunFocusTips = new List<string>();
}

[Serializable]
public class PillarFeedbackCard
{
    public MatrixCriterion criterion;
    public string title;
    public bool isPrimary;
    public CompetencyLevel level = CompetencyLevel.Optimal;
    public string levelLabel = "Optimal";
    public int segments = 4;
    public bool isCritical;
    public string triggeredRuleId;
    public string feedbackText;
}

[Serializable]
public class SummaryFeedbackReport
{
    public CompetencyLevel overallLevel = CompetencyLevel.Optimal;
    public string overallLevelLabel = "Optimal";
    public int overallSegments = 4;
    public bool hasCritical;

    public string keyTakeawayRuleId = "KP-6";
    public string keyClinicalTakeaway = string.Empty;

    public CommunicationFeedbackResult communication = new CommunicationFeedbackResult();
    public List<PillarFeedbackCard> pillars = new List<PillarFeedbackCard>();

    public PillarFeedbackCard GetPillar(MatrixCriterion criterion) =>
        pillars.FirstOrDefault(p => p.criterion == criterion);
}

// Deterministic feedback decision trees for the non-numeric summary debrief (pure C#):
// Tree 1 evaluates Step 1 communication, Tree 2 evaluates each pillar, and Tree 3 selects the cross-pillar takeaway.
public static class SummaryFeedbackEngine
{
    // Violation names matching ClinicalViolationType.ToString() without referencing Assembly-CSharp.
    public const string ViolSuboptimalDialogue = "Suboptimal_Dialogue";
    public const string ViolInadequateDialogue = "Inadequate_Dialogue";
    public const string ViolToolBeforeConsent = "Tool_Handled_Before_Consent";
    public const string ViolReverseWipe = "Reverse_Wipe_Direction";
    public const string ViolOutOfOrderStroke = "Out_Of_Order_Stroke";
    public const string ViolReusedCotton = "Reused_Cotton_Ball";
    public const string ViolOneHandedDrape = "One_Handed_Drape_Violation";
    public const string ViolOutOfOrderDrape = "Out_Of_Order_Drape";
    public const string ViolIncorrectTableSlot = "Incorrect_Table_Slot";
    public const string ViolUnsterileMayo = "Unsterile_Mayo_Placement_Violation";
    public const string ViolFloorDrop = "Floor_Drop_Instrument";
    public const string ViolContaminatedCottonDrop = "Contaminated_Drop_Outside_Basin";
    public const string ViolForcepsTransfer = "Forceps_Transfer_Error";
    public const string ViolWrongWashingArea = "Wrong_Washing_Area";
    public const string ViolWrongAntiseptic = "Wrong_Antiseptic_Solution";

    // Tree 1 margins calibrated across all 27 dialogue phrase combinations.
    public const float DirectnessOverEmpathyMargin = 6.0f;
    public const float EmpathyOverProtocolMargin = 3.0f;
    public const float EmpathyOverClarityMargin = 4.0f;

    public static CriterionBarLevel MapCriterionBarLevel(float percent)
    {
        if (percent >= 80f) return CriterionBarLevel.Strong;
        if (percent >= 65f) return CriterionBarLevel.Adequate;
        if (percent >= 50f) return CriterionBarLevel.Developing;
        return CriterionBarLevel.NeedsReview;
    }

    public static string FormatCriterionBarLabel(CriterionBarLevel level)
    {
        switch (level)
        {
            case CriterionBarLevel.Strong: return "Strong";
            case CriterionBarLevel.Adequate: return "Adequate";
            case CriterionBarLevel.Developing: return "Developing";
            default: return "Needs Review";
        }
    }

    // Tree 1: classifies Step 1 Professionalism, Empathy, and Clarity into qualitative bars and an archetype.
    public static CommunicationFeedbackResult EvaluateCommunication(
        float? professionalismPercent,
        float? empathyPercent,
        float? clarityPercent,
        float? compositeScore,
        bool hasInadequateViolation = false,
        bool hasSuboptimalViolation = false,
        IEnumerable<CommunicationSlotInput> slots = null)
    {
        float comp;
        float p;
        float e;
        float c;

        if (compositeScore.HasValue)
        {
            comp = Clamp(compositeScore.Value, 0f, 100f);
            p = Clamp(professionalismPercent ?? comp, 0f, 100f);
            e = Clamp(empathyPercent ?? comp, 0f, 100f);
            c = Clamp(clarityPercent ?? comp, 0f, 100f);
        }
        else if (hasInadequateViolation)
        {
            comp = p = e = c = 25f;
        }
        else if (hasSuboptimalViolation)
        {
            comp = p = e = c = 65f;
        }
        else
        {
            comp = p = e = c = 100f;
        }

        var result = new CommunicationFeedbackResult
        {
            professionalismLevel = MapCriterionBarLevel(p),
            empathyLevel = MapCriterionBarLevel(e),
            clarityLevel = MapCriterionBarLevel(c)
        };
        result.professionalismLabel = FormatCriterionBarLabel(result.professionalismLevel);
        result.empathyLabel = FormatCriterionBarLabel(result.empathyLevel);
        result.clarityLabel = FormatCriterionBarLabel(result.clarityLevel);

        if (comp >= 80f)
        {
            result.level = CompetencyLevel.Optimal;
            result.overallSegments = 4;
            result.isCritical = false;
            result.archetype = CommunicationArchetype.ExemplaryTherapeutic;
            result.ruleId = "CM-1";
            result.archetypeTitle = "Exemplary Therapeutic Communication";
            result.rationale =
                "The recorded statement included clear student nurse role disclosure, two-way patient ID verification, and reassuring sensory preparation.";
            result.pillarCardSummary =
                "Therapeutic consent statement delivered — clear student nurse role disclosure, two-way patient ID check, and reassuring sensory explanation.";
        }
        else if (comp < 50f)
        {
            result.level = CompetencyLevel.NeedsCIReview;
            result.overallSegments = 1;
            result.isCritical = true;
            result.archetype = CommunicationArchetype.IncompleteConsentCritical;
            result.ruleId = "CM-2";
            result.archetypeTitle = "Incomplete Consent Statement";
            result.rationale =
                "The recorded consent statement omitted essential role disclosure, patient identity verification, or sensory preparation before care.";
            result.pillarCardSummary =
                "CRITICAL: The recorded consent statement omitted essential safety elements. Introduce your role, verify two patient identifiers, and explain sensations.";
        }
        else if ((p - e) >= DirectnessOverEmpathyMargin)
        {
            result.level = CompetencyLevel.Suboptimal;
            result.overallSegments = comp >= 65f ? 3 : 2;
            result.isCritical = false;
            result.archetype = CommunicationArchetype.ClinicallyDirectLowerEmpathy;
            result.ruleId = "CM-3";
            result.archetypeTitle = "Clinically Direct, Lower Bedside Empathy";
            result.rationale =
                "The selected phrases communicated clinical intent directly, but omitted warm reassurance and sensory comfort preparation before perineal contact.";
            result.pillarCardSummary =
                "Clinical steps were stated directly, but warm reassurance and sensory comfort preparation were lower. Pair clarity with empathetic bedside tone.";
        }
        else if ((e - p) >= EmpathyOverProtocolMargin || (e - c) >= EmpathyOverClarityMargin)
        {
            result.level = CompetencyLevel.Suboptimal;
            result.overallSegments = comp >= 65f ? 3 : 2;
            result.isCritical = false;
            result.archetype = CommunicationArchetype.WarmIncompleteProtocolOrClarity;
            result.ruleId = "CM-4";
            result.archetypeTitle = "Warm & Courteous, Incomplete Protocol or Clarity";
            result.rationale =
                "The selected phrases maintained a warm bedside tone, but formal student-nurse role disclosure, wristband verification, or procedural rationale was incomplete.";
            result.pillarCardSummary =
                "Warm bedside tone was present, but formal student-nurse role disclosure, wristband verification, or procedural rationale was incomplete.";
        }
        else
        {
            result.level = CompetencyLevel.Suboptimal;
            result.overallSegments = comp >= 65f ? 3 : 2;
            result.isCritical = false;
            result.archetype = CommunicationArchetype.AcceptableToneIncompletePrep;
            result.ruleId = "CM-5";
            result.archetypeTitle = "Acceptable Tone, Incomplete Preparation";
            result.rationale =
                "General bedside tone was appropriate, with room to strengthen formal role disclosure, two-way patient ID verification, and warm-water sensory preparation.";
            result.pillarCardSummary =
                "Appropriate general tone, with room to strengthen two-way patient ID verification and clear warm-water / sterile draping preparation.";
        }

        result.levelLabel = DecisionMatrixEvaluator.FormatCompetencyLabel(result.level);
        BuildWeakSlotTips(slots, result.nextRunFocusTips, maxTips: 2);
        return result;
    }

    // Builds the full summary report using Tree 2 per pillar and Tree 3 for the top takeaway.
    public static SummaryFeedbackReport GenerateReport(
        DecisionMatrixResult matrix,
        IReadOnlyList<EvaluationEvent> events,
        CommunicationFeedbackResult communication,
        int totalCottonDrops = 0)
    {
        var eventList = events ?? Array.Empty<EvaluationEvent>();
        var comm = communication ?? EvaluateCommunication(
            null, null, null, null,
            hasInadequateViolation: CountViolation(eventList, ViolInadequateDialogue) > 0,
            hasSuboptimalViolation: CountViolation(eventList, ViolSuboptimalDialogue) > 0);

        var report = new SummaryFeedbackReport
        {
            communication = comm
        };

        // Ensure all 4 pillars appear in canonical UI order: Sterility, Sequence, Technique, Communication.
        MatrixCriterion[] pillarOrder =
        {
            MatrixCriterion.Sterility,
            MatrixCriterion.Sequence,
            MatrixCriterion.Technique,
            MatrixCriterion.Communication
        };

        foreach (var criterion in pillarOrder)
        {
            var cs = matrix != null ? matrix.GetCriterion(criterion) : null;
            if (cs == null)
            {
                cs = new CriterionScore
                {
                    criterion = criterion,
                    applicable = true,
                    score = 100f,
                    visualSegments = 4,
                    level = CompetencyLevel.Optimal
                };
            }
            report.pillars.Add(EvaluatePillar(cs, eventList, comm, totalCottonDrops));
        }

        if (matrix != null)
        {
            report.overallLevel = matrix.overallLevel;
            report.overallSegments = matrix.overallSegments;
            report.hasCritical = matrix.hasCriticalFlag || report.pillars.Any(p => p.isCritical);
            if (report.hasCritical && report.overallLevel == CompetencyLevel.Optimal)
            {
                report.overallLevel = CompetencyLevel.Suboptimal;
                report.overallSegments = 3;
            }
        }
        else
        {
            report.hasCritical = report.pillars.Any(p => p.isCritical);
            report.overallLevel = report.hasCritical ? CompetencyLevel.Suboptimal : CompetencyLevel.Optimal;
            report.overallSegments = report.hasCritical ? 3 : 4;
        }
        report.overallLevelLabel = DecisionMatrixEvaluator.FormatCompetencyLabel(report.overallLevel);

        EvaluateCrossPillarTakeaway(matrix, report.pillars, report.hasCritical, out report.keyTakeawayRuleId, out report.keyClinicalTakeaway);
        return report;
    }

    // Tree 2: priority-ordered clinical debrief for a single pillar.
    public static PillarFeedbackCard EvaluatePillar(
        CriterionScore pillar,
        IReadOnlyList<EvaluationEvent> events,
        CommunicationFeedbackResult comm,
        int totalCottonDrops = 0)
    {
        var list = events ?? Array.Empty<EvaluationEvent>();
        var card = new PillarFeedbackCard
        {
            criterion = pillar.criterion,
            isPrimary = pillar.criterion == MatrixCriterion.Sterility,
            level = pillar.level,
            levelLabel = DecisionMatrixEvaluator.FormatCompetencyLabel(pillar.level),
            segments = Math.Max(1, Math.Min(4, pillar.visualSegments)),
            isCritical = pillar.isCritical
        };

        switch (pillar.criterion)
        {
            case MatrixCriterion.Sterility:
                card.title = "STERILITY";
                ResolveSterilityBranch(pillar, list, totalCottonDrops, card);
                break;

            case MatrixCriterion.Sequence:
                card.title = "SEQUENCE";
                ResolveSequenceBranch(pillar, list, card);
                break;

            case MatrixCriterion.Technique:
                card.title = "TECHNIQUE";
                ResolveTechniqueBranch(pillar, list, totalCottonDrops, card);
                break;

            case MatrixCriterion.Communication:
                card.title = "COMMUNICATION";
                ResolveCommunicationBranch(pillar, list, comm, card);
                break;
        }

        return card;
    }

    private static void ResolveSterilityBranch(CriterionScore pillar, IReadOnlyList<EvaluationEvent> events, int totalCottonDrops, PillarFeedbackCard card)
    {
        int unsterileMayo = CountViolation(events, ViolUnsterileMayo);
        int contaminatedDrop = CountViolation(events, ViolContaminatedCottonDrop);
        int reusedCotton = CountViolation(events, ViolReusedCotton);
        int floorDrop = CountViolation(events, ViolFloorDrop);
        int effectiveCottonDrops = Math.Max(totalCottonDrops, contaminatedDrop);

        if (unsterileMayo > 0)
        {
            card.isCritical = true;
            card.triggeredRuleId = "ST-1";
            card.feedbackText =
                "CRITICAL: An instrument was placed before the Mayo stand was draped. Establish the sterile drape barrier before arranging instruments.";
        }
        else if (contaminatedDrop > 0)
        {
            card.isCritical = true;
            card.triggeredRuleId = "ST-2";
            card.feedbackText =
                "CRITICAL: Used or soaked cotton fell outside the waste basin. Discard contaminated cotton directly into the waste receptacle immediately after each stroke.";
        }
        else if (pillar.totalMistakes >= 6 || pillar.severeMistakes >= 2)
        {
            card.isCritical = true;
            card.triggeredRuleId = "ST-3";
            card.feedbackText =
                "Repeated sterile field breaks were recorded across the session. Review instrument grip and cotton disposal with your Clinical Instructor.";
        }
        else if (reusedCotton > 0)
        {
            card.triggeredRuleId = "ST-4";
            card.feedbackText =
                "A previously used cotton ball touched the perineum. Use exactly one fresh soaked cotton ball per stroke to prevent cross-contamination.";
        }
        else if (effectiveCottonDrops >= 3)
        {
            card.triggeredRuleId = "ST-5";
            card.feedbackText =
                "Multiple cotton balls left the sterile field. Hold each ball firmly with the Handling forceps and release only directly over the waste basin.";
        }
        else if (floorDrop > 0)
        {
            card.triggeredRuleId = "ST-6";
            card.feedbackText =
                "An instrument or sterile linen left the sterile field. Keep tools over the draped area and replace any dropped item before continuing.";
        }
        else if (pillar.totalMistakes > 0)
        {
            card.triggeredRuleId = "ST-7";
            card.feedbackText =
                "Minor sterility deviation recorded. Maintain steady grip over the sterile field and verify disposal directly over the waste basin.";
        }
        else
        {
            card.triggeredRuleId = "ST-8";
            card.feedbackText =
                "Sterile field maintained throughout — cotton balls were used once and discarded in the basin, and instruments remained on sterile surfaces.";
        }
    }

    private static void ResolveSequenceBranch(CriterionScore pillar, IReadOnlyList<EvaluationEvent> events, PillarFeedbackCard card)
    {
        int beforeConsent = CountViolation(events, ViolToolBeforeConsent);
        int outOfOrderStroke = CountViolation(events, ViolOutOfOrderStroke);
        int wrongAntiseptic = CountViolation(events, ViolWrongAntiseptic);
        int outOfOrderDrape = CountViolation(events, ViolOutOfOrderDrape);

        if (pillar.totalMistakes >= 6 || pillar.severeMistakes >= 2)
        {
            card.isCritical = true;
            card.triggeredRuleId = "SQ-1";
            card.feedbackText =
                "Repeated sequence deviations were recorded. Review the clinical workflow order with your Clinical Instructor before your next run.";
        }
        else if (beforeConsent > 0)
        {
            card.triggeredRuleId = "SQ-2";
            card.feedbackText =
                "An instrument or linen was handled before completing Step 1 consent. Always introduce yourself, verify identity, and explain the procedure first.";
        }
        else if (outOfOrderStroke > 0)
        {
            card.triggeredRuleId = "SQ-3";
            card.feedbackText =
                "Clean-to-dirty stroke order was broken. Follow: R. labia majora -> mons pubis -> remaining labia -> inner thighs -> buttocks -> anus last.";
        }
        else if (wrongAntiseptic > 0)
        {
            card.triggeredRuleId = "SQ-4";
            card.feedbackText =
                "Wrong antiseptic concentration was applied. Complete the 7.5% iodine scrub, rinse thoroughly with sterile water, then apply 10% iodine paint.";
        }
        else if (outOfOrderDrape > 0)
        {
            card.triggeredRuleId = "SQ-5";
            card.feedbackText =
                "Sterile drapes were placed out of order. Drape under the buttocks first, then abdomen, left or right leg (either order), and finally the Mayo stand.";
        }
        else if (pillar.totalMistakes > 0)
        {
            card.triggeredRuleId = "SQ-6";
            card.feedbackText =
                "Minor step-order deviation recorded. Follow: consent -> water wash -> 7.5% scrub -> rinse -> 10% paint -> sterile draping -> Mayo table setup.";
        }
        else
        {
            card.triggeredRuleId = "SQ-7";
            card.feedbackText =
                "All procedural stages followed validated clinical order — consent first, clean-to-dirty strokes, proper antiseptic sequence, and ordered draping.";
        }
    }

    private static void ResolveTechniqueBranch(CriterionScore pillar, IReadOnlyList<EvaluationEvent> events, int totalCottonDrops, PillarFeedbackCard card)
    {
        int reverseWipe = CountViolation(events, ViolReverseWipe);
        int forcepsError = CountViolation(events, ViolForcepsTransfer);
        int wrongWash = CountViolation(events, ViolWrongWashingArea);
        int oneHandedDrape = CountViolation(events, ViolOneHandedDrape);
        int wrongSlot = CountViolation(events, ViolIncorrectTableSlot);
        bool hasCottonHandlingIssue = totalCottonDrops > 0
            || CountViolation(events, ViolContaminatedCottonDrop) > 0
            || CountViolation(events, ViolReusedCotton) > 0;

        if (pillar.totalMistakes >= 6 || pillar.severeMistakes >= 2)
        {
            card.isCritical = true;
            card.triggeredRuleId = "TE-1";
            card.feedbackText =
                "Repeated technique deviations were recorded. Review top-to-bottom wiping, forceps handling, and Mayo layout with your Clinical Instructor.";
        }
        else if (reverseWipe > 0 && hasCottonHandlingIssue)
        {
            card.triggeredRuleId = "TE-2";
            card.feedbackText =
                "Upward wiping and cotton drops occurred together. Keep firm Handling forceps control and complete each stroke downward in one continuous pass.";
        }
        else if (reverseWipe > 0)
        {
            card.triggeredRuleId = "TE-3";
            card.feedbackText =
                "Upward or bottom-to-top wiping was recorded. Wipe strictly downward (anterior to posterior) to avoid dragging perineal flora toward clean tissue.";
        }
        else if (forcepsError > 0)
        {
            card.triggeredRuleId = "TE-4";
            card.feedbackText =
                "Pickup forceps contacted the perineum or Handling forceps entered the jar. Pick with Pickup forceps, transfer cleanly without touching tips, and wipe with Handling forceps.";
        }
        else if (wrongWash > 0)
        {
            card.triggeredRuleId = "TE-5";
            card.feedbackText =
                "Warm water landed outside the perineal zone. Direct the pitcher stream gently front-to-back over the perineal area only.";
        }
        else if (oneHandedDrape > 0)
        {
            card.triggeredRuleId = "TE-6";
            card.feedbackText =
                "Sterile linen was unfolded with one hand. Hold and open each sterile drape using both hands to maintain aseptic control.";
        }
        else if (wrongSlot > 0)
        {
            card.triggeredRuleId = "TE-7";
            card.feedbackText =
                "One or more instruments were placed out of designated position. Arrange the 6 instruments on the draped Mayo stand in chronological order of use.";
        }
        else if (pillar.totalMistakes > 0)
        {
            card.triggeredRuleId = "TE-8";
            card.feedbackText =
                "Minor technique adjustment needed. Review the specific recorded observation on Page 1 to refine hand control and placement.";
        }
        else
        {
            card.triggeredRuleId = "TE-9";
            card.feedbackText =
                "Clean technical execution — downward single-pass strokes, proper forceps transfer, targeted water wash, two-handed draping, and accurate 6-slot setup.";
        }
    }

    private static void ResolveCommunicationBranch(CriterionScore pillar, IReadOnlyList<EvaluationEvent> events, CommunicationFeedbackResult comm, PillarFeedbackCard card)
    {
        if (comm == null)
        {
            card.triggeredRuleId = "CO-5";
            card.feedbackText =
                "Therapeutic consent statement delivered — clear student nurse role disclosure, two-way patient ID check, and reassuring sensory explanation.";
            return;
        }

        card.level = comm.level;
        card.levelLabel = comm.levelLabel;
        card.segments = comm.overallSegments;
        card.isCritical = comm.isCritical || pillar.isCritical;

        switch (comm.archetype)
        {
            case CommunicationArchetype.IncompleteConsentCritical:
                card.triggeredRuleId = "CO-1";
                card.feedbackText = comm.pillarCardSummary;
                break;

            case CommunicationArchetype.ClinicallyDirectLowerEmpathy:
                card.triggeredRuleId = "CO-2";
                card.feedbackText = comm.pillarCardSummary;
                break;

            case CommunicationArchetype.WarmIncompleteProtocolOrClarity:
                card.triggeredRuleId = "CO-3";
                card.feedbackText = comm.pillarCardSummary;
                break;

            case CommunicationArchetype.AcceptableToneIncompletePrep:
                card.triggeredRuleId = "CO-4";
                card.feedbackText = comm.pillarCardSummary;
                break;

            default:
                card.triggeredRuleId = "CO-5";
                bool touchedEarly = CountViolation(events, ViolToolBeforeConsent) > 0;
                card.feedbackText = touchedEarly
                    ? "Therapeutic consent statement delivered, though an instrument was touched beforehand. Complete consent before picking up tools."
                    : comm.pillarCardSummary;
                break;
        }
    }

    // Tree 3: compares all four pillars across seven rules to pick one session takeaway.
    public static void EvaluateCrossPillarTakeaway(
        DecisionMatrixResult matrix,
        IReadOnlyList<PillarFeedbackCard> pillars,
        bool hasCritical,
        out string ruleId,
        out string takeaway)
    {
        float stScore = matrix?.GetCriterion(MatrixCriterion.Sterility)?.score ?? 100f;
        float sqScore = matrix?.GetCriterion(MatrixCriterion.Sequence)?.score ?? 100f;
        float teScore = matrix?.GetCriterion(MatrixCriterion.Technique)?.score ?? 100f;
        float coScore = matrix?.GetCriterion(MatrixCriterion.Communication)?.score ?? 100f;

        bool anyNeedsCIReview = pillars != null && pillars.Any(p => p.level == CompetencyLevel.NeedsCIReview);
        bool allOptimal = pillars != null && pillars.Count > 0 && pillars.All(p => p.level == CompetencyLevel.Optimal);

        if (hasCritical || anyNeedsCIReview)
        {
            ruleId = "KP-1";
            takeaway =
                "Priority focus: review the flagged CRITICAL sterility or safety events with your Clinical Instructor before repeating the workflow.";
        }
        else if (stScore <= 50f && teScore <= 50f)
        {
            ruleId = "KP-2";
            takeaway =
                "Combined handling pattern observed: stabilize each cotton ball firmly with Handling forceps, wipe downward in one pass, and discard directly into the waste basin.";
        }
        else if (stScore >= 75f && sqScore >= 75f && teScore >= 75f && coScore < 80f)
        {
            ruleId = "KP-3";
            takeaway =
                "Solid technical execution across cleaning, draping, and setup — focus next on complete two-way patient ID verification and warm sensory preparation.";
        }
        else if (coScore >= 80f && (stScore <= 50f || teScore <= 50f))
        {
            ruleId = "KP-4";
            takeaway =
                "Clear therapeutic patient briefing — focus next on maintaining sterile instrument control and steady top-to-bottom perineal technique.";
        }
        else if (sqScore <= 50f && teScore >= 75f)
        {
            ruleId = "KP-5";
            takeaway =
                "Good manual instrument handling — review procedural sequencing (clean-to-dirty 9-stroke stages, 7.5% scrub -> rinse -> 10% paint, and sterile drape order).";
        }
        else if (allOptimal)
        {
            ruleId = "KP-6";
            takeaway =
                "Consistent protocol adherence across patient briefing, sterility, clinical sequence, and technique — well-prepared for instructor-observed skills lab practice.";
        }
        else
        {
            ruleId = "KP-7";
            takeaway =
                "Mostly smooth procedural execution with minor isolated deviations — review the highlighted pillar tips below before your next practice run.";
        }
    }

    private static void BuildWeakSlotTips(IEnumerable<CommunicationSlotInput> slots, List<string> target, int maxTips)
    {
        if (slots == null || target == null) return;

        // Prioritize Explanation (40% weight), then Patient ID (35%), then Introduction (25%).
        var weakOrdered = slots
            .Where(s => s != null && s.isWeak)
            .OrderByDescending(s => s.slotIndex)
            .ToList();

        foreach (var slot in weakOrdered)
        {
            if (target.Count >= maxTips) break;
            if (!string.IsNullOrWhiteSpace(slot.focusTip))
            {
                target.Add(slot.focusTip.Trim());
                continue;
            }

            switch (slot.slotIndex)
            {
                case 2:
                    target.Add("Explanation: Warn the mother about warm water, antiseptic cleansing, and sterile draping before contact.");
                    break;
                case 1:
                    target.Add("Patient ID: Verify full name, date of birth, and hospital wristband instead of using a leading question.");
                    break;
                default:
                    target.Add("Greeting: Introduce yourself clearly as the student nurse assisting with care.");
                    break;
            }
        }
    }

    private static int CountViolation(IReadOnlyList<EvaluationEvent> events, string violationType)
    {
        int count = 0;
        for (int i = 0; i < events.Count; i++)
        {
            var e = events[i];
            if (e != null && !e.isCorrect && string.Equals(e.violationType, violationType, StringComparison.Ordinal))
                count++;
        }
        return count;
    }

    private static float Clamp(float v, float min, float max) => v < min ? min : v > max ? max : v;
}
