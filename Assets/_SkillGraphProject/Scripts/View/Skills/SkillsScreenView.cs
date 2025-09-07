using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SkillGraphProject.Views.Skills
{
    public class SkillsScreenView : MonoBehaviour, ISkillsScreenView
    {
        public event Action<int> SkillNodeClicked;
        public Button.ButtonClickedEvent LearnButtonPressed => learnButton.onClick;
        public Button.ButtonClickedEvent ForgetButtonPressed => forgetButton.onClick;
        public Button.ButtonClickedEvent ForgetAllButtonPressed => forgetAllButton.onClick;
        public Button.ButtonClickedEvent EarnSkillPointButtonPressed => earnSkillPoint.onClick;
        
        [Header("Buttons")] 
        [SerializeField] private Button learnButton;
        [SerializeField] private Button forgetButton;
        [SerializeField] private Button forgetAllButton;
        [SerializeField] private Button earnSkillPoint;

        [Header("Text Elements")] 
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI skillDescriptionText;
        [SerializeField] private TextMeshProUGUI skillCostText;
        [SerializeField] private TextMeshProUGUI skillPointsTotal;

        private Dictionary<int, SkillNodeView> skillNodeMap;
        
        // TODO пока лайфхак чтобы не собирать этот список в рантайме
        [SerializeField] private SkillNodeView[] skillNodeViews;

        public void Initialize()
        {
            skillNodeMap = new();
            
            foreach (SkillNodeView node in skillNodeViews)
            {
                skillNodeMap.Add(node.SkillId, node);
                node.NodeClicked += NodeViewClickedHandler;
            }
        }

        private void OnDestroy()
        {
            foreach (var node in skillNodeMap.Values)
            {
                node.NodeClicked -= NodeViewClickedHandler;
            }
            
            LearnButtonPressed.RemoveAllListeners();
            ForgetButtonPressed.RemoveAllListeners();
            ForgetAllButtonPressed.RemoveAllListeners();
            EarnSkillPointButtonPressed.RemoveAllListeners();
        }

        private void NodeViewClickedHandler(int nodeId)
        {
            SkillNodeClicked?.Invoke(nodeId);
        }

        public void SetSkillSelected(int id)
        {
            if (skillNodeMap.TryGetValue(id, out var node))
            {
                node.SetSelected(true);
            }
        }

        public void SetNodeDeselected(int id)
        {
            if (skillNodeMap.TryGetValue(id, out var node))
            {
                node.SetSelected(false);
            }
        }

        public void ShowSkillInfo(string skillName, string skillDescription, int skillCost)
        {
            skillNameText.text = skillName;
            skillDescriptionText.text = skillDescription;
            skillCostText.text = $"Cost: {skillCost}";
        }

        public void ShowNoSkillSelectedText(string text)
        {
            skillNameText.text = text;
            skillDescriptionText.text = String.Empty;
            skillCostText.text = String.Empty;
        }

        public void SetAvailableSkillPoints(int skillPoints)
        {
            skillPointsTotal.text = $"{skillPoints}";
        }

        public void SetSkillNode(int id, string name, bool isLearned)
        {
            if (skillNodeMap.TryGetValue(id, out var node))
            {
                node.SetSkillNode(name, isLearned);
            }   
        }

        public void SetLearnButtonEnabled(bool canLearn)
        {
            learnButton.interactable = canLearn;
        }

        public void SetForgetButtonEnabled(bool canForget)
        {
            forgetButton.interactable = canForget;
        }
    }
}