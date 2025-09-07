using UnityEngine;

namespace SkillGraphProject.Data.Skills
{
    [CreateAssetMenu(fileName = "Skill", menuName = "SkillGraphProject/SkillSO")]
    public class SkillSO : ScriptableObject
    {
        [SerializeField] private int id;
        [SerializeField] private new string name;
        [SerializeField] private string description;
        [SerializeField] private int cost;
        
        public int Id => id;
        public string Name => name;
        public string Description => description;
        public int Cost => cost;
    }
}