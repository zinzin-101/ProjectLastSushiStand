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
            //Preconditions.Add("isHealthLow", true);
            Preconditions.Add("inShootingRange", true);
            Effects.Add("inCover", true);

            cost = 1.0f;
        }

        public override bool IsValid(EnemyBrain brain)
        {
            if (!brain.useCover) return false;

            if (brain.WorldState["isHealthLow"])
                cost = 0.2f;
            else
                cost = 1.5f;

            return brain.WorldState["seePlayer"];
        }

        public override void PlanAction(EnemyBrain brain)
        {
            brain.EvaluatedCoverSelection();
        }

        public override bool Execute(EnemyBrain brain)
        {
            print("taking cover");

            if (brain.targetCover == null)
            {
                return true;
            }

            brain.enemyRef.agent.stoppingDistance = 0f;
            brain.enemyRef.agent.SetDestination(brain.targetCover.position);

            if (brain.IsDebugging) print("taking cover at: " + brain.targetCover.name);

            if (brain.selectCover || Vector3.Distance(brain.transform.position, brain.targetCover.position) <= 1.1f)
            {
                brain.direction.LookAtTarget();
                brain.enemyShooter.Shoot();
                return true;
            }

            return false;
        }

        public override void ResetAction() { }
    }

}