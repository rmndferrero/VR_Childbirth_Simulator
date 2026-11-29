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

    public string professionalismLabel = "Optimal";
    public string empathyLabel = "Optimal";
    public string clarityLabel = "Optimal";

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
            case CriterionBarLevel.Strong: return "Optimal";
            case CriterionBarLevel.Adequate: return "Suboptimal";
            case CriterionBarLevel.Developing: return "Needs Practice";
            default: return "Needs CI Review";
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

        bool briefingMissing = false;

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
            // No Step 1 briefing statement was submitted -> Needs CI Review (CRITICAL).
            briefingMissing = true;
            comp = p = e = c = 0f;
        }

        bool hasAbruptGreeting = slots != null && slots.Any(s =>
            s != null && s.slotIndex == 0 && s.isWeak &&
            !string.IsNullOrEmpty(s.selectedPhrase) &&
            s.selectedPhrase.IndexOf("Lie back", StringComparison.OrdinalIgnoreCase) >= 0);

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
                "The selected phrases included a role introduction, patient identity verification, reassurance, and preparation for the sensations of the procedure.";
            result.pillarCardSummary =
                "Exemplary Therapeutic Communication. The selected phrases included a role introduction, patient identity verification, reassurance, and preparation for the sensations of the procedure.";
        }
        else if (comp < 50f)
        {
            result.level = CompetencyLevel.NeedsCIReview;
            result.overallSegments = 1;
            result.isCritical = true;
            result.archetype = CommunicationArchetype.IncompleteConsentCritical;
            result.ruleId = "CM-2";
            result.archetypeTitle = "Incomplete Consent Statement — Needs CI Review";
            result.rationale = briefingMissing
                ? "No patient briefing statement was recorded in Step 1. Review role introduction, two-way patient ID verification, and sensory preparation with your Clinical Instructor."
                : "CRITICAL flag: the recorded phrases did not cover a role introduction, patient identity verification, and a procedure explanation. Please review with your CI. This did not stop the run; the student continues to Step 2.";
            result.pillarCardSummary = briefingMissing
                ? "CRITICAL flag: no patient briefing statement was recorded in Step 1. Please review role introduction, two-way patient ID verification, and sensory preparation with your CI."
                : "Incomplete Consent Statement — Needs CI Review. CRITICAL flag: the recorded phrases did not cover a role introduction, patient identity verification, and a procedure explanation. Please review with your CI.";
        }
        else if ((p - e) >= DirectnessOverEmpathyMargin)
        {
            result.level = comp >= 65f ? CompetencyLevel.Suboptimal : CompetencyLevel.NeedsPractice;
            result.overallSegments = comp >= 65f ? 3 : 2;
            result.isCritical = false;
            result.archetype = CommunicationArchetype.ClinicallyDirectLowerEmpathy;
            result.ruleId = "CM-3";
            result.archetypeTitle = "Clinically Direct, Lower Bedside Empathy";
            result.rationale =
                "The selected phrases scored higher on role introduction and procedural explanation, and lower on reassurance and comfort in this run.";
            result.pillarCardSummary =
                "Clinically Direct, Lower Bedside Empathy. The selected phrases scored higher on role introduction and procedural explanation, and lower on reassurance and comfort in this run.";
        }
        else if (!hasAbruptGreeting && ((e - p) >= EmpathyOverProtocolMargin || (e - c) >= EmpathyOverClarityMargin))
        {
            result.level = comp >= 65f ? CompetencyLevel.Suboptimal : CompetencyLevel.NeedsPractice;
            result.overallSegments = comp >= 65f ? 3 : 2;
            result.isCritical = false;
            result.archetype = CommunicationArchetype.WarmIncompleteProtocolOrClarity;
            result.ruleId = "CM-4";
            result.archetypeTitle = "Warm & Courteous, Incomplete Protocol or Sensory Clarity";
            result.rationale =
                "The selected phrases scored higher on reassurance and courtesy, and lower on role introduction or on preparing the mother for the sensations of the procedure (warm water wash, touch, sterile drapes).";
            result.pillarCardSummary =
                "Warm & Courteous, Incomplete Protocol or Sensory Clarity. The selected phrases scored higher on reassurance and courtesy, and lower on role introduction or sensory preparation.";
        }
        else
        {
            result.level = comp >= 65f ? CompetencyLevel.Suboptimal : CompetencyLevel.NeedsPractice;
            result.overallSegments = comp >= 65f ? 3 : 2;
            result.isCritical = false;
            result.archetype = CommunicationArchetype.AcceptableToneIncompletePrep;
            result.ruleId = "CM-5";
            result.archetypeTitle = "Acceptable Tone, Incomplete Preparation";
            result.rationale =
                "The selected phrases lacked complete two-way ID verification or sensory preparation.";
            result.pillarCardSummary =
                "Acceptable Tone, Incomplete Preparation. The selected phrases lacked complete two-way ID verification or sensory preparation.";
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
        int floorDrop = CountViolation(events, ViolFloorDrop);
        int contaminatedDrop = CountViolation(events, ViolContaminatedCottonDrop);
        int reusedCotton = CountViolation(events, ViolReusedCotton);
        int effectiveCottonDrops = Math.Max(totalCottonDrops, contaminatedDrop);

        if (pillar.totalMistakes >= 6 || pillar.severeMistakes >= 2)
        {
            card.isCritical = true;
            card.triggeredRuleId = "ST-3";
            card.feedbackText =
                "CRITICAL — Needs CI Review: Repeated sterile field breaks were recorded across the session. Review instrument handling, draping, and cotton disposal with your Clinical Instructor.";
        }
        else if (unsterileMayo > 0)
        {
            card.isCritical = true;
            card.triggeredRuleId = "ST-1";
            card.feedbackText =
                "CRITICAL ERROR flagged: drape the Mayo stand with sterile linen before setting out instruments. This did not stop the run.";
        }
        else if (floorDrop > 0)
        {
            card.isCritical = true;
            card.triggeredRuleId = "ST-2";
            card.feedbackText =
                "CRITICAL ERROR flagged: a sterile surgical instrument left the sterile field and touched the floor. Keep instruments over the sterile field and replace any dropped tool before continuing. This did not stop the run.";
        }
        else if (reusedCotton > 0)
        {
            card.triggeredRuleId = "ST-4";
            card.feedbackText =
                "\"Cotton already used! Take a fresh cotton ball from the tray.\" Reason: using a previously used cotton ball breaks sterile perineal care. Use one fresh cotton ball per stroke.";
        }
        else if (effectiveCottonDrops >= 3)
        {
            card.triggeredRuleId = "ST-5";
            card.feedbackText =
                "Several cotton balls were dropped outside the waste basin. Hold each cotton ball firmly with the Handling forceps and discard it directly into the waste basin after each stroke.";
        }
        else if (contaminatedDrop > 0)
        {
            card.triggeredRuleId = "ST-6";
            card.feedbackText =
                "One or two cotton balls fell outside the waste basin. Hold each cotton ball firmly with the Handling forceps and release only directly over the waste basin.";
        }
        else if (pillar.totalMistakes > 0)
        {
            card.triggeredRuleId = "ST-7";
            card.feedbackText =
                "Sterility was broken once or twice. Pick up nothing that has touched the floor, and replace it with a sterile item before continuing.";
        }
        else
        {
            card.triggeredRuleId = "ST-8";
            card.feedbackText =
                "Sterile field kept intact. Each cotton ball was used once and discarded in the waste basin, and instruments stayed over the sterile field.";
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
                "CRITICAL — Needs CI Review: Repeated sequence deviations were recorded. Review the clinical workflow order with your Clinical Instructor before your next run.";
        }
        else if (beforeConsent > 0)
        {
            card.triggeredRuleId = "SQ-2";
            card.feedbackText =
                "Talk to the mother and obtain informed consent before handling instruments. (Touched instruments before consent.)";
        }
        else if (outOfOrderStroke > 0)
        {
            card.triggeredRuleId = "SQ-3";
            card.feedbackText =
                "Out of order! Follow the cleanest-to-dirtiest sequence: right labia majora, mons pubis, left labia majora and right labia minora, both inner thighs, both buttocks, anus last.";
        }
        else if (wrongAntiseptic > 0)
        {
            card.triggeredRuleId = "SQ-4";
            card.feedbackText =
                "Wrong antiseptic! Use 7.5% Iodine Scrub first, rinse thoroughly with water, then apply 10% Iodine Paint.";
        }
        else if (outOfOrderDrape > 0)
        {
            card.triggeredRuleId = "SQ-5";
            card.feedbackText =
                "Out of order! Drape: 1. Under buttocks, 2. Abdomen, then left or right leg (either order), then the Mayo stand.";
        }
        else if (pillar.totalMistakes > 0)
        {
            card.triggeredRuleId = "SQ-6";
            card.feedbackText =
                "One step was done out of order. Review the order: consent, wash, 7.5% scrub, rinse, 10% paint, draping, table setup.";
        }
        else
        {
            card.triggeredRuleId = "SQ-7";
            card.feedbackText =
                "Consent was obtained before touching instruments, strokes followed the clean-to-dirty order, and drapes were placed in the correct order.";
        }
    }

    private static void ResolveTechniqueBranch(CriterionScore pillar, IReadOnlyList<EvaluationEvent> events, int totalCottonDrops, PillarFeedbackCard card)
    {
        int reverseWipe = CountViolation(events, ViolReverseWipe);
        int forcepsError = CountViolation(events, ViolForcepsTransfer);
        int wrongWash = CountViolation(events, ViolWrongWashingArea);
        int oneHandedDrape = CountViolation(events, ViolOneHandedDrape);
        int wrongSlot = CountViolation(events, ViolIncorrectTableSlot);
        int cottonIssueCount = Math.Max(totalCottonDrops, CountViolation(events, ViolContaminatedCottonDrop))
            + CountViolation(events, ViolReusedCotton);
        bool hasCottonHandlingIssue = cottonIssueCount > 0;

        if (pillar.totalMistakes >= 6 || pillar.severeMistakes >= 2)
        {
            card.isCritical = true;
            card.triggeredRuleId = "TE-1";
            card.feedbackText =
                "CRITICAL — Needs CI Review: Repeated technique deviations were recorded. Review directional wiping, forceps transfer, water targeting, and Mayo stand layout with your Clinical Instructor.";
        }
        else if (reverseWipe > 0 && hasCottonHandlingIssue)
        {
            card.triggeredRuleId = "TE-2";
            card.feedbackText =
                "Two patterns were recorded: cotton balls fell or were reused (sterility), and directional strokes went in reverse (technique). Control each cotton ball firmly with the Handling forceps and wipe downward on directional zones in one pass.";
        }
        else if (reverseWipe > 0)
        {
            card.triggeredRuleId = "TE-3";
            card.feedbackText =
                "A directional stroke was recorded in reverse. Wipe downward (anterior to posterior) on directional zones; only the mons pubis may be wiped in either direction, and the anus is a single touch at the end.";
        }
        else if (forcepsError > 0)
        {
            card.triggeredRuleId = "TE-4";
            card.feedbackText =
                "Take cotton from the jar with the Pickup forceps only, transfer it to the Handling forceps, and wipe with the Handling forceps.";
        }
        else if (wrongWash > 0)
        {
            card.triggeredRuleId = "TE-5";
            card.feedbackText =
                "Water was poured outside the active target zone. Direct warm water onto the perineal area during Step 2 and onto the active 7.5% Betadine areas during Step 4.";
        }
        else if (oneHandedDrape > 0)
        {
            card.triggeredRuleId = "TE-6";
            card.feedbackText =
                "Sterile technique: hold and unfold the drape with both hands before placing it.";
        }
        else if (wrongSlot > 0)
        {
            card.triggeredRuleId = "TE-7";
            card.feedbackText =
                "One or more instruments were placed outside their designated slots. Arrange the 6 instruments on the draped Mayo stand following the layout demonstrated by the Clinical Instructor (order of use during delivery).";
        }
        else if (pillar.totalMistakes > 0)
        {
            card.triggeredRuleId = "TE-8";
            card.feedbackText =
                "One technique error was recorded. Review the recorded catches on Page 1 (Session Overview) and the pillar notes on Page 3 (Session Profile).";
        }
        else
        {
            card.triggeredRuleId = "TE-9";
            card.feedbackText =
                "Technique followed the validated protocol — downward wiping on directional zones (either direction on mons pubis, single touch on anus), proper forceps transfer, targeted water pouring, two-handed draping, and accurate 6-slot Mayo setup.";
        }
    }

    private static void ResolveCommunicationBranch(CriterionScore pillar, IReadOnlyList<EvaluationEvent> events, CommunicationFeedbackResult comm, PillarFeedbackCard card)
    {
        if (comm == null)
        {
            card.level = CompetencyLevel.NeedsCIReview;
            card.levelLabel = DecisionMatrixEvaluator.FormatCompetencyLabel(card.level);
            card.segments = 1;
            card.isCritical = true;
            card.triggeredRuleId = "CO-1";
            card.feedbackText =
                "CRITICAL flag: no patient briefing statement was recorded in Step 1. Please review role introduction, two-way patient ID verification, and sensory preparation with your CI.";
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
                    ? "Step 1 consent statement included all briefing elements, though an instrument or linen was touched beforehand. Complete consent before handling tools."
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
                "Priority focus: review the flagged CRITICAL sterility or safety observations with your Clinical Instructor before repeating the workflow.";
        }
        else if (stScore <= 50f && teScore <= 50f)
        {
            ruleId = "KP-2";
            takeaway =
                "Combined handling pattern recorded: hold each cotton ball firmly with the Handling forceps, wipe downward on directional zones in one pass, and discard directly into the waste basin.";
        }
        else if (stScore >= 75f && sqScore >= 75f && teScore >= 75f && coScore < 80f)
        {
            ruleId = "KP-3";
            takeaway =
                "Technical steps were largely consistent in this run; focus next on complete two-way patient ID verification and sensory preparation during Step 1.";
        }
        else if (coScore >= 80f && (stScore <= 50f || teScore <= 50f))
        {
            ruleId = "KP-4";
            takeaway =
                "Step 1 consent elements were complete; focus next on maintaining sterile instrument control and steady directional perineal wiping technique.";
        }
        else if (sqScore <= 50f && teScore >= 75f)
        {
            ruleId = "KP-5";
            takeaway =
                "Manual handling was largely steady; review procedural sequencing next (clean-to-dirty 9-stroke stages, 7.5% scrub -> rinse -> 10% paint, and sterile drape order).";
        }
        else if (allOptimal)
        {
            ruleId = "KP-6";
            takeaway =
                "No procedural deviations were recorded across briefing, sterility, sequence, or technique in this run. Review this session summary with your Clinical Instructor.";
        }
        else
        {
            ruleId = "KP-7";
            takeaway =
                "Minor isolated deviations were recorded in this run; review the highlighted pillar notes below with your Clinical Instructor before your next practice session.";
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
