using System;
using System.Collections.Generic;
using UnityEngine;

// Session event log consumed by DecisionMatrixEvaluator and SummaryScreenController.
public class EvaluationLogger
{
    private static EvaluationLogger instance;
    public static EvaluationLogger Instance => instance ??= new EvaluationLogger();

    public readonly List<EvaluationEvent> events = new List<EvaluationEvent>();
    public readonly List<StepTiming> stepTimings = new List<StepTiming>();

    public event Action<EvaluationEvent> OnEventLogged;
    public event Action<string> OnSessionReset;

    public string SessionId { get; private set; } = DateTime.Now.ToString("yyyyMMdd_HHmmss");

    private VRDemoGameManager boundManager;
    private DecisionMatrixSO matrix;
    private float sessionStartTime;
    private readonly Dictionary<string, int> occurrenceCounts = new Dictionary<string, int>();

    public DecisionMatrixSO Matrix
    {
        get
        {
            if (matrix == null) matrix = ScriptableObject.CreateInstance<DecisionMatrixSO>();
            return matrix;
        }
        set => matrix = value;
    }

    public float SessionTime => Time.time - sessionStartTime;

    private int CurrentStep => boundManager != null ? (int)boundManager.currentSimulationPhase : 0;

    public void Bind(VRDemoGameManager manager)
    {
        if (boundManager == manager) return;
        if (boundManager != null) boundManager.OnSimulationPhaseChanged -= HandlePhaseChanged;
        boundManager = manager;
        if (boundManager != null)
        {
            boundManager.OnSimulationPhaseChanged += HandlePhaseChanged;
            if (boundManager.decisionMatrix != null) matrix = boundManager.decisionMatrix;
        }
    }

    public void Unbind(VRDemoGameManager manager)
    {
        if (manager == null || boundManager != manager) return;
        boundManager.OnSimulationPhaseChanged -= HandlePhaseChanged;
        boundManager = null;
    }

    public void ResetSession()
    {
        events.Clear();
        stepTimings.Clear();
        occurrenceCounts.Clear();
        sessionStartTime = Time.time;
        SessionId = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        EvaluationReportExporter.ResetSaveState();
        OnSessionReset?.Invoke(SessionId);
    }

    // Step timing

    private void HandlePhaseChanged(SimulationPhase phase)
    {
        float now = SessionTime;
        int step = (int)phase;
        var open = stepTimings.Count > 0 ? stepTimings[stepTimings.Count - 1] : null;
        if (open != null && open.endTime < 0f)
        {
            if (open.step == step) return;
            open.endTime = now;
        }
        stepTimings.Add(new StepTiming { step = step, startTime = now });
    }

    // Event logging

    public EvaluationEvent LogCorrect(string action, MatrixCriterion criterion = MatrixCriterion.Unclassified, string detail = "")
    {
        return Add(new EvaluationEvent
        {
            time = SessionTime,
            step = CurrentStep,
            action = action,
            isCorrect = true,
            criterion = criterion,
            severity = MistakeSeverity.NoMistake,
            detail = detail
        });
    }

    public EvaluationEvent LogViolation(ClinicalViolationType type, string action, string detail, int legacyPenalty, bool legacyPenaltyApplied)
    {
        var e = new EvaluationEvent
        {
            time = SessionTime,
            step = CurrentStep,
            action = action,
            violationType = type.ToString(),
            detail = detail,
            legacyPenalty = legacyPenalty,
            legacyPenaltyApplied = legacyPenaltyApplied
        };
        if (Matrix.TryGetRule(type, out var rule))
        {
            e.criterion = rule.criterion;
            e.severity = rule.severity;
        }
        else
        {
            e.severity = MistakeSeverity.Moderate;
        }
        return Add(e);
    }

    public EvaluationEvent LogMatrixOnlyViolation(ClinicalViolationType type, string action, string detail = "")
    {
        return LogViolation(type, action, detail, 0, false);
    }

    public EvaluationEvent LogFreeTextMistake(string text, int legacyPenalty, bool legacyPenaltyApplied)
    {
        string readable = string.IsNullOrEmpty(text) ? "Mistake" : text.Replace('_', ' ');
        if (TryClassifyMistakeText(text, out var type))
            return LogViolation(type, readable, text, legacyPenalty, legacyPenaltyApplied);

        return Add(new EvaluationEvent
        {
            time = SessionTime,
            step = CurrentStep,
            action = readable,
            criterion = MatrixCriterion.Unclassified,
            severity = MistakeSeverity.Moderate,
            detail = text,
            legacyPenalty = legacyPenalty,
            legacyPenaltyApplied = legacyPenaltyApplied
        });
    }

    public static bool TryClassifyMistakeText(string text, out ClinicalViolationType type)
    {
        type = default;
        if (string.IsNullOrEmpty(text)) return false;
        string t = text.ToLowerInvariant();

        if (t.Contains("out of order")) type = ClinicalViolationType.Out_Of_Order_Stroke;
        else if (t.Contains("wipe downward") || t.Contains("top to bottom")) type = ClinicalViolationType.Reverse_Wipe_Direction;
        else if (t.Contains("consent")) type = ClinicalViolationType.Tool_Handled_Before_Consent;
        else if (t.Contains("improper communication")) type = ClinicalViolationType.Suboptimal_Dialogue;
        else if (t.Contains("mayo table setup") || t.Contains("misplaced")) type = ClinicalViolationType.Incorrect_Table_Slot;
        else if (t.Contains("already used") || t.Contains("reused")) type = ClinicalViolationType.Reused_Cotton_Ball;
        else return false;
        return true;
    }

    private EvaluationEvent Add(EvaluationEvent e)
    {
        if (!e.isCorrect)
        {
            string key = $"{e.step}|{e.GroupKey}";
            occurrenceCounts.TryGetValue(key, out int n);
            occurrenceCounts[key] = ++n;
            e.count = n;
        }
        events.Add(e);
        OnEventLogged?.Invoke(e);
        return e;
    }

    // Evaluation

    public DecisionMatrixResult Evaluate(
        SimulationScoringRubricSO rubric,
        CommunicationDebriefData communication,
        IEnumerable<EvaluationEvent> overrideEvents = null)
    {
        // Serialized debrief fields default to non-null; zero scores with no submitted entries indicate Step 1 did not run.
        bool hasComm = communication != null &&
                       ((communication.decisionEntries != null && communication.decisionEntries.Count > 0) ||
                        communication.compositeScore > 0f || communication.professionalismPercent > 0f ||
                        communication.empathyPercent > 0f || communication.clarityPercent > 0f);
        float? comm = hasComm ? communication.compositeScore : (float?)null;
        return DecisionMatrixEvaluator.Evaluate(Matrix.ToConfig(rubric), overrideEvents ?? events, comm);
    }
}
