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
            Effects.Add("inCover", true);

            cost = 1.0f;
        }

        public override bool IsValid(EnemyBrain brain)
        {
            return brain.useCover && brain.WorldState["inShootingRange"] && !brain.WorldState["inCover"];
        }

        public override void PlanAction(EnemyBrain brain)
        {
            brain.EvaluatedCoverSelection();
        }

        public override bool Execute(EnemyBrain brain)
        {
            if (brain.targetCover == null) return true; // Fail-safes plan break

            brain.enemyRef.agent.stoppingDistance = 0f;
            brain.enemyRef.agent.SetDestination(brain.targetCover.position);

            if (brain.IsDebugging) print("taking cover");

            if (Vector3.Distance(brain.transform.position, brain.targetCover.position) <= 1.0f)
            {
                brain.direction.LookAtTarget();
                brain.enemyShooter.Shoot();
                return true; // Arrived and successfully hunkered
            }

            return false;
        }

        public override void ResetAction() { }
    }

}