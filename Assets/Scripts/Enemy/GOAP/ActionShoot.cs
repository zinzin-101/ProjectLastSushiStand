using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class ActionShoot : GOAPAction
    {
        private void Awake()
        {
            Preconditions.Add("inShootingRange", true);
            Effects.Add("playerDead", true);

            cost = 3f;
        }

        public override bool IsValid(EnemyBrain brain)
        {
            return brain.WorldState["inShootingRange"];
        }

        public override void PlanAction(EnemyBrain brain) { }

        public override bool Execute(EnemyBrain brain)
        {
            brain.direction.LookAtTarget();
            brain.enemyShooter.Shoot();

            if (brain.IsDebugging) print("shooting");

            if (brain.useCover)
                return !brain.WorldState["inCover"];
            return !brain.WorldState["inShootingRange"];
        }

        public override void ResetAction() { }

        public override float GetCost(EnemyBrain brain, Dictionary<string, bool> simulatedState)
        {
            if (!brain.useCover) return 3f;
            bool willBeInCover = simulatedState.ContainsKey("inCover") && simulatedState["inCover"];
            return willBeInCover ? 2f : 50f;
        }
    }
}