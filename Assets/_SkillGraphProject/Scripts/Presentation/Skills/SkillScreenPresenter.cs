using System;
using SkillGraphProject.Domain.Skills;
using SkillGraphProject.Views.Skills;
using VContainer;

namespace SkillGraphProject.Presentation.Skills
{
    public class SkillScreenPresenter: IDisposable
    {
        private const int NoSelectionId = -1;
        private const string NotSelectedSkillText = "Select a skill";

        private ISkillsScreenView view;
        private ISkillScreenModel skillScreenModel;

        private int currentSelectedSkillId;
        
        [Inject]
        public SkillScreenPresenter(ISkillScreenModel skillScreenModel, ISkillsScreenView view)
        {
            view.Initialize();
            currentSelectedSkillId = NoSelectionId;
            this.skillScreenModel = skillScreenModel;
            this.view = view;

            skillScreenModel.SkillPointsChanged += OnSkillPointsChangedHandler;
            skillScreenModel.SkillStateChanged += OnSkillStateChangedHandler;
            
            view.SkillNodeClicked += OnSkillClickedHandler;
            view.LearnButtonPressed.AddListener(OnLearnSkillButtonPressed);
            view.ForgetButtonPressed.AddListener(OnForgetButtonPressedHandler);
            view.ForgetAllButtonPressed.AddListener(OnForgetAllButtonPressedHandler);
            view.EarnSkillPointButtonPressed.AddListener(OnEarnSkillPointButtonPressedHandler);

            RefreshView();
            view.ShowNoSkillSelectedText(NotSelectedSkillText);
            view.SetLearnButtonEnabled(false);
            view.SetForgetButtonEnabled(false);
        }

        public void Dispose()
        {
            skillScreenModel.SkillPointsChanged -= OnSkillPointsChangedHandler;
            skillScreenModel.SkillStateChanged -= OnSkillStateChangedHandler;

            view.SkillNodeClicked -= OnSkillClickedHandler;
            view.LearnButtonPressed.RemoveListener(OnLearnSkillButtonPressed);
            view.ForgetButtonPressed.RemoveListener(OnForgetButtonPressedHandler);
            view.ForgetAllButtonPressed.RemoveListener(OnForgetAllButtonPressedHandler);
            view.EarnSkillPointButtonPressed.RemoveListener(OnEarnSkillPointButtonPressedHandler);
        }

        private void OnSkillClickedHandler(int skillId)
        {
            SetSkillSelected(skillId);
        }

        private void SetSkillSelected(int skillId)
        {
            if (currentSelectedSkillId == NoSelectionId)
            {
                view.SetSkillSelected(skillId);
                currentSelectedSkillId = skillId;
            }
            else
            {
                view.SetNodeDeselected(currentSelectedSkillId);
                view.SetSkillSelected(skillId);
            }

            var skill = skillScreenModel.GetSkillById(skillId);
            view.ShowSkillInfo(skill.Name, skill.Description, skill.Cost);
            UpdateSkillLearnButton(skillId);
            UpdateSkillForgetButton(skillId);

            currentSelectedSkillId = skillId;
        }
        
        private void OnLearnSkillButtonPressed()
        {
            skillScreenModel.LearnSkill(currentSelectedSkillId);
        }
        
        private void OnEarnSkillPointButtonPressedHandler()
        {
            skillScreenModel.AddSkillPoints();
        }

        private void OnForgetAllButtonPressedHandler()
        {
            skillScreenModel.ForgetAllSkills();
        }

        private void OnForgetButtonPressedHandler()
        {
            skillScreenModel.ForgetSkill(currentSelectedSkillId);
        }
        
        private void OnSkillPointsChangedHandler()
        {
            view.SetAvailableSkillPoints(skillScreenModel.SkillPoints);
            UpdateSkillLearnButton(currentSelectedSkillId);
        }

        private void OnSkillStateChangedHandler(int skillId)
        {
            var skill = skillScreenModel.GetSkillById(skillId);
            UpdateSkillLearnButton(skillId);
            UpdateSkillForgetButton(skillId);
            view.SetSkillNode(
                skill.Id, 
                skill.Id.ToString(), 
                skillScreenModel.IsSkillLearned(skill.Id)
            );
        }

        private void RefreshView()
        {
            var skills = skillScreenModel.GetAllSkills();

            foreach (var skill in skills)
            {
                view.SetSkillNode(
                    skill.Id, 
                    skill.Id.ToString(), 
                    skillScreenModel.IsSkillLearned(skill.Id)
                );
            }

            if (currentSelectedSkillId != NoSelectionId)
            {
                UpdateSkillLearnButton(currentSelectedSkillId);
                UpdateSkillForgetButton(currentSelectedSkillId);
            }
        }

        private void UpdateSkillLearnButton(int skillId)
        {
            var canLearn = skillScreenModel.CanLearnSkill(skillId);
            view.SetLearnButtonEnabled(canLearn);
        }

        private void UpdateSkillForgetButton(int skillId)
        {
            var canForget = skillScreenModel.CanForgetSkill(skillId);
            view.SetForgetButtonEnabled(canForget);
        }
    }
}