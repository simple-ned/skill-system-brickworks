using System;
using UnityEngine.UI;

namespace SkillGraphProject.Views.Skills
{
    public interface ISkillsScreenView
    {
        event Action<int> SkillNodeClicked;
        Button.ButtonClickedEvent LearnButtonPressed { get; }
        Button.ButtonClickedEvent ForgetButtonPressed { get; }
        Button.ButtonClickedEvent ForgetAllButtonPressed { get; }
        Button.ButtonClickedEvent EarnSkillPointButtonPressed { get; }
        
        void Initialize();
        void ShowNoSkillSelectedText(string notSelectedSkillText);
        void SetLearnButtonEnabled(bool canLearn);
        void SetForgetButtonEnabled(bool canForget);
        void SetSkillSelected(int id);
        void SetNodeDeselected(int id);
        void ShowSkillInfo(string skillName, string skillDescription, int skillCost);
        void SetAvailableSkillPoints(int skillPoints);
        void SetSkillNode(int id, string name, bool isLearned);
    }
}