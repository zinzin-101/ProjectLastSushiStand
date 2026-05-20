using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class EnemyBrain : MonoBehaviour
    {
        [Header("References")]
        public GameObject player;
        private PlayerStatus playerStat;
        public EnemyRef enemyRef;
        public EnemyShooter enemyShooter;
        public EnemyDirection direction;
        [SerializeField] private EnemyHp enemyHp;
        public EnemyHp EnemyHP => enemyHp;
        public ListCover coverList;
        public Transform center;

        [Header("Sensory Settings")]
        [SerializeField] public float shootingDistance = 8f;
        [SerializeField] public float followDistance = 0f;
        [SerializeField] public float viewDistance = 0f;
        [SerializeField] public float maxFollowTime = 3f;
        [SerializeField] public int speedMovement = 8;
        [SerializeField] public bool useCover = false;

        // GOAP State Tracking
        public Dictionary<string, bool> WorldState { get; private set; } = new Dictionary<string, bool>();
        public Dictionary<string, bool> Goals { get; private set; } = new Dictionary<string, bool>();

        [HideInInspector] public Transform targetCover;
        [HideInInspector] public Vector3 coverMask;
        [HideInInspector] public bool selectCover = false;

        private float followTime;
        private List<GOAPAction> availableActions = new List<GOAPAction>();
        private Queue<GOAPAction> currentPlan = new Queue<GOAPAction>();
        private GOAPAction currentAction;

        private GOAPPlanner planner = new GOAPPlanner();

        // debugging
        [SerializeField] public bool IsDebugging = false;

        private void Awake()
        {
            enemyRef = GetComponent<EnemyRef>();
            enemyShooter = GetComponentInChildren<EnemyShooter>();
            enemyHp = GetComponentInChildren<EnemyHp>();
            direction = GetComponentInChildren<EnemyDirection>();
            coverList = FindAnyObjectByType<ListCover>();

            PlayerMovement playerScript = FindFirstObjectByType<PlayerMovement>();
            if (playerScript != null) player = playerScript.gameObject;
            playerStat = player.GetComponent<PlayerStatus>();

            // Automatically look for all GOAP action components configured on this GameObject
            availableActions.AddRange(GetComponents<GOAPAction>());

            // Initialize World State Keys to prevent KeyNotFound exceptions during validation loops
            WorldState["seePlayer"] = false;
            WorldState["inShootingRange"] = false;
            WorldState["inCover"] = false;
            WorldState["useCoverConfig"] = useCover;
            WorldState["playerDead"] = false;
            WorldState["isHealthLow"] = false;
        }

        private void Start()
        {
            enemyRef.agent.speed = speedMovement;

            // Define our foundational ultimate motivation
            Goals.Add("playerDead", true);
        }

        private void Update()
        {
            if (IsDebugging)
            {
                string debugString = "";
                debugString += $"seePlayer: {WorldState["seePlayer"]}, ";
                debugString += $"inShootingRange: {WorldState["inShootingRange"]}, ";
                debugString += $"inCover: {WorldState["inCover"]}, ";
                debugString += $"useCoverConfig: {WorldState["useCoverConfig"]}, ";
                debugString += $"playerDead: {WorldState["playerDead"]}, ";
                debugString += $"isHealthLow: {WorldState["isHealthLow"]}";
                print(debugString);
            }
        }

        private void FixedUpdate()
        {
            UpdateSensoryState();

            if (currentAction != null)
            {
                if (!currentAction.IsValid(this))
                {
                    print($"{currentAction.GetType().Name} became invalid mid-execution! Forcing Replan.");
                    CancelCurrentPlan();
                    return;
                }

                if (currentAction.Execute(this))
                {
                    currentAction.ResetAction();

                    if (currentPlan.Count > 0)
                    {
                        currentAction = currentPlan.Dequeue();
                        currentAction.PlanAction(this);
                    }
                    else
                    {
                        currentAction = null;
                    }
                }
            }
            else
            {
                Replan();
            }
        }

        private void UpdateSensoryState()
        {
            if (player == null) return;

            bool wasHealthLow = WorldState["isHealthLow"];
            WorldState["isHealthLow"] = enemyHp != null && (enemyHp.MaxHp < (enemyHp.InitHP / 2));

            // Dynamic Goal Re-assignment
            if (WorldState["isHealthLow"] && !wasHealthLow)
            {
                // Swap motivation from killing to surviving/escaping
                Goals.Clear();
                Goals.Add("seePlayer", false);

                // Force a replan so the agent abandons its current attack run
                CancelCurrentPlan();
            }
            else if (!WorldState["isHealthLow"] && wasHealthLow)
            {
                // If healed, go back to attacking
                Goals.Clear();
                Goals.Add("playerDead", true);
                CancelCurrentPlan();
            }

            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

            if (distanceToPlayer <= viewDistance)
            {
                followTime = maxFollowTime;
            }
            else if (followTime > 0)
            {
                followTime -= Time.fixedDeltaTime;
            }

            bool playerIsNear = (distanceToPlayer <= viewDistance || followTime > 0);

            WorldState["seePlayer"] = playerIsNear;
            WorldState["inShootingRange"] = distanceToPlayer <= shootingDistance;
            WorldState["useCoverConfig"] = useCover;
            WorldState["playerDead"] = !playerStat.IsPlayerAlive;

            WorldState["isHealthLow"] = enemyHp != null && (enemyHp.MaxHp < (enemyHp.InitHP / 2));

            bool distanceCheck = (targetCover != null) && (Vector3.Distance(transform.position, targetCover.position) <= 1.1f);
            WorldState["inCover"] = distanceCheck || selectCover;
        }

        private void Replan()
        {
            Queue<GOAPAction> newPlan = planner.Plan(this, availableActions, WorldState, Goals);

            if (newPlan != null && newPlan.Count > 0)
            {
                currentPlan = newPlan;
                currentAction = currentPlan.Dequeue();
                currentAction.PlanAction(this);
                print($"goap path with {currentPlan.Count + 1} steps starting with {currentAction.GetType().Name}");
            }
            else
            {
                print("no valid goap path");
            }
        }

        public void CancelCurrentPlan()
        {
            if (currentAction != null) currentAction.ResetAction();
            currentPlan.Clear();
            currentAction = null;
        }

        public void EvaluatedCoverSelection()
        {
            if (coverList == null || player == null) return;
            Cover thisCover = coverList.UpdataNearestCover(transform.position);
            if (thisCover == null) return;
            targetCover = thisCover.UpdataNearestCover(transform.position);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(coverMask, 0.5f);
        }
    }
}