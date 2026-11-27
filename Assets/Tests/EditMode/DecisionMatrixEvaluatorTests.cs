using System.Collections.Generic;
using NUnit.Framework;

public class DecisionMatrixEvaluatorTests
{
    private static EvaluationEvent Mistake(int step, string type, MatrixCriterion c, MistakeSeverity s, float t = 0f, string capture = null) =>
        new EvaluationEvent { step = step, violationType = type, action = type, criterion = c, severity = s, time = t, captureId = capture };

    private static DecisionMatrixConfig Config() => DecisionMatrixConfig.CreatePlaceholder();

    [Test]
    public void FlawlessRun_Scores100_Optimal_ZeroCritical()
    {
        var r = DecisionMatrixEvaluator.Evaluate(Config(), new List<EvaluationEvent>(), communicationScore: 100f);
        Assert.AreEqual(100f, r.matrixScore, 0.001f);
        Assert.AreEqual(CompetencyLevel.Optimal, r.overallLevel);
        Assert.AreEqual(4, r.overallSegments);
        Assert.AreEqual("Optimal", r.rating);
        Assert.IsFalse(r.hasCriticalFlag);
        Assert.IsTrue(r.passed);
        Assert.IsTrue(r.GetCriterion(MatrixCriterion.Communication).applicable);
    }

    [Test]
    public void SingleSevereInSterility_Scores82Point5_AndFlagsCritical()
    {
        // Sterility = 50 (1 Severe), Sequence = 100, Technique = 100, Communication = 100
        // Composite = 0.35*50 + 0.25*100 + 0.25*100 + 0.15*100 = 82.5
        var events = new List<EvaluationEvent>
        {
            Mistake(7, "Unsterile_Mayo_Placement_Violation", MatrixCriterion.Sterility, MistakeSeverity.Severe)
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);

        var st = r.GetCriterion(MatrixCriterion.Sterility);
        Assert.AreEqual(50f, st.score, 0.001f);
        Assert.AreEqual(CompetencyLevel.NeedsPractice, st.level);
        Assert.AreEqual(2, st.visualSegments);
        Assert.IsTrue(st.isCritical);

        Assert.AreEqual(82.5f, r.matrixScore, 0.001f);
        Assert.AreEqual(CompetencyLevel.Suboptimal, r.overallLevel);
        Assert.AreEqual(3, r.overallSegments);
        Assert.IsTrue(r.hasCriticalFlag);
        Assert.AreEqual(1, r.severeCount);
        Assert.IsTrue(r.GetCell(7, MatrixCriterion.Sterility).hasSevere);
    }

    [Test]
    public void MixedRun_5Sterility_2Sequence_6Technique_100Comm_Scores51Point25()
    {
        // Worked Example #3: 1 dropped instrument (Severe) + 4 dropped cotton balls (Moderate) -> Sterility 50 (CRITICAL)
        // Sequence:  1 tool before consent + 1 wrong antiseptic (2 moderate) -> 75 (Suboptimal, 3/4)
        // Technique: 6 upward wipes -> 0 (Needs CI Review, 1/4, CRITICAL)
        // Comm:      100 -> 100 (Optimal, 4/4)
        // Composite: 0.35*50 + 0.25*75 + 0.25*0 + 0.15*100 = 17.5 + 18.75 + 0 + 15 = 51.25
        var events = new List<EvaluationEvent>
        {
            Mistake(6, "Floor_Drop_Instrument", MatrixCriterion.Sterility, MistakeSeverity.Severe, 1f),
            Mistake(1, "Tool_Handled_Before_Consent", MatrixCriterion.Sequence, MistakeSeverity.Moderate, 10f),
            Mistake(3, "Wrong_Antiseptic_Solution", MatrixCriterion.Sequence, MistakeSeverity.Moderate, 11f),
        };
        for (int i = 0; i < 4; i++)
            events.Add(Mistake(3, "Contaminated_Drop_Outside_Basin", MatrixCriterion.Sterility, MistakeSeverity.Moderate, 2f + i));
        for (int i = 0; i < 6; i++)
            events.Add(Mistake(3, "Reverse_Wipe_Direction", MatrixCriterion.Technique, MistakeSeverity.Moderate, 20f + i));

        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);

        Assert.AreEqual(50f, r.GetCriterion(MatrixCriterion.Sterility).score, 0.001f);
        Assert.AreEqual(CompetencyLevel.NeedsPractice, r.GetCriterion(MatrixCriterion.Sterility).level);
        Assert.IsTrue(r.GetCriterion(MatrixCriterion.Sterility).isCritical);
        Assert.AreEqual(75f, r.GetCriterion(MatrixCriterion.Sequence).score, 0.001f);
        Assert.AreEqual(CompetencyLevel.Suboptimal, r.GetCriterion(MatrixCriterion.Sequence).level);
        Assert.AreEqual(0f, r.GetCriterion(MatrixCriterion.Technique).score, 0.001f);
        Assert.AreEqual(CompetencyLevel.NeedsCIReview, r.GetCriterion(MatrixCriterion.Technique).level);
        Assert.IsTrue(r.GetCriterion(MatrixCriterion.Technique).isCritical);

        Assert.AreEqual(51.25f, r.matrixScore, 0.001f);
        Assert.AreEqual(CompetencyLevel.NeedsPractice, r.overallLevel);
        Assert.AreEqual(2, r.overallSegments);
        Assert.IsTrue(r.hasCriticalFlag);
    }

    [Test]
    public void FloorClamping_AllPillarsCriticalAndZeroComm_Scores0()
    {
        var events = new List<EvaluationEvent>
        {
            Mistake(3, "Floor_Drop_Instrument", MatrixCriterion.Sterility, MistakeSeverity.Severe, 1f),
            Mistake(5, "Floor_Drop_Instrument", MatrixCriterion.Sterility, MistakeSeverity.Severe, 2f),
        };
        for (int i = 0; i < 6; i++)
        {
            events.Add(Mistake(3, "Out_Of_Order_Stroke", MatrixCriterion.Sequence, MistakeSeverity.Moderate, 10 + i));
            events.Add(Mistake(3, "Reverse_Wipe_Direction", MatrixCriterion.Technique, MistakeSeverity.Moderate, 20 + i));
        }

        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 0f);
        Assert.AreEqual(0f, r.matrixScore, 0.001f);
        Assert.AreEqual(CompetencyLevel.NeedsCIReview, r.overallLevel);
        Assert.AreEqual(1, r.overallSegments);
        Assert.IsTrue(r.hasCriticalFlag);
        Assert.AreEqual(2, r.severeCount);
    }

    [Test]
    public void TwoSevereBreachesInSamePillar_DropsPillarToZero()
    {
        var events = new List<EvaluationEvent>
        {
            Mistake(3, "Floor_Drop_Instrument", MatrixCriterion.Sterility, MistakeSeverity.Severe, 1f),
            Mistake(7, "Unsterile_Mayo_Placement_Violation", MatrixCriterion.Sterility, MistakeSeverity.Severe, 2f),
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);
        var st = r.GetCriterion(MatrixCriterion.Sterility);
        Assert.AreEqual(0f, st.score, 0.001f);
        Assert.AreEqual(CompetencyLevel.NeedsCIReview, st.level);
        Assert.AreEqual(1, st.visualSegments);
        Assert.IsTrue(st.isCritical);
        Assert.AreEqual(65f, r.matrixScore, 0.001f);
    }

    [Test]
    public void WrongAntisepticSolution_ScoresUnderSequencePillar()
    {
        var events = new List<EvaluationEvent>
        {
            Mistake(3, "Wrong_Antiseptic_Solution", MatrixCriterion.Sequence, MistakeSeverity.Moderate, 5f)
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);
        var sq = r.GetCriterion(MatrixCriterion.Sequence);
        Assert.AreEqual(75f, sq.score, 0.001f);
        Assert.AreEqual(CompetencyLevel.Suboptimal, sq.level);
        Assert.AreEqual(1, sq.totalMistakes);
        Assert.AreEqual(93.75f, r.matrixScore, 0.001f);
    }

    [Test]
    public void DiagnosticCells_TrackPerStepOccurrencesAndClamping()
    {
        var events = new List<EvaluationEvent>
        {
            Mistake(3, "Reverse_Wipe_Direction", MatrixCriterion.Technique, MistakeSeverity.Moderate, 1f),
            Mistake(3, "Reverse_Wipe_Direction", MatrixCriterion.Technique, MistakeSeverity.Moderate, 2f),
            Mistake(3, "Reverse_Wipe_Direction", MatrixCriterion.Technique, MistakeSeverity.Moderate, 3f),
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);

        var cell = r.GetCell(3, MatrixCriterion.Technique);
        Assert.AreEqual(75f, cell.score, 0.001f);
        Assert.AreEqual(1, cell.distinctViolations);
        Assert.AreEqual(3, cell.totalOccurrences);
        Assert.AreEqual(1, r.mistakes.Count);
        Assert.AreEqual(3, r.mistakes[0].count);

        // Pillar-level tier reflects all 3 occurrences -> Needs Practice (50)
        Assert.AreEqual(50f, r.GetCriterion(MatrixCriterion.Technique).score, 0.001f);
    }

    [Test]
    public void CellScore_ClampsAtZero()
    {
        var events = new List<EvaluationEvent>
        {
            Mistake(4, "Floor_Drop_Instrument", MatrixCriterion.Sterility, MistakeSeverity.Severe),
            Mistake(4, "Reused_Cotton_Ball", MatrixCriterion.Sterility, MistakeSeverity.Moderate),
            Mistake(4, "Contaminated_Drop_Outside_Basin", MatrixCriterion.Sterility, MistakeSeverity.Moderate),
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);
        Assert.AreEqual(0f, r.GetCell(4, MatrixCriterion.Sterility).score, 0.001f);
    }

    [Test]
    public void ViolationInNACell_MakesCellApplicable()
    {
        var events = new List<EvaluationEvent>
        {
            Mistake(1, "Contaminated_Drop_Outside_Basin", MatrixCriterion.Sterility, MistakeSeverity.Moderate)
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);
        var cell = r.GetCell(1, MatrixCriterion.Sterility);
        Assert.IsTrue(cell.applicable);
        Assert.AreEqual(75f, cell.score, 0.001f);
        Assert.AreEqual(75f, r.GetCriterion(MatrixCriterion.Sterility).score, 0.001f);
    }

    [Test]
    public void CommunicationCell_UsesPhraseBoardScore_AndCriticalCapsOverallBelowOptimal()
    {
        // Technical pillars all 100, Communication = 42 -> composite = 85 + 6.3 = 91.3,
        // but CRITICAL Communication caps overall profile from Optimal down to Suboptimal.
        var events = new List<EvaluationEvent>
        {
            Mistake(1, "Inadequate_Dialogue", MatrixCriterion.Communication, MistakeSeverity.Severe)
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 42f);
        var cell = r.GetCell(1, MatrixCriterion.Communication);
        Assert.IsTrue(cell.usesCommunicationScore);
        Assert.AreEqual(42f, cell.score, 0.001f);
        Assert.IsTrue(cell.hasSevere);
        Assert.IsFalse(r.mistakes[0].scored);

        var comm = r.GetCriterion(MatrixCriterion.Communication);
        Assert.AreEqual(42f, comm.score, 0.001f);
        Assert.AreEqual(CompetencyLevel.NeedsCIReview, comm.level);
        Assert.AreEqual(1, comm.visualSegments);
        Assert.IsTrue(comm.isCritical);

        Assert.AreEqual(91.3f, r.matrixScore, 0.01f);
        Assert.IsTrue(r.hasCriticalFlag);
        Assert.AreEqual(CompetencyLevel.Suboptimal, r.overallLevel);
        Assert.AreEqual(3, r.overallSegments);
    }

    [Test]
    public void SkippedBriefing_NullCommunicationScore_ScoresZero_NeedsCIReview_AndFlagsCritical()
    {
        var r = DecisionMatrixEvaluator.Evaluate(Config(), new List<EvaluationEvent>(), communicationScore: null);
        var comm = r.GetCriterion(MatrixCriterion.Communication);
        Assert.AreEqual(0f, comm.score, 0.001f);
        Assert.AreEqual(CompetencyLevel.NeedsCIReview, comm.level);
        Assert.AreEqual(1, comm.visualSegments);
        Assert.IsTrue(comm.isCritical);

        // Clean technical pillars (85) + 0 comm = 85, capped to Suboptimal by CRITICAL flag.
        Assert.AreEqual(85f, r.matrixScore, 0.001f);
        Assert.IsTrue(r.hasCriticalFlag);
        Assert.AreEqual(CompetencyLevel.Suboptimal, r.overallLevel);
    }

    [Test]
    public void WeightsAreRenormalised_WhenCriterionHasNoApplicableCells()
    {
        var config = Config();
        for (int s = 0; s < config.StepCount; s++) config.applicable[s, (int)MatrixCriterion.Communication] = false;
        var events = new List<EvaluationEvent>
        {
            Mistake(2, "Contaminated_Drop_Outside_Basin", MatrixCriterion.Sterility, MistakeSeverity.Moderate)
        };
        var r = DecisionMatrixEvaluator.Evaluate(config, events);
        float expected = (0.35f * 75f + 0.25f * 100f + 0.25f * 100f) / 0.85f;
        Assert.AreEqual(expected, r.matrixScore, 0.001f);
        Assert.AreEqual(0f, r.GetCriterion(MatrixCriterion.Communication).effectiveWeight, 0.001f);
    }

    [Test]
    public void CorrectAndUnclassifiedEvents_AreNotScored()
    {
        var events = new List<EvaluationEvent>
        {
            new EvaluationEvent { step = 3, action = "Stroke 1 completed", isCorrect = true, criterion = MatrixCriterion.Technique },
            new EvaluationEvent { step = 3, action = "Some free-text mistake", criterion = MatrixCriterion.Unclassified, severity = MistakeSeverity.Moderate },
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);
        Assert.AreEqual(100f, r.matrixScore, 0.001f);
        Assert.AreEqual(1, r.unclassifiedCount);
        Assert.AreEqual(1, r.mistakes.Count);
    }

    [Test]
    public void Mistakes_SortedSevereFirst_ThenStep_AndKeepFirstCapture()
    {
        var events = new List<EvaluationEvent>
        {
            Mistake(2, "Contaminated_Drop_Outside_Basin", MatrixCriterion.Sterility, MistakeSeverity.Moderate, 1f),
            Mistake(6, "Out_Of_Order_Drape", MatrixCriterion.Sequence, MistakeSeverity.Moderate, 5f),
            Mistake(7, "Unsterile_Mayo_Placement_Violation", MatrixCriterion.Sterility, MistakeSeverity.Severe, 9f, "cap_07"),
            Mistake(7, "Unsterile_Mayo_Placement_Violation", MatrixCriterion.Sterility, MistakeSeverity.Severe, 10f, "cap_08"),
        };
        var r = DecisionMatrixEvaluator.Evaluate(Config(), events, communicationScore: 100f);
        Assert.AreEqual("Unsterile_Mayo_Placement_Violation", r.mistakes[0].violationType);
        Assert.AreEqual("cap_07", r.mistakes[0].captureId);
        Assert.AreEqual(2, r.mistakes[1].step);
        Assert.AreEqual(6, r.mistakes[2].step);
    }
}
