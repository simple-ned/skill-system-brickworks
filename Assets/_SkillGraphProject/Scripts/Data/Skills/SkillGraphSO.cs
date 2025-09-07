using System.Collections.Generic;
using UnityEngine;

namespace SkillGraphProject.Data.Skills
{
    [CreateAssetMenu(fileName = "SkillGraph", menuName = "SkillGraphProject/SkillGraphSO")]
    public class SkillGraphSO : ScriptableObject
    {
        [SerializeField] private int baseSkillId;
        [SerializeField] private List<SkillGraphNode> skillGraph;

        public int BaseSkillId => baseSkillId;
        public List<SkillGraphNode> SkillGraph => skillGraph;

#if UNITY_EDITOR
#region Validation
        private void OnValidate()
        {
            ValidateGraph();
        }

        [ContextMenu("Validate Skill Graph")]
        public void ValidateGraph()
        {
            if (!ValidateGraphListIsNotNull())
            {
                return;
            }

            BuildIdSetAndCollectDuplicates(out var idSet, out var duplicates);
            LogDuplicateIdsIfAny(duplicates);

            ValidateBaseSkillPresence(idSet);

            var nodeById = BuildNodeByIdDictionary();

            foreach (var node in skillGraph)
            {
                if (!ValidateNeighborsListNotNull(node))
                {
                    continue;
                }

                var neighbors = new HashSet<int>(node.Neigboors);

                ValidateNoSelfLoop(node.SkillId, neighbors);
                ValidateUnknownNeighbors(node.SkillId, neighbors, idSet);
                ValidateBidirectionalEdges(node.SkillId, neighbors, nodeById);

                if (node.SkillId != baseSkillId)
                {
                    ValidateReachabilityFromNodeToBase(node.SkillId, nodeById);
                }

                WarnDuplicateNeighborsIfAny(node.SkillId, neighbors.Count, node.Neigboors.Count);
            }

            ValidateIsolatedNodesExceptBase();

            Debug.Log("SkillGraphSO: Graph validation finished");
        }

        private bool ValidateGraphListIsNotNull()
        {
            if (skillGraph == null)
            {
                Debug.LogError("SkillGraphSO: skillGraph list is null");
                return false;
            }
            return true;
        }

        private void BuildIdSetAndCollectDuplicates(out HashSet<int> idSet, out HashSet<int> duplicates)
        {
            idSet = new HashSet<int>();
            duplicates = new HashSet<int>();

            foreach (var node in skillGraph)
            {
                if (!idSet.Add(node.SkillId))
                {
                    duplicates.Add(node.SkillId);
                }
            }
        }

        private void LogDuplicateIdsIfAny(HashSet<int> duplicates)
        {
            if (duplicates.Count > 0)
            {
                Debug.LogError($"SkillGraphSO: Duplicate SkillId(s) detected: {string.Join(", ", duplicates)}");
            }
        }

        private void ValidateBaseSkillPresence(HashSet<int> idSet)
        {
            if (!idSet.Contains(baseSkillId))
            {
                Debug.LogError($"SkillGraphSO: baseSkillId {baseSkillId} is not present in the graph nodes");
            }
        }

        private Dictionary<int, SkillGraphNode> BuildNodeByIdDictionary()
        {
            var nodeById = new Dictionary<int, SkillGraphNode>();
            foreach (var node in skillGraph)
            {
                if (!nodeById.ContainsKey(node.SkillId))
                {
                    nodeById.Add(node.SkillId, node);
                }
            }
            return nodeById;
        }

        private bool ValidateNeighborsListNotNull(SkillGraphNode node)
        {
            if (node.Neigboors == null)
            {
                Debug.LogError($"SkillGraphSO: Node {node.SkillId} has null neighbors list");
                return false;
            }
            return true;
        }

        private void ValidateNoSelfLoop(int nodeId, HashSet<int> neighbors)
        {
            if (neighbors.Contains(nodeId))
            {
                Debug.LogError($"SkillGraphSO: Node {nodeId} contains a self-loop");
            }
        }

        private void ValidateUnknownNeighbors(int nodeId, HashSet<int> neighbors, HashSet<int> idSet)
        {
            foreach (var neighborId in neighbors)
            {
                if (!idSet.Contains(neighborId))
                {
                    Debug.LogError($"SkillGraphSO: Node {nodeId} references unknown neighbor {neighborId}");
                }
            }
        }

        private void ValidateBidirectionalEdges(int nodeId, HashSet<int> neighbors, Dictionary<int, SkillGraphNode> nodeById)
        {
            foreach (var neighborId in neighbors)
            {
                if (!nodeById.TryGetValue(neighborId, out var neighborNode))
                {
                    continue;
                }

                var neighborHasBackLink = neighborNode.Neigboors != null && neighborNode.Neigboors.Contains(nodeId);
                if (!neighborHasBackLink)
                {
                    Debug.LogError($"SkillGraphSO: Edge {nodeId} -> {neighborId} is not bidirectional (missing {neighborId} -> {nodeId})");
                }
            }
        }

        private void ValidateReachabilityFromNodeToBase(int startNodeId, Dictionary<int, SkillGraphNode> nodeById)
        {
            var visited = new HashSet<int>();
            bool IsReachable(int currentId)
            {
                if (currentId == baseSkillId)
                {
                    return true;
                }
                if (!nodeById.TryGetValue(currentId, out var currentNode) || visited.Contains(currentId) || currentNode.Neigboors == null)
                {
                    return false;
                }
                visited.Add(currentId);
                foreach (var neighborId in currentNode.Neigboors)
                {
                    if (IsReachable(neighborId))
                    {
                        return true;
                    }
                }
                return false;
            }

            if (!IsReachable(startNodeId))
            {
                Debug.LogError($"SkillGraphSO: Node {startNodeId} is not reachable from baseSkillId {baseSkillId} (DFS check)");
            }
        }

        private void WarnDuplicateNeighborsIfAny(int nodeId, int uniqueCount, int originalCount)
        {
            if (uniqueCount != originalCount)
            {
                Debug.LogWarning($"SkillGraphSO: Node {nodeId} has duplicate neighbors; duplicates will be ignored at runtime");
            }
        }

        private void ValidateIsolatedNodesExceptBase()
        {
            foreach (var node in skillGraph)
            {
                if (node.SkillId == baseSkillId)
                {
                    continue;
                }
                if (node.Neigboors == null || node.Neigboors.Count == 0)
                {
                    Debug.LogError($"SkillGraphSO: Node {node.SkillId} has no neighbors");
                }
            }
        }

#endregion
#endif

    }
}
