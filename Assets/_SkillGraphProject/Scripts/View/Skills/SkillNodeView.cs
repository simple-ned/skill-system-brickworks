using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SkillGraphProject.Views.Skills
{
    public class SkillNodeView : MonoBehaviour
    {
        public event Action<int> NodeClicked;
        
        [SerializeField] private int skillId;
        [SerializeField] private bool isLearned;
        [SerializeField] private GameObject frame;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Button button;

        [SerializeField] private Color learnedColor;
        [SerializeField] private Color notLearnedColor;

        public bool IsSelected { get; private set; }
        public int SkillId => skillId;
        
        private void Start()
        {
            button.onClick.AddListener(OnNodeClickedHandler);
        }

        private void Update()
        {
            SetLearned(isLearned);
        }

        private void OnDestroy()
        {
            button.onClick.RemoveAllListeners();
        }

        private void OnNodeClickedHandler()
        {
            NodeClicked?.Invoke(skillId);
        }

        private void SetLearned(bool value)
        {
            isLearned = value;
            backgroundImage.color = isLearned ? learnedColor : notLearnedColor;
        }
        
        public void SetSelected(bool value)
        {
            IsSelected = value;
            frame.SetActive(value);
        }

        public void SetSkillNode(string name, bool isLearned)
        {
            nameText.text = name;
            SetLearned(isLearned);
        }
    }
}
