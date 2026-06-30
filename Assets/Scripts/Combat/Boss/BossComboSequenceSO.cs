// ScriptableObject holding a pre-designed combo sequence for the boss.
// Multiple instances are created and assigned to the BossComboHandler; one of them is chosen at random at runtime.

using UnityEngine;

[CreateAssetMenu(fileName = "BossComboSequence", menuName = "Combat/Boss Combo Sequence")]
public class BossComboSequenceSO : ScriptableObject
{
    [Tooltip("The attack types played in order during this combo (e.g. Normal, Normal, AoE)")]
    [SerializeField] private AttackType[] attacks;

    public AttackType[] Attacks => attacks;
}
