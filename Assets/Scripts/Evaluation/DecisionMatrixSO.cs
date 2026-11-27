using System;
using System.Collections.Generic;
using UnityEngine;

// Inspector-editable Decision Matrix configuration (weights, severities, step applicability, and violation rules).
[CreateAssetMenu(fileName = "DecisionMatrix", menuName = "VR Simulator/Decision Matrix")]
public class DecisionMatrixSO : ScriptableObject
{
    [Serializable]
    public class StepRow
    {
        public string stepName;
        [Tooltip("Uncheck to mark this cell N/A unless a violation occurs in this step.")]
        public bool sterility = true;
        public bool sequence = true;
        public bool technique = true;
        public bool communication;
    }

    [Serializable]
    public class ViolationRule
    {
        public ClinicalViolationType violationType;
        public MatrixCriterion criterion;
        public MistakeSeverity severity = MistakeSeverity.Moderate;
        [TextArea(1, 3)]
        [Tooltip("Recommended corrective technique for this violation.")]
        public string correctTechnique;
    }

    [Header("Criterion Weights (WSM)")]
    [Range(0f, 1f)] public float sterilityWeight = 0.35f;
    [Range(0f, 1f)] public float sequenceWeight = 0.25f;
    [Range(0f, 1f)] public float techniqueWeight = 0.25f;
    [Range(0f, 1f)] public float communicationWeight = 0.15f;

    [Header("Cell Deduction Weights")]
    public float moderateDeduction = 25f;
    public float severeDeduction = 50f;

    [Header("Step Applicability (Steps 1-7)")]
    public List<StepRow> steps = CreatePlaceholderRows();

    [Tooltip("Step whose Communication cell uses the Step 1 phrase-board score.")]
    public int communicationStep = 1;

    [Header("Violation Mapping")]
    public List<ViolationRule> violationRules = CreatePlaceholderRules();

    private static List<ViolationRule> cachedDefaultRules;

    // Falls back to built-in defaults if an older asset omits a newer enum value.
    public bool TryGetRule(ClinicalViolationType type, out ViolationRule rule)
    {
        rule = violationRules != null ? violationRules.Find(r => r.violationType == type) : null;
        if (rule != null) return true;

        if (cachedDefaultRules == null) cachedDefaultRules = CreatePlaceholderRules();
        rule = cachedDefaultRules.Find(r => r.violationType == type);
        return rule != null;
    }

    public DecisionMatrixConfig ToConfig(SimulationScoringRubricSO rubric = null)
    {
        var config = new DecisionMatrixConfig
        {
            criterionWeights = new[] { sterilityWeight, sequenceWeight, techniqueWeight, communicationWeight },
            moderateDeduction = moderateDeduction,
            severeDeduction = severeDeduction,
            communicationStep = communicationStep,
            stepNames = steps.ConvertAll(s => s.stepName).ToArray(),
            applicable = new bool[steps.Count, DecisionMatrixConfig.CriterionCount]
        };
        for (int i = 0; i < steps.Count; i++)
        {
            config.applicable[i, 0] = steps[i].sterility;
            config.applicable[i, 1] = steps[i].sequence;
            config.applicable[i, 2] = steps[i].technique;
            config.applicable[i, 3] = steps[i].communication;
        }
        if (rubric != null)
        {
            config.passThreshold = rubric.passThresholdScore;
            config.honorsThreshold = rubric.honorsThresholdScore;
        }
        return config;
    }

    [ContextMenu("Reset To Default Values")]
    private void ResetToPlaceholder()
    {
        sterilityWeight = 0.35f; sequenceWeight = 0.25f; techniqueWeight = 0.25f; communicationWeight = 0.15f;
        moderateDeduction = 25f; severeDeduction = 50f;
        communicationStep = 1;
        steps = CreatePlaceholderRows();
        violationRules = CreatePlaceholderRules();
    }

    private static List<StepRow> CreatePlaceholderRows()
    {
        var rows = new List<StepRow>();
        var a = DecisionMatrixConfig.PlaceholderApplicability;
        for (int i = 0; i < a.GetLength(0); i++)
        {
            rows.Add(new StepRow
            {
                stepName = DecisionMatrixConfig.PlaceholderStepNames[i],
                sterility = a[i, 0], sequence = a[i, 1], technique = a[i, 2], communication = a[i, 3]
            });
        }
        return rows;
    }

    private static List<ViolationRule> CreatePlaceholderRules()
    {
        ViolationRule R(ClinicalViolationType t, MatrixCriterion c, MistakeSeverity s, string fix) =>
            new ViolationRule { violationType = t, criterion = c, severity = s, correctTechnique = fix };

        const MatrixCriterion St = MatrixCriterion.Sterility, Sq = MatrixCriterion.Sequence,
                              Te = MatrixCriterion.Technique, Co = MatrixCriterion.Communication;
        const MistakeSeverity Mod = MistakeSeverity.Moderate, Sev = MistakeSeverity.Severe;

        return new List<ViolationRule>
        {
            R(ClinicalViolationType.Suboptimal_Dialogue, Co, Mod, "Introduce yourself as a student nurse, verify the patient's identity and explain each sensation before starting."),
            R(ClinicalViolationType.Inadequate_Dialogue, Co, Sev, "Obtain valid informed consent with a professional, empathetic and clear explanation of the procedure."),
            R(ClinicalViolationType.Tool_Handled_Before_Consent, Sq, Mod, "Talk to the mother and obtain informed consent before handling any instrument."),
            R(ClinicalViolationType.Reverse_Wipe_Direction, Te, Mod, "Wipe from top to bottom (anterior to posterior) only."),
            R(ClinicalViolationType.Out_Of_Order_Stroke, Sq, Mod, "Follow the 9-stroke anatomical sequence, one stroke at a time."),
            R(ClinicalViolationType.Reused_Cotton_Ball, St, Mod, "Use one fresh cotton ball per stroke and discard it in the waste basin."),
            R(ClinicalViolationType.One_Handed_Drape_Violation, Te, Mod, "Grab and unfold the sterile linen with both hands before placing it."),
            R(ClinicalViolationType.Out_Of_Order_Drape, Sq, Mod, "Drape in order: 1. Under buttocks, 2. Abdomen, then left or right leg (either order), and finally the Mayo stand."),
            R(ClinicalViolationType.Incorrect_Table_Slot, Te, Mod, "Place each instrument in its designated Mayo table slot."),
            R(ClinicalViolationType.Unsterile_Mayo_Placement_Violation, St, Sev, "Drape the Mayo stand with sterile linen before placing instruments on it."),
            R(ClinicalViolationType.Floor_Drop_Instrument, St, Sev, "Keep sterile instruments over the sterile field; replace any dropped instrument before continuing."),
            R(ClinicalViolationType.Contaminated_Drop_Outside_Basin, St, Mod, "Discard cotton balls directly into the waste basin after each stroke."),
            R(ClinicalViolationType.Forceps_Transfer_Error, Te, Mod, "Take cotton from the jar with the Pickup forceps only, transfer it to the Handling forceps, and wipe with the Handling forceps."),
            R(ClinicalViolationType.Wrong_Washing_Area, Te, Mod, "Pour warm water only over the perineal area from front to back (not onto the thighs, legs, or abdomen)."),
            R(ClinicalViolationType.Wrong_Antiseptic_Solution, Sq, Mod, "Use 7.5% Iodine Scrub first, rinse thoroughly with water, then apply 10% Iodine Paint."),
        };
    }
}
