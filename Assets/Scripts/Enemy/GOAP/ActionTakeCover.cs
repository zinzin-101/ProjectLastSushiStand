using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class ActionTakeCover : GOAPAction
    {
        private void Awake()
        {
            Preconditions.Add("seePlayer", true);
            Preconditions.Add("useCoverConfig", true);
            Preconditions.Add("inCover", false);
            Preconditions.Add("isHealthLow", true);
            Preconditions.Add("inShootingRange", true);
            Effects.Add("inCover", true);

            cost = 1.0f;
        }

        public override bool IsValid(EnemyBrain brain)
        {
            return brain.useCover && brain.WorldState["seePlayer"] && 
                Vector3.Distance(brain.transform.position, brain.player.transform.position) >= brain.shootingDistance;
        }

        public override void PlanAction(EnemyBrain brain)
        {
            brain.EvaluatedCoverSelection();
        }

        public override bool Execute(EnemyBrain brain)
        {
            if (brain.targetCover == null)
            {
                brain.CancelCurrentPlan();
                return false;
            }

            brain.enemyRef.agent.stoppingDistance = 0f;
            brain.enemyRef.agent.SetDestination(brain.targetCover.position);

            if (brain.IsDebugging) print("taking cover at: " + brain.targetCover.name);

            return brain.WorldState["inCover"];
        }

        public override void ResetAction() { }

        public override float GetCost(EnemyBrain brain, Dictionary<string, bool> simulatedState)
        {
            return brain.WorldState["isHealthLow"] ? 0.2f : 1.5f;
        }
    }

}