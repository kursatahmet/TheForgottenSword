// Component that picks a combo sequence at random from the predefined sequences and reports the
// chosen sequence step by step to the BossCombatHandler.

using UnityEngine;

public class BossComboHandler : MonoBehaviour
{
    [Header("Combo Sequences")]
    [Tooltip("The predefined combo sequences the boss can pick from at random")]
    [SerializeField] private BossComboSequenceSO[] sequences;

    private BossComboSequenceSO currentSequence;
    private int stepIndex;

    /// <summary>
    /// Returns the next attack type in the current combo. If the combo has finished or none has
    /// been selected yet, it picks a new combo at random from the sequences and starts from it.
    /// </summary>
    public AttackType GetNextAttack()
    {
        if (currentSequence == null || stepIndex >= currentSequence.Attacks.Length)
            PickNewSequence();

        if (currentSequence == null || currentSequence.Attacks.Length == 0)
            return AttackType.None;

        AttackType attack = currentSequence.Attacks[stepIndex];
        stepIndex++;
        return attack;
    }

    private void PickNewSequence()
    {
        if (sequences == null || sequences.Length == 0)
        {
            currentSequence = null;
            return;
        }

        currentSequence = sequences[Random.Range(0, sequences.Length)];
        stepIndex = 0;
    }
}
