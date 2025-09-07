using System;
using System.Collections.Generic;

namespace SkillGraphProject.Domain.Skills
{
    public interface ISkillScreenModel 
    {
        event Action SkillPointsChanged;
        event Action<int> SkillStateChanged;

        int SkillPoints { get; }

        bool IsSkillLearned(int skillId);
        bool CanLearnSkill(int skillId);
        bool CanForgetSkill(int skillId);
        void LearnSkill(int skillId);
        void ForgetSkill(int skillId);
        void ForgetAllSkills();
        void AddSkillPoints();
        Skill GetSkillById(int skillId);
        List<Skill> GetAllSkills();
    }
}