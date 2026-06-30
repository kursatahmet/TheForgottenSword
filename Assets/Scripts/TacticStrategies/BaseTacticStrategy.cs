using UnityEngine;

public abstract class BaseTacticStrategy : ScriptableObject
{
    public abstract void Execute(SquadController squad);

    public virtual void OnSquadEnter(SquadController squad) { }
    public virtual void OnSquadExit(SquadController squad) { }
}
