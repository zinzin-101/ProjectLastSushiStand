using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class coverMask : MonoBehaviour 
    {
        public bool occupied = false;
        private GameObject occupyingEnemy;
        private EnemyBrain enemyBrain;

        private void OnTriggerEnter(Collider other)
        {
            if (occupyingEnemy == null && other.CompareTag("Enemy"))
            {
                //EnemyBrain brain = other.GetComponent<EnemyBrain>();
                EnemyBrain brain = other.GetComponentInParent<EnemyBrain>();
                if (brain != null)
                {
                    occupied = true;
                    occupyingEnemy = other.gameObject;
                    enemyBrain = brain;

                    // Update GOAP brain properties
                    enemyBrain.selectCover = true;

                    // Safely inject "inCover" state directly into the world state mapping
                    if (enemyBrain.WorldState.ContainsKey("inCover"))
                    {
                        enemyBrain.WorldState["inCover"] = true;
                    }
                }
            }
        }

        private void OnTriggerExit(Collider other) 
        {
            if (other.gameObject == occupyingEnemy && other.CompareTag("Enemy"))
            {
                if (enemyBrain != null)
                {
                    enemyBrain.selectCover = false;

                    if (enemyBrain.WorldState.ContainsKey("inCover"))
                    {
                        enemyBrain.WorldState["inCover"] = false;
                    }
                }

                occupied = false;
                occupyingEnemy = null;
                enemyBrain = null;
            }
        }
    }
}