// Enums defining the attack types and clash results used in the combat system.

/// <summary>
/// Player and enemy attack types.
/// </summary>
public enum AttackType
{
    None,
    Light,   // Player - light attack
    Heavy,   // Player - heavy attack
    AoE,     // Player - area attack
    Normal,  // Enemy - normal attack
    Jump     // Enemy (boss) - area damage on landing from a jump
}

/// <summary>
/// Clash results returned by the CombatResolver.
/// </summary>
public enum CombatResult
{
    None,
    Hit,            // Normal damage
    Parry,          // Enemy Normal + Player Light → parry (stun, no damage)
    CounterAttack,  // Enemy Normal + Player Heavy → counter attack (stun + damage)
    Miss            // No clash
}
