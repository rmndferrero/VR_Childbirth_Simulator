using System;
using System.Collections.Generic;
using System.Linq;

// Grouped violation entry per step and violation type.
[Serializable]
public class MistakeSummary
{
    public int step;
    public string violationType;
    public string action;
    public MatrixCriterion criterion;
    public MistakeSeverity severity;
    public int count;
    public float firstTime;
    public string firstDetail;
    public string captureId;
    public bool scored;            // false for unclassified entries or the Step 1 communication override
}

// Per-step diagnostic cell (step x criterion).
[Serializable]
public class MatrixCell
{
    public int step;
    public MatrixCriterion criterion;
    public bool applicable;
    public float score = 100f;
    public float totalDeduction;
    public int distinctViolations;
    public int totalOccurrences;
    public bool hasSevere;
    public bool usesCommunicationScore;
}

[Serializable]
public class CriterionScore
{
    public MatrixCriterion criterion;
    public float weight;
    public float effectiveWeight;   // normalized over applicable criteria
    public bool applicable;
    public float score;             // pillar tier score (0, 50, 75, 100) or Step 1 communication score
    public int totalMistakes;
    public int severeMistakes;
    public bool isCritical;         // true on any severe breach, 6+ pillar mistakes, or communication < 50
    public int visualSegments = 4;  // 1-4 segments for the VR summary bar
    public CompetencyLevel level = CompetencyLevel.Optimal;
}

[Serializable]
public class DecisionMatrixResult
{
    public List<MatrixCell> cells = new List<MatrixCell>();
    public List<CriterionScore> criteria = new List<CriterionScore>();
    public List<MistakeSummary> mistakes = new List<MistakeSummary>();   // severe first, then step and time
    public float matrixScore;
    public CompetencyLevel overallLevel = CompetencyLevel.Optimal;
    public int overallSegments = 4;
    public bool hasCriticalFlag;
    // Internal thresholds kept for diagnostics and unit tests; not displayed on the VR summary UI.
    [NonSerialized] public string rating;
    [NonSerialized] public bool passed;
    [NonSerialized] public bool honors;
    public int severeCount;
    public int unclassifiedCount;

    public MatrixCell GetCell(int step, MatrixCriterion criterion) =>
        cells.FirstOrDefault(c => c.step == step && c.criterion == criterion);

    public CriterionScore GetCriterion(MatrixCriterion criterion) =>
        criteria.FirstOrDefault(c => c.criterion == criterion);
}

// Evaluates logged session events using a pillar-level tiered Weighted Sum Model
// (Sterility 0.35, Sequence 0.25, Technique 0.25, Communication 0.15) and maps
// the result to qualitative competency bands and 4-segment visual bars.
public static class DecisionMatrixEvaluator
{
    public static DecisionMatrixResult Evaluate(DecisionMatrixConfig config, IEnumerable<EvaluationEvent> events, float? communicationScore = null)
    {
        if (config == null) throw new ArgumentNullException(nameof(config));
        config.Validate();

        var result = new DecisionMatrixResult();
        int stepCount = config.StepCount;
        var mistakeEvents = (events ?? Enumerable.Empty<EvaluationEvent>())
            .Where(e => e != null && !e.isCorrect)
            .ToList();

        // Group repeats: one summary per (step, violationType/action).
        var groups = mistakeEvents
            .GroupBy(e => (e.step, e.GroupKey))
            .Select(g =>
            {
                var ordered = g.OrderBy(e => e.time).ToList();
                var first = ordered[0];
                return new MistakeSummary
                {
                    step = first.step,
                    violationType = first.violationType,
                    action = first.action,
                    criterion = first.criterion,
                    severity = ordered.Max(e => e.severity),
                    count = ordered.Count,
                    firstTime = first.time,
                    firstDetail = first.detail,
                    captureId = ordered.Select(e => e.captureId).FirstOrDefault(id => !string.IsNullOrEmpty(id))
                };
            })
            .ToList();

        // Build per-step diagnostic cells (step x criterion).
        for (int step = 1; step <= stepCount; step++)
        {
            for (int c = 0; c < DecisionMatrixConfig.CriterionCount; c++)
            {
                var criterion = (MatrixCriterion)c;
                var cellMistakes = groups.Where(m => m.step == step && m.criterion == criterion && m.severity != MistakeSeverity.NoMistake).ToList();
                var cell = new MatrixCell
                {
                    step = step,
                    criterion = criterion,
                    applicable = config.applicable[step - 1, c] || cellMistakes.Count > 0,
                    distinctViolations = cellMistakes.Count,
                    totalOccurrences = cellMistakes.Sum(m => m.count),
                    hasSevere = cellMistakes.Any(m => m.severity == MistakeSeverity.Severe)
                };

                bool isCommStepCell = criterion == MatrixCriterion.Communication
                                      && step == config.communicationStep
                                      && (config.applicable[step - 1, c] || communicationScore.HasValue);
                if (isCommStepCell && communicationScore.HasValue)
                {
                    cell.applicable = true;
                    cell.usesCommunicationScore = true;
                    cell.score = Clamp(communicationScore.Value, 0f, 100f);
                    cell.totalDeduction = 100f - cell.score;
                }
                else if (isCommStepCell)
                {
                    // Step 1 briefing was skipped or unsubmitted -> Needs CI Review (0).
                    cell.applicable = true;
                    cell.usesCommunicationScore = true;
                    cell.score = 0f;
                    cell.totalDeduction = 100f;
                    cell.hasSevere = true;
                }
                else
                {
                    cell.totalDeduction = cellMistakes.Sum(m => config.DeductionFor(m.severity));
                    cell.score = Math.Max(0f, 100f - cell.totalDeduction);
                }

                foreach (var m in cellMistakes) m.scored = !isCommStepCell;
                result.cells.Add(cell);
            }
        }

        // Compute pillar-level tiered scores and weighted sum across the 4 criteria.
        float weightSum = 0f, weighted = 0f;
        for (int c = 0; c < DecisionMatrixConfig.CriterionCount; c++)
        {
            var criterion = (MatrixCriterion)c;
            var applicableCells = result.cells.Where(x => x.criterion == criterion && x.applicable).ToList();
            var pillarEvents = mistakeEvents
                .Where(e => e.criterion == criterion && e.severity != MistakeSeverity.NoMistake)
                .ToList();

            int totalMistakes = pillarEvents.Count;
            int severeMistakes = pillarEvents.Count(e => e.severity == MistakeSeverity.Severe);
            bool isApplicable = applicableCells.Count > 0 || totalMistakes > 0;

            float pillarScore = 0f;
            bool isCritical = false;
            int segments = 4;
            CompetencyLevel level = CompetencyLevel.Optimal;

            if (criterion == MatrixCriterion.Communication && (communicationScore.HasValue || isApplicable))
            {
                isApplicable = true;
                pillarScore = communicationScore.HasValue ? Clamp(communicationScore.Value, 0f, 100f) : 0f;
                isCritical = !communicationScore.HasValue || pillarScore < config.commSuboptimalThreshold || severeMistakes > 0;
                MapCommunicationStanding(pillarScore, config, out level, out segments);
            }
            else if (isApplicable)
            {
                pillarScore = config.ComputePillarTierScore(totalMistakes, severeMistakes);
                isCritical = severeMistakes > 0 || totalMistakes >= config.tierCriticalMinMistakes;
                MapTechnicalPillarStanding(pillarScore, config, out level, out segments);
            }

            var cs = new CriterionScore
            {
                criterion = criterion,
                weight = config.criterionWeights[c],
                applicable = isApplicable,
                score = pillarScore,
                totalMistakes = totalMistakes,
                severeMistakes = severeMistakes,
                isCritical = isCritical,
                visualSegments = segments,
                level = level
            };

            if (cs.applicable && cs.weight > 0f)
            {
                weightSum += cs.weight;
                weighted += cs.weight * cs.score;
            }
            result.criteria.Add(cs);
        }

        foreach (var cs in result.criteria)
            cs.effectiveWeight = cs.applicable && weightSum > 0f ? cs.weight / weightSum : 0f;

        result.matrixScore = weightSum > 0f ? weighted / weightSum : 100f;
        result.mistakes = groups
            .OrderByDescending(m => m.severity)
            .ThenBy(m => m.step)
            .ThenBy(m => m.firstTime)
            .ToList();
        result.severeCount = mistakeEvents.Count(e => e.severity == MistakeSeverity.Severe);
        result.unclassifiedCount = groups.Count(m => m.criterion == MatrixCriterion.Unclassified);
        result.hasCriticalFlag = result.severeCount > 0 || result.criteria.Any(c => c.applicable && c.isCritical);

        MapOverallStanding(result.matrixScore, result.hasCriticalFlag, config, out result.overallLevel, out result.overallSegments);

        // Retained for internal diagnostics and tests.
        result.passed = result.matrixScore >= config.passThreshold;
        result.honors = result.matrixScore >= config.honorsThreshold;
        result.rating = FormatCompetencyLabel(result.overallLevel);
        return result;
    }

    public static string FormatCompetencyLabel(CompetencyLevel level)
    {
        switch (level)
        {
            case CompetencyLevel.Optimal: return "Optimal";
            case CompetencyLevel.Suboptimal: return "Suboptimal";
            case CompetencyLevel.NeedsPractice: return "Needs Practice";
            default: return "Needs CI Review";
        }
    }

    private static void MapTechnicalPillarStanding(float score, DecisionMatrixConfig config, out CompetencyLevel level, out int segments)
    {
        if (score >= config.scoreOptimal)
        {
            level = CompetencyLevel.Optimal;
            segments = 4;
        }
        else if (score >= config.scoreSuboptimal)
        {
            level = CompetencyLevel.Suboptimal;
            segments = 3;
        }
        else if (score >= config.scoreNeedsPractice)
        {
            level = CompetencyLevel.NeedsPractice;
            segments = 2;
        }
        else
        {
            level = CompetencyLevel.NeedsCIReview;
            segments = 1;
        }
    }

    private static void MapCommunicationStanding(float score, DecisionMatrixConfig config, out CompetencyLevel level, out int segments)
    {
        if (score >= config.commOptimalThreshold)
        {
            level = CompetencyLevel.Optimal;
            segments = 4;
        }
        else if (score >= config.commAdequateThreshold)
        {
            level = CompetencyLevel.Suboptimal;
            segments = 3;
        }
        else if (score >= config.commSuboptimalThreshold)
        {
            level = CompetencyLevel.NeedsPractice;
            segments = 2;
        }
        else
        {
            level = CompetencyLevel.NeedsCIReview;
            segments = 1;
        }
    }

    private static void MapOverallStanding(float matrixScore, bool hasCritical, DecisionMatrixConfig config, out CompetencyLevel level, out int segments)
    {
        if (matrixScore >= config.overallOptimalThreshold)
        {
            // A critical safety breach caps the overall session profile below Optimal.
            level = hasCritical ? CompetencyLevel.Suboptimal : CompetencyLevel.Optimal;
            segments = hasCritical ? 3 : 4;
        }
        else if (matrixScore >= config.overallSuboptimalThreshold)
        {
            level = CompetencyLevel.Suboptimal;
            segments = 3;
        }
        else if (matrixScore >= config.overallNeedsPracticeThreshold)
        {
            level = CompetencyLevel.NeedsPractice;
            segments = 2;
        }
        else
        {
            level = CompetencyLevel.NeedsCIReview;
            segments = 1;
        }
    }

    private static float Clamp(float v, float min, float max) => v < min ? min : v > max ? max : v;
}
