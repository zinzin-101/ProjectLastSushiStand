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
            // 1. MOVEMENT: Calculate and navigate to a position away from the player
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

            // 2. ROTATION & COMBAT: Face the player and fire backwards/sideways
            if (brain.WorldState["seePlayer"])
            {
                // Disable auto-rotation so the agent doesn't snap face-forward toward its running destination
                brain.enemyRef.agent.updateRotation = false;

                // Force visual orientation toward the player
                brain.direction.LookAtTarget();

                // Keep pressure on the player by shooting
                brain.enemyShooter.Shoot();
            }
            else
            {
                // Re-enable auto-rotation if we lose sight, so they sprint forward naturally
                brain.enemyRef.agent.updateRotation = true;
            }

            if (brain.IsDebugging) print("fleeing and shooting at player!");

            // The action completes when the enemy successfully breaks line of sight
            return !brain.WorldState["seePlayer"];
        }

        public override void ResetAction()
        {
            // Clean up: Ensure we restore the NavMeshAgent's standard rotation control when exiting this action
            // This prevents other actions (like MoveToPlayer) from breaking their rotational alignment
            if (GetComponent<EnemyBrain>()?.enemyRef?.agent != null)
            {
                GetComponent<EnemyBrain>().enemyRef.agent.updateRotation = true;
            }
        }

        public override float GetCost(EnemyBrain brain, Dictionary<string, bool> simulatedState)
        {
            // Safeguard against missing component/division-by-zero errors
            if (brain.EnemyHP == null || brain.EnemyHP.InitHP <= 0) return cost;

            return 1.0f * brain.EnemyHP.MaxHp / brain.EnemyHP.InitHP;
        }
    }
}