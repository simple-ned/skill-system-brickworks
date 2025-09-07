using System;
using System.Collections.Generic;
using System.Linq;
using SkillGraphProject.Data.Skills;
using VContainer;

namespace SkillGraphProject.Domain.Skills
{
    public class SkillGraph
    {
        private class Node
        {
            public bool isLearned;
            public HashSet<int> neighbors;
        }
        
        private readonly Dictionary<int, Node> skillGraph;
        private int baseSkillId;

        [Inject]
        public SkillGraph(SkillSystemConfigSO skillGraphConfig)
        {
            var config = skillGraphConfig.SkillGraph;
            baseSkillId = config.BaseSkillId;
            
            skillGraph = new Dictionary<int, Node>();
            foreach (var node in config.SkillGraph)
            {
                if (node.SkillId == baseSkillId)
                    continue;

                skillGraph.Add(node.SkillId, new Node { 
                    isLearned = false, 
                    neighbors = new HashSet<int>(node.Neigboors) 
                });
            }
        }

        private bool IfSkillIdExists(int skillId)
        {
            if (!skillGraph.ContainsKey(skillId))
            {
                UnityEngine.Debug.LogError($"SkillGraph: Provided skillId {skillId} is not in the graph");
                return false;
            }

            return true;
        }

        private bool IsNodeReachableFromBase(int skillId, HashSet<int> visited, Stack<int> stack)
        {
            bool ProcessNeighbors(int nodeId)
            {
                foreach (var n in skillGraph[nodeId].neighbors)
                {
                    if (n == baseSkillId)
                        return true;
                    if (visited.Contains(n))
                        continue;
                    if (skillGraph[n].isLearned)
                        stack.Push(n);
                }
                return false;
            }

            if (skillId == baseSkillId)
                return true;

            visited.Add(skillId);

            if (ProcessNeighbors(skillId))
                return true;

            int current;
            while (stack.Count > 0)
            {
                current = stack.Pop();
                visited.Add(current);
                if (ProcessNeighbors(current))
                    return true;
            }

            return false;
        }

        public bool IsSkillLearned(int skillId)
        {
            if (!IfSkillIdExists(skillId))
                return false;
            return skillGraph[skillId].isLearned;
        }

        public void SetSkillLearned(int skillId, bool isLearned)
        {
            if (!IfSkillIdExists(skillId))
                return;

            skillGraph[skillId].isLearned = isLearned;
        }

        public bool CanLearnSkill(int skillId)
        {
            return IfSkillIdExists(skillId) &&
                   !skillGraph[skillId].isLearned &&
                   skillGraph[skillId].neighbors.Any(neighbor => neighbor == baseSkillId || skillGraph[neighbor].isLearned);
        }

        public bool CanForgetSkill(int skillId)
        {
            if (!IfSkillIdExists(skillId))
                return false;

            if (skillId == baseSkillId)
                return false;

            if (!skillGraph[skillId].isLearned)
                return false;
            
            // В теории, такой ситуации быть не должно, поскольку изначально все вершины (кроме BASE)
            // Должны быть достижимы из BASE, т.е. иметь минимум одну связь
            // А валидацию графа лучше делать не в рантайме, а в редакторе или тестами
            // Беру за основу, что мы уже провалидировали граф до этого
            //  
            // if (learnedNeighbors.Count == 0)
            //     return true;

            var visited = new HashSet<int>();
            var stack = new Stack<int>();
            
            // Для каждой такой вершины проверяем достижимость до baseSkillId
            foreach (var neighbor in skillGraph[skillId].neighbors)
            {
                if (neighbor == baseSkillId)
                    continue;
                if (!skillGraph[neighbor].isLearned)
                    continue;

                visited.Clear();
                visited.Add(skillId);
                stack.Clear();
                if (!IsNodeReachableFromBase(neighbor, visited, stack))
                    return false;
            }

            return true;
        }

        public IEnumerable<int> GetAllLearnedSkills()
        {
            return skillGraph.Where(skill => skill.Value.isLearned).Select(skill => skill.Key);
        }
    }
}
