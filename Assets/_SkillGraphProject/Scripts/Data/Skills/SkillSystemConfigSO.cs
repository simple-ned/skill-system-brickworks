using System.Collections.Generic;
using UnityEngine;

namespace SkillGraphProject.Data.Skills
{
    [CreateAssetMenu(fileName = "SkillSystemConfig", menuName = "SkillGraphProject/SkillSystemConfigSO")]
    public class SkillSystemConfigSO : ScriptableObject
    {
        [SerializeField] private List<SkillSO> skills;
        [SerializeField] private SkillGraphSO skillGraph;

        public List<SkillSO> Skills => skills;
        public SkillGraphSO SkillGraph => skillGraph;
    }
}
