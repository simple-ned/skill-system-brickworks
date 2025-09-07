using System;
using System.Collections.Generic;

namespace SkillGraphProject.Data.Skills
{
    [Serializable]
    public struct SkillGraphNode
    {
        public int SkillId;
        public List<int> Neigboors;
    }
}
