using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace Enemy
{
    public class GOAPPlanner
    {
        private class Node
        {
            public Node parent;
            public float runningCost;
            public Dictionary<string, bool> state;
            public GOAPAction action;

            public Node(Node parent, float runningCost, Dictionary<string, bool> state, GOAPAction action)
            {
                this.parent = parent;
                this.runningCost = runningCost;
                this.state = new Dictionary<string, bool>(state);
                this.action = action;
            }
        }

        public Queue<GOAPAction> Plan(EnemyBrain agent, List<GOAPAction> availableActions, Dictionary<string, bool> worldState, Dictionary<string, bool> goal)
        {
            //UnityEngine.MonoBehaviour.print("planning enter");

            List<Node> openList = new List<Node>();
            Node root = new Node(null, 0, worldState, null);
            openList.Add(root);

            List<Node> successNodes = new List<Node>();
            HashSet<string> visited = new HashSet<string>();

            while (openList.Count > 0)
            {
                // sort by cost
                openList.Sort((x, y) => x.runningCost.CompareTo(y.runningCost));
                Node current = openList[0];
                openList.RemoveAt(0);

                string stateKey = string.Join(",", current.state.Select(kv => $"{kv.Key}={kv.Value}"));
                if (visited.Contains(stateKey)) continue;
                visited.Add(stateKey);

                if (InState(goal, current.state))
                {
                    //UnityEngine.MonoBehaviour.print("adding node");
                    successNodes.Add(current);
                    break;
                }

                foreach (GOAPAction action in availableActions)
                {
                    if (InState(action.Preconditions, current.state))
                    {
                        Dictionary<string, bool> newState = new Dictionary<string, bool>(current.state);
                        foreach (var effect in action.Effects)
                        {
                            newState[effect.Key] = effect.Value;
                        }

                        Node nextNode = new Node(current, current.runningCost + action.GetCost(agent, current.state), newState, action);
                        openList.Add(nextNode);
                    }
                }
            }

            if (successNodes.Count == 0) return null;

            //UnityEngine.MonoBehaviour.print("success node != 0");

            Node cheapestNode = successNodes[0];
            List<GOAPAction> resultPath = new List<GOAPAction>();

            while (cheapestNode != null)
            {
                if (cheapestNode.action != null)
                {
                    resultPath.Insert(0, cheapestNode.action); // Insert at beginning to reverse order
                }
                cheapestNode = cheapestNode.parent;
            }

            //UnityEngine.MonoBehaviour.print("valid queue");
            return new Queue<GOAPAction>(resultPath);
        }

        private bool InState(Dictionary<string, bool> keys, Dictionary<string, bool> state)
        {
            foreach (var key in keys)
            {
                if (!state.ContainsKey(key.Key) || state[key.Key] != key.Value)
                {
                    return false;
                }
            }
            return true;
        }
    }
}