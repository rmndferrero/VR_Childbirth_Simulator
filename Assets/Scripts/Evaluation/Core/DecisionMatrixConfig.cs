using System;

// Configuration for DecisionMatrixEvaluator. Built from DecisionMatrixSO at runtime or created directly in tests.
public sealed class DecisionMatrixConfig
{
    public const int CriterionCount = 4;

    public static readonly string[] PlaceholderStepNames =
    {
        "Talk to Mother / Consent",
        "Preliminary Water Wash",
        "7.5% Iodine Scrub",
        "Antiseptic Rinse",
        "10% Iodine Paint",
        "Sterile Draping",
        "Setup Mayo Table"
    };

    // Applicability table indexed by [step - 1, criterion]: Sterility, Sequence, Technique, Communication.
    // A cell that receives a violation is always marked applicable during evaluation.
    public static readonly bool[,] PlaceholderApplicability =
    {
        { false, true,  false, true  }, // 1 Consent
        { true,  true,  true,  false }, // 2 Water wash
        { true,  true,  true,  false }, // 3 7.5% scrub
        { true,  true,  true,  false }, // 4 Rinse
        { true,  true,  true,  false }, // 5 10% paint
        { true,  true,  true,  false }, // 6 Draping
        { true,  false, true,  false }, // 7 Mayo table
    };

    public string[] stepNames = (string[])PlaceholderStepNames.Clone();

    // Criterion weights indexed by MatrixCriterion: Sterility, Sequence, Technique, Communication.
    public float[] criterionWeights = { 0.35f, 0.25f, 0.25f, 0.15f };

    public float moderateDeduction = 25f;
    public float severeDeduction = 50f;

    // Pillar mistake tier thresholds: 0 -> 100, 1-2 moderate -> 75, 3-5 moderate or 1 severe -> 50, 6+ or 2+ severe -> 0.
    public int tierSuboptimalMaxMistakes = 2;
    public int tierNeedsPracticeMaxMistakes = 5;
    public int tierCriticalMinMistakes = 6;
    public int tierCriticalMinSevere = 2;

    public float scoreOptimal = 100f;
    public float scoreSuboptimal = 75f;
    public float scoreNeedsPractice = 50f;
    public float scoreNeedsCIReview = 0f;

    // Step 1 communication score bands (0-100 scale).
    public float commOptimalThreshold = 80f;
    public float commAdequateThreshold = 65f;
    public float commSuboptimalThreshold = 50f;

    // Overall weighted score bands (internal only, mapped to qualitative labels on the summary screen).
    public float overallOptimalThreshold = 85f;
    public float overallSuboptimalThreshold = 65f;
    public float overallNeedsPracticeThreshold = 45f;

    public bool[,] applicable = (bool[,])PlaceholderApplicability.Clone();
    public int communicationStep = 1;

    public float passThreshold = 70f;
    public float honorsThreshold = 85f;

    public int StepCount => applicable.GetLength(0);

    public static DecisionMatrixConfig CreatePlaceholder() => new DecisionMatrixConfig();

    // Maps total and severe mistakes in a technical pillar to its tier score (0, 50, 75, or 100).
    public float ComputePillarTierScore(int totalMistakes, int severeMistakes)
    {
        if (totalMistakes <= 0 && severeMistakes <= 0) return scoreOptimal;
        if (totalMistakes >= tierCriticalMinMistakes || severeMistakes >= tierCriticalMinSevere) return scoreNeedsCIReview;
        if (totalMistakes > tierSuboptimalMaxMistakes || severeMistakes >= 1) return scoreNeedsPractice;
        return scoreSuboptimal;
    }

    public float DeductionFor(MistakeSeverity severity)
    {
        switch (severity)
        {
            case MistakeSeverity.Moderate: return moderateDeduction;
            case MistakeSeverity.Severe: return severeDeduction;
            default: return 0f;
        }
    }

    public string StepName(int step)
    {
        int i = step - 1;
        return stepNames != null && i >= 0 && i < stepNames.Length ? stepNames[i] : $"Step {step}";
    }

    public void Validate()
    {
        if (criterionWeights == null || criterionWeights.Length != CriterionCount)
            throw new ArgumentException($"criterionWeights must have {CriterionCount} entries.");
        if (applicable == null || applicable.GetLength(1) != CriterionCount)
            throw new ArgumentException($"applicable must be [steps, {CriterionCount}].");
    }
}
