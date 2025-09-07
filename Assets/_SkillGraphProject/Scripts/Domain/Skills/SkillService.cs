using System;
using System.Collections.Generic;
using System.Linq;
using SkillGraphProject.Data.Progression;
using SkillGraphProject.Data.Skills;
using VContainer;

namespace SkillGraphProject.Domain.Skills
{
    public class SkillService: ISkillScreenModel
    {
        public event Action SkillPointsChanged;
        public event Action<int> SkillStateChanged;

        private const int DefaultSkillPointsToAdd = 1;

        private Dictionary<int, Skill> skillsMap;
        private PlayerProgressionData playerProgressionData;
        private SkillGraph skillGraph;
        private int baseSkillId;
        
        public int SkillPoints => playerProgressionData.SkillPoints;

        [Inject]
        public SkillService(PlayerProgressionData playerProgressionData, SkillSystemConfigSO skillSystemConfig, SkillGraph skillGraph)
        {
            this.playerProgressionData = playerProgressionData;
            baseSkillId = skillSystemConfig.SkillGraph.BaseSkillId;
            this.skillGraph = skillGraph;

            BuildSkillsMap(skillSystemConfig);
        }

        private void BuildSkillsMap(SkillSystemConfigSO skillSystemConfig)
        {
            skillsMap ??= new Dictionary<int, Skill>();

            foreach (var s in skillSystemConfig.Skills)
            {
                skillsMap.Add(s.Id, BuildSkillFromConfig(s));
            }
        }

        private Skill BuildSkillFromConfig(SkillSO skillSO)
        {
            return new Skill(skillSO.Id, skillSO.Name, skillSO.Cost, skillSO.Description);
        }

        public bool IsSkillLearned(int skillId)
        {
            return baseSkillId == skillId || skillGraph.IsSkillLearned(skillId);
        }

        public bool CanLearnSkill(int skillId)
        {
            return skillId != baseSkillId && 
                   skillsMap.ContainsKey(skillId) &&
                   playerProgressionData.SkillPoints >= skillsMap[skillId].Cost &&
                   skillGraph.CanLearnSkill(skillId);
        }

        public bool CanForgetSkill(int skillId)
        {
            return skillId != baseSkillId &&
                   skillsMap.ContainsKey(skillId) &&
                   skillGraph.CanForgetSkill(skillId);
        }

        public void LearnSkill(int skillId)
        {
            if (skillGraph.IsSkillLearned(skillId))
            {
                UnityEngine.Debug.LogError($"SkillService: Cannot learn skill {skillId} because it is already learned");
                return;
            }

            playerProgressionData.ConsumeSkillPoints(skillsMap[skillId].Cost);
            skillGraph.SetSkillLearned(skillId, true);
            SkillPointsChanged?.Invoke();
            SkillStateChanged?.Invoke(skillId);
        }
        
        public void ForgetSkill(int skillId)
        {
            if (!skillGraph.IsSkillLearned(skillId))
            {
                UnityEngine.Debug.LogError($"SkillService: Cannot forget skill {skillId} because it is not learned");
                return;
            }

            playerProgressionData.AddSkillPoints(skillsMap[skillId].Cost);
            skillGraph.SetSkillLearned(skillId, false);
            SkillPointsChanged?.Invoke();
            SkillStateChanged?.Invoke(skillId);
        }

        public void ForgetAllSkills()
        {
            foreach (var skillId in skillGraph.GetAllLearnedSkills())
            {
                if (skillId == baseSkillId)
                {
                    continue;
                }

                playerProgressionData.AddSkillPoints(skillsMap[skillId].Cost);
                skillGraph.SetSkillLearned(skillId, false);
                SkillStateChanged?.Invoke(skillId);
            }

            SkillPointsChanged?.Invoke();
        }

        public void AddSkillPoints()
        {
            playerProgressionData.AddSkillPoints(DefaultSkillPointsToAdd);
            SkillPointsChanged?.Invoke();
        }

        public Skill GetSkillById(int skillId)
        {
            skillsMap.TryGetValue(skillId, out var skill);

            if (skill == null)
            {
                UnityEngine.Debug.LogError($"SkillService: Cannot get skill by id {skillId} because it is not found");
            }

            return skill;
        }

        public List<Skill> GetAllSkills()
        {
            return skillsMap.Values.ToList();
        }
    }
}