using Enemy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GOAPAction : MonoBehaviour
{
    public Dictionary<string, bool> Preconditions { get; } = new Dictionary<string, bool>();
    public Dictionary<string, bool> Effects { get; } = new Dictionary<string, bool>();

    [SerializeField] public float cost = 1.0f;
    public abstract void PlanAction(EnemyBrain brain);
    public abstract bool IsValid(EnemyBrain brain);
    public abstract bool Execute(EnemyBrain brain);
    public abstract void ResetAction();

    public virtual float GetCost(EnemyBrain brain, Dictionary<string, bool> simulatedState) => cost;
}
