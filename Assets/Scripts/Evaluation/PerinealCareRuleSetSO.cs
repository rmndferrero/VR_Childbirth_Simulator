using System;
using System.Collections.Generic;
using UnityEngine;

// Inspector-editable rule set for PerinealRuleEngine. Falls back to PerinealRuleConfig.CreateDefault() if unassigned.
[CreateAssetMenu(fileName = "PerinealCareRuleSet", menuName = "VR Simulator/Perineal Care Rule Set")]
public class PerinealCareRuleSetSO : ScriptableObject
{
    [Header("Hint Threshold")]
    [Min(1)]
    [Tooltip("Failed attempts on the current stage before the visual hint appears.")]
    public int mistakesRequiredForHint = 3;

    [Header("Clean-to-Dirty Stage Rules")]
    [Tooltip("Stages in clinical order. Paired zones in stages 2-4 can be cleaned in either order.")]
    public List<PerinealStageRule> stageRules = new List<PerinealStageRule>();

    [Header("Per-Zone Direction Rules")]
    public List<PerinealZoneRuleConfig> zoneRules = new List<PerinealZoneRuleConfig>();

    private void Reset()
    {
        LoadClinicalDefaults();
    }

    private void OnValidate()
    {
        if (mistakesRequiredForHint < 1)
        {
            mistakesRequiredForHint = 1;
        }
    }

    [ContextMenu("Load Default 9-Stroke Clinical Rules")]
    public void LoadClinicalDefaults()
    {
        PerinealRuleConfig defaults = PerinealRuleConfig.CreateDefault();
        mistakesRequiredForHint = defaults.mistakesRequiredForHint;
        stageRules = defaults.stages != null
            ? new List<PerinealStageRule>(defaults.stages)
            : new List<PerinealStageRule>();
        zoneRules = defaults.zones != null
            ? new List<PerinealZoneRuleConfig>(defaults.zones)
            : new List<PerinealZoneRuleConfig>();
    }

    public PerinealRuleConfig ToConfig()
    {
        PerinealRuleConfig fallback = PerinealRuleConfig.CreateDefault();
        return new PerinealRuleConfig
        {
            mistakesRequiredForHint = Mathf.Max(1, mistakesRequiredForHint),
            stages = stageRules != null && stageRules.Count > 0 ? stageRules.ToArray() : fallback.stages,
            zones = zoneRules != null && zoneRules.Count > 0 ? zoneRules.ToArray() : fallback.zones
        };
    }
}
