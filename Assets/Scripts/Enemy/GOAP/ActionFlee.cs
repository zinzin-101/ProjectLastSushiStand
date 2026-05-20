using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    public class ActionFlee : GOAPAction
    {
        [Header("Flee Settings")]
        [SerializeField] private float fleeDistance = 15f;

        private void Awake()
        {
            Preconditions.Add("isHealthLow", true);
            Preconditions.Add("seePlayer", true);

            Effects.Add("seePlayer", false);

            cost = 1f;
        }

        public override bool IsValid(EnemyBrain brain)
        {
            return brain.WorldState["isHealthLow"] && brain.WorldState["seePlayer"];
        }

        public override void PlanAction(EnemyBrain brain) { }

        public override bool Execute(EnemyBrain brain)
        {
            Vector3 directionAwayFromPlayer = (brain.transform.position - brain.player.transform.position).normalized;
            Vector3 targetFleePosition = brain.transform.position + (directionAwayFromPlayer * fleeDistance);

            if (NavMesh.SamplePosition(targetFleePosition, out NavMeshHit hit, fleeDistance, NavMesh.AllAreas))
            {
                brain.enemyRef.agent.stoppingDistance = 0f;
                brain.enemyRef.agent.SetDestination(hit.position);
            }
            else
            {
                brain.enemyRef.agent.SetDestination(targetFleePosition);
            }

            if (brain.IsDebugging) print("fleeing from player!");

            return !brain.WorldState["seePlayer"];
        }

        public override void ResetAction() { }

        public override float GetCost(EnemyBrain brain, Dictionary<string, bool> simulatedState)
        {
            return 1.0f * brain.EnemyHP.MaxHp / brain.EnemyHP.InitHP;
        }
    }
}