using System;

// Evaluation criteria used as Decision Matrix columns. Unclassified events are logged but not scored.
public enum MatrixCriterion
{
    Unclassified = -1,
    Sterility = 0,
    Sequence = 1,
    Technique = 2,
    Communication = 3
}

public enum MistakeSeverity
{
    NoMistake = 0,
    Moderate = 1,
    Severe = 2
}

// Qualitative competency levels mapped from internal WSM pillar scores.
public enum CompetencyLevel
{
    NeedsCIReview = 1,
    NeedsPractice = 2,
    Suboptimal = 3,
    Optimal = 4
}

// Four-level anchors for the Step 1 communication sub-criteria bars.
public enum CriterionBarLevel
{
    NeedsReview = 1,
    Developing = 2,
    Adequate = 3,
    Strong = 4
}

// Single timestamped entry recorded during a session (no UnityEngine dependency).
[Serializable]
public class EvaluationEvent
{
    public float time;                 // seconds since session start
    public int step;                   // SimulationPhase index (1-8)
    public string action;              // short description of the action or mistake
    public bool isCorrect;
    public string violationType;       // ClinicalViolationType name, empty when correct or unclassified
    public MatrixCriterion criterion = MatrixCriterion.Unclassified;
    public MistakeSeverity severity = MistakeSeverity.NoMistake;
    public int count;                  // occurrence count of this violation in the current step
    public string detail;
    public string captureId;

    public int legacyPenalty;
    public bool legacyPenaltyApplied;

    public string GroupKey => string.IsNullOrEmpty(violationType) ? action : violationType;
}

[Serializable]
public class StepTiming
{
    public int step;
    public float startTime;
    public float endTime = -1f;

    public float Duration => endTime < 0f ? 0f : endTime - startTime;
}
