using UnityEngine;

namespace Enemy
{
    public class ActionShoot : GOAPAction
    {
        private void Awake()
        {
            Preconditions.Add("inShootingRange", true);
            Effects.Add("playerDead", true);

            cost = 3f; // Slightly higher base weight unless tactical alternatives (Cover) are exhausted
        }

        public override bool IsValid(EnemyBrain brain)
        {
            bool coverConditionsMet = !brain.useCover || brain.WorldState["inCover"];
            return brain.WorldState["inShootingRange"] && coverConditionsMet;
        }

        public override void PlanAction(EnemyBrain brain) { }

        public override bool Execute(EnemyBrain brain)
        {
            brain.direction.LookAtTarget();
            brain.enemyShooter.Shoot();

            if (brain.IsDebugging) print("shooting");

            return false;
        }

        public override void ResetAction() { }
    }
}