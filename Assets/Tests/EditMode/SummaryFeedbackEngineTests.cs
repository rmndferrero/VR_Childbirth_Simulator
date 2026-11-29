using System.Collections.Generic;
using NUnit.Framework;

public class SummaryFeedbackEngineTests
{
    private readonly struct TokenScore
    {
        public readonly string name;
        public readonly float p, e, c;
        public TokenScore(string name, float p, float e, float c) { this.name = name; this.p = p; this.e = e; this.c = c; }
    }

    private static EvaluationEvent Ev(int step, string violationType, MatrixCriterion criterion, MistakeSeverity severity) =>
        new EvaluationEvent { step = step, violationType = violationType, action = violationType, criterion = criterion, severity = severity };

    private static DecisionMatrixConfig Config() => DecisionMatrixConfig.CreatePlaceholder();

    [Test]
    public void Tree1_All27DialogueCombinations_ReachAll5ArchetypesWithoutMisclassification()
    {
        // Exact token scores from Assets/ScenarioData/PhraseTokens/*.asset (aligned with CI Verification Doc)
        TokenScore[] intros =
        {
            new TokenScore("Opt",  5.0f, 5.0f, 5.0f),
            new TokenScore("Sub",  2.8f, 3.8f, 3.1f),
            new TokenScore("Inad", 1.2f, 1.0f, 1.5f)
        };
        TokenScore[] idents =
        {
            new TokenScore("Opt",  5.0f, 5.0f, 5.0f),
            new TokenScore("Sub",  2.8f, 3.6f, 2.8f),
            new TokenScore("Inad", 1.0f, 1.5f, 1.0f)
        };
        TokenScore[] explains =
        {
            new TokenScore("Opt",  5.0f, 5.0f, 5.0f),
            new TokenScore("Sub",  4.0f, 2.8f, 2.7f),
            new TokenScore("Inad", 1.0f, 1.2f, 1.5f)
        };

        var reached = new HashSet<CommunicationArchetype>();
        int totalCombos = 0;

        foreach (var i in intros)
        {
            foreach (var d in idents)
            {
                foreach (var x in explains)
                {
                    totalCombos++;
                    float p = ((0.25f * i.p + 0.35f * d.p + 0.40f * x.p) - 1f) / 4f * 100f;
                    float e = ((0.25f * i.e + 0.35f * d.e + 0.40f * x.e) - 1f) / 4f * 100f;
                    float c = ((0.25f * i.c + 0.35f * d.c + 0.40f * x.c) - 1f) / 4f * 100f;
                    float comp = (p + e + c) / 3f;

                    var slots = new[]
                    {
                        new CommunicationSlotInput
                        {
                            slotIndex = 0,
                            isWeak = i.name != "Opt",
                            selectedPhrase = i.name == "Inad"
                                ? "Lie back and keep still, I need to get started right now."
                                : "Greeting"
                        },
                        new CommunicationSlotInput { slotIndex = 1, isWeak = d.name != "Opt" },
                        new CommunicationSlotInput { slotIndex = 2, isWeak = x.name != "Opt" }
                    };

                    var res = SummaryFeedbackEngine.EvaluateCommunication(p, e, c, comp, slots: slots);
                    reached.Add(res.archetype);

                    // Abrupt greeting must never display "Warm & Courteous" (CM-4).
                    if (i.name == "Inad")
                    {
                        Assert.AreNotEqual(CommunicationArchetype.WarmIncompleteProtocolOrClarity, res.archetype);
                    }

                    // Verify ethics-safe tier alignment across every combination.
                    if (comp >= 80f)
                    {
                        Assert.AreEqual(CompetencyLevel.Optimal, res.level);
                        Assert.AreEqual(CommunicationArchetype.ExemplaryTherapeutic, res.archetype);
                        Assert.IsFalse(res.isCritical);
                    }
                    else if (comp < 50f)
                    {
                        Assert.AreEqual(CompetencyLevel.NeedsCIReview, res.level);
                        Assert.AreEqual(CommunicationArchetype.IncompleteConsentCritical, res.archetype);
                        Assert.IsTrue(res.isCritical);
                    }
                    else if (comp >= 65f)
                    {
                        Assert.AreEqual(CompetencyLevel.Suboptimal, res.level);
                        Assert.AreEqual(3, res.overallSegments);
                        Assert.IsFalse(res.isCritical);
                    }
                    else
                    {
                        Assert.AreEqual(CompetencyLevel.NeedsPractice, res.level);
                        Assert.AreEqual(2, res.overallSegments);
                        Assert.IsFalse(res.isCritical);
                    }

                    // Next-run focus tips capped at <= 2 and empty when all 3 slots are optimal.
                    Assert.LessOrEqual(res.nextRunFocusTips.Count, 2);
                    if (i.name == "Opt" && d.name == "Opt" && x.name == "Opt")
                    {
                        Assert.AreEqual(100f, comp, 0.001f);
                        Assert.AreEqual(0, res.nextRunFocusTips.Count);
                        Assert.AreEqual(CriterionBarLevel.Strong, res.professionalismLevel);
                        Assert.AreEqual(CriterionBarLevel.Strong, res.empathyLevel);
                        Assert.AreEqual(CriterionBarLevel.Strong, res.clarityLevel);
                    }
                }
            }
        }

        Assert.AreEqual(27, totalCombos);
        Assert.AreEqual(5, reached.Count, "All 5 Tree 1 communication archetypes must be reachable across the 27 combinations.");
        Assert.IsTrue(reached.Contains(CommunicationArchetype.ExemplaryTherapeutic));
        Assert.IsTrue(reached.Contains(CommunicationArchetype.IncompleteConsentCritical));
        Assert.IsTrue(reached.Contains(CommunicationArchetype.ClinicallyDirectLowerEmpathy));
        Assert.IsTrue(reached.Contains(CommunicationArchetype.WarmIncompleteProtocolOrClarity));
        Assert.IsTrue(reached.Contains(CommunicationArchetype.AcceptableToneIncompletePrep));
    }

    [Test]
    public void SkippedBriefing_EvaluatesAsNeedsCIReview_Critical_NotOptimal()
    {
        var comm = SummaryFeedbackEngine.EvaluateCommunication(null, null, null, null);
        Assert.AreEqual(CompetencyLevel.NeedsCIReview, comm.level);
        Assert.AreEqual(1, comm.overallSegments);
        Assert.IsTrue(comm.isCritical);
        Assert.AreEqual("CM-2", comm.ruleId);
    }

    [Test]
    public void Tree2_Sterility_ResolvesAllPriorityBranches()
    {
        string RunSterility(List<EvaluationEvent> evs, int cottonDrops = 0)
        {
            var m = DecisionMatrixEvaluator.Evaluate(Config(), evs, 100f);
            var report = SummaryFeedbackEngine.GenerateReport(
                m, evs, SummaryFeedbackEngine.EvaluateCommunication(100f, 100f, 100f, 100f), cottonDrops);
            return report.GetPillar(MatrixCriterion.Sterility).triggeredRuleId;
        }

        // ST-3 systemic breakdown (2+ Severe or 6+ total) takes top priority.
        Assert.AreEqual("ST-3", RunSterility(new List<EvaluationEvent>
        {
            Ev(7, SummaryFeedbackEngine.ViolUnsterileMayo, MatrixCriterion.Sterility, MistakeSeverity.Severe),
            Ev(3, SummaryFeedbackEngine.ViolFloorDrop, MatrixCriterion.Sterility, MistakeSeverity.Severe)
        }));

        var sixCottonDrops = new List<EvaluationEvent>();
        for (int i = 0; i < 6; i++)
            sixCottonDrops.Add(Ev(3, SummaryFeedbackEngine.ViolContaminatedCottonDrop, MatrixCriterion.Sterility, MistakeSeverity.Moderate));
        Assert.AreEqual("ST-3", RunSterility(sixCottonDrops));

        // Single Severe breaches: ST-1 (Undraped Mayo), ST-2 (Instrument Floor Drop).
        Assert.AreEqual("ST-1", RunSterility(new List<EvaluationEvent>
        {
            Ev(7, SummaryFeedbackEngine.ViolUnsterileMayo, MatrixCriterion.Sterility, MistakeSeverity.Severe)
        }));
        Assert.AreEqual("ST-2", RunSterility(new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolFloorDrop, MatrixCriterion.Sterility, MistakeSeverity.Severe)
        }));

        // Moderate Sterility branches: ST-4 (Reused cotton), ST-5 (3+ cotton drops), ST-6 (1-2 cotton drops), ST-7 (minor), ST-8 (Optimal).
        Assert.AreEqual("ST-4", RunSterility(new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolReusedCotton, MatrixCriterion.Sterility, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("ST-5", RunSterility(new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolContaminatedCottonDrop, MatrixCriterion.Sterility, MistakeSeverity.Moderate)
        }, cottonDrops: 3));
        Assert.AreEqual("ST-6", RunSterility(new List<EvaluationEvent>
        {
            Ev(2, SummaryFeedbackEngine.ViolContaminatedCottonDrop, MatrixCriterion.Sterility, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("ST-7", RunSterility(new List<EvaluationEvent>
        {
            Ev(2, "Custom_Sterility_Slip", MatrixCriterion.Sterility, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("ST-8", RunSterility(new List<EvaluationEvent>()));
    }

    [Test]
    public void Tree2_Sequence_ResolvesAllPriorityBranches()
    {
        string RunSequence(List<EvaluationEvent> evs)
        {
            var m = DecisionMatrixEvaluator.Evaluate(Config(), evs, 100f);
            var report = SummaryFeedbackEngine.GenerateReport(m, evs, null);
            return report.GetPillar(MatrixCriterion.Sequence).triggeredRuleId;
        }

        var sixSeq = new List<EvaluationEvent>();
        for (int i = 0; i < 6; i++)
            sixSeq.Add(Ev(3, SummaryFeedbackEngine.ViolOutOfOrderStroke, MatrixCriterion.Sequence, MistakeSeverity.Moderate));
        Assert.AreEqual("SQ-1", RunSequence(sixSeq));

        Assert.AreEqual("SQ-2", RunSequence(new List<EvaluationEvent>
        {
            Ev(1, SummaryFeedbackEngine.ViolToolBeforeConsent, MatrixCriterion.Sequence, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("SQ-3", RunSequence(new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolOutOfOrderStroke, MatrixCriterion.Sequence, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("SQ-4", RunSequence(new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolWrongAntiseptic, MatrixCriterion.Sequence, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("SQ-5", RunSequence(new List<EvaluationEvent>
        {
            Ev(6, SummaryFeedbackEngine.ViolOutOfOrderDrape, MatrixCriterion.Sequence, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("SQ-6", RunSequence(new List<EvaluationEvent>
        {
            Ev(2, "Custom_Sequence_Slip", MatrixCriterion.Sequence, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("SQ-7", RunSequence(new List<EvaluationEvent>()));
    }

    [Test]
    public void Tree2_Technique_ResolvesAllPriorityBranches()
    {
        string RunTechnique(List<EvaluationEvent> evs, int cottonDrops = 0)
        {
            var m = DecisionMatrixEvaluator.Evaluate(Config(), evs, 100f);
            var report = SummaryFeedbackEngine.GenerateReport(m, evs, null, cottonDrops);
            return report.GetPillar(MatrixCriterion.Technique).triggeredRuleId;
        }

        var sixTech = new List<EvaluationEvent>();
        for (int i = 0; i < 6; i++)
            sixTech.Add(Ev(3, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate));
        Assert.AreEqual("TE-1", RunTechnique(sixTech));

        Assert.AreEqual("TE-2", RunTechnique(new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        }, cottonDrops: 1));
        Assert.AreEqual("TE-3", RunTechnique(new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("TE-4", RunTechnique(new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolForcepsTransfer, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("TE-5", RunTechnique(new List<EvaluationEvent>
        {
            Ev(2, SummaryFeedbackEngine.ViolWrongWashingArea, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("TE-6", RunTechnique(new List<EvaluationEvent>
        {
            Ev(6, SummaryFeedbackEngine.ViolOneHandedDrape, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("TE-7", RunTechnique(new List<EvaluationEvent>
        {
            Ev(7, SummaryFeedbackEngine.ViolIncorrectTableSlot, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("TE-8", RunTechnique(new List<EvaluationEvent>
        {
            Ev(7, "Custom_Technique_Slip", MatrixCriterion.Technique, MistakeSeverity.Moderate)
        }));
        Assert.AreEqual("TE-9", RunTechnique(new List<EvaluationEvent>()));
    }

    [Test]
    public void Tree3_CrossPillarTakeaway_ResolvesAll7CompoundRules()
    {
        // KP-1: Any CRITICAL breach
        var kp1Events = new List<EvaluationEvent>
        {
            Ev(7, SummaryFeedbackEngine.ViolUnsterileMayo, MatrixCriterion.Sterility, MistakeSeverity.Severe)
        };
        var kp1 = SummaryFeedbackEngine.GenerateReport(
            DecisionMatrixEvaluator.Evaluate(Config(), kp1Events, 100f), kp1Events,
            SummaryFeedbackEngine.EvaluateCommunication(100f, 100f, 100f, 100f));
        Assert.AreEqual("KP-1", kp1.keyTakeawayRuleId);

        // KP-2: Compound Sterility <= 50 (3 moderate) AND Technique <= 50 (3 moderate), zero CRITICAL
        var kp2Events = new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolReusedCotton, MatrixCriterion.Sterility, MistakeSeverity.Moderate),
            Ev(3, SummaryFeedbackEngine.ViolReusedCotton, MatrixCriterion.Sterility, MistakeSeverity.Moderate),
            Ev(5, SummaryFeedbackEngine.ViolReusedCotton, MatrixCriterion.Sterility, MistakeSeverity.Moderate),
            Ev(3, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate),
            Ev(3, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate),
            Ev(5, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        };
        var kp2 = SummaryFeedbackEngine.GenerateReport(
            DecisionMatrixEvaluator.Evaluate(Config(), kp2Events, 90f), kp2Events,
            SummaryFeedbackEngine.EvaluateCommunication(90f, 90f, 90f, 90f));
        Assert.AreEqual("KP-2", kp2.keyTakeawayRuleId);

        // KP-3: Technical >= 75 AND Communication < 80 (Suboptimal, non-critical)
        var kp3Events = new List<EvaluationEvent>
        {
            Ev(2, SummaryFeedbackEngine.ViolContaminatedCottonDrop, MatrixCriterion.Sterility, MistakeSeverity.Moderate)
        };
        var kp3 = SummaryFeedbackEngine.GenerateReport(
            DecisionMatrixEvaluator.Evaluate(Config(), kp3Events, 65f), kp3Events,
            SummaryFeedbackEngine.EvaluateCommunication(65f, 65f, 65f, 65f));
        Assert.AreEqual("KP-3", kp3.keyTakeawayRuleId);

        // KP-4: Communication >= 80 AND (Sterility <= 50 OR Technique <= 50)
        var kp4Events = new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate),
            Ev(3, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate),
            Ev(5, SummaryFeedbackEngine.ViolReverseWipe, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        };
        var kp4 = SummaryFeedbackEngine.GenerateReport(
            DecisionMatrixEvaluator.Evaluate(Config(), kp4Events, 95f), kp4Events,
            SummaryFeedbackEngine.EvaluateCommunication(95f, 95f, 95f, 95f));
        Assert.AreEqual("KP-4", kp4.keyTakeawayRuleId);

        // KP-5: Sequence <= 50 AND Technique >= 75 (with Sterility >= 75)
        var kp5Events = new List<EvaluationEvent>
        {
            Ev(3, SummaryFeedbackEngine.ViolOutOfOrderStroke, MatrixCriterion.Sequence, MistakeSeverity.Moderate),
            Ev(3, SummaryFeedbackEngine.ViolOutOfOrderStroke, MatrixCriterion.Sequence, MistakeSeverity.Moderate),
            Ev(5, SummaryFeedbackEngine.ViolOutOfOrderStroke, MatrixCriterion.Sequence, MistakeSeverity.Moderate)
        };
        var kp5 = SummaryFeedbackEngine.GenerateReport(
            DecisionMatrixEvaluator.Evaluate(Config(), kp5Events, 95f), kp5Events,
            SummaryFeedbackEngine.EvaluateCommunication(95f, 95f, 95f, 95f));
        Assert.AreEqual("KP-5", kp5.keyTakeawayRuleId);

        // KP-6: All 4 pillars Optimal (and strictly observational / ethics-safe)
        var kp6 = SummaryFeedbackEngine.GenerateReport(
            DecisionMatrixEvaluator.Evaluate(Config(), new List<EvaluationEvent>(), 100f), new List<EvaluationEvent>(),
            SummaryFeedbackEngine.EvaluateCommunication(100f, 100f, 100f, 100f));
        Assert.AreEqual("KP-6", kp6.keyTakeawayRuleId);
        Assert.IsFalse(kp6.keyClinicalTakeaway.Contains("well-prepared"));

        // KP-7: Default (isolated minor deviations across pillars, Comm Optimal, all tech >= 75)
        var kp7Events = new List<EvaluationEvent>
        {
            Ev(2, SummaryFeedbackEngine.ViolWrongWashingArea, MatrixCriterion.Technique, MistakeSeverity.Moderate)
        };
        var kp7 = SummaryFeedbackEngine.GenerateReport(
            DecisionMatrixEvaluator.Evaluate(Config(), kp7Events, 95f), kp7Events,
            SummaryFeedbackEngine.EvaluateCommunication(95f, 95f, 95f, 95f));
        Assert.AreEqual("KP-7", kp7.keyTakeawayRuleId);
    }
}
