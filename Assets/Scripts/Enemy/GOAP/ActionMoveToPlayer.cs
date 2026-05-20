using Enemy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class ActionMoveToPlayer : GOAPAction
    {
        private void Awake()
        {
            Preconditions.Add("seePlayer", true);
            Preconditions.Add("inShootingRange", false);
            Effects.Add("inShootingRange", true);
        }

        public override bool IsValid(EnemyBrain brain)
        {
            return brain.WorldState["seePlayer"] == true && brain.WorldState["inShootingRange"] == false;
        }

        public override void PlanAction(EnemyBrain brain) { }

        public override bool Execute(EnemyBrain brain)
        {
            brain.enemyRef.agent.stoppingDistance = brain.shootingDistance * 0.9f;
            brain.enemyRef.agent.SetDestination(brain.player.transform.position);
            brain.direction.LookAtTarget();

            if (brain.IsDebugging) print("moving to player");

            return Vector3.Distance(brain.transform.position, brain.player.transform.position) <= brain.shootingDistance;
        }

        public override void ResetAction() { }
    }
}