namespace SkillGraphProject.Data.Progression
{
    public class PlayerProgressionData
    {
        public int SkillPoints { get; private set; }

        public PlayerProgressionData()
        {
            SkillPoints = 0;
        }

        public void AddSkillPoints(int skillPoints)
        {
            SkillPoints += skillPoints;
        }

        public void ConsumeSkillPoints(int skillPoints)
        {
            SkillPoints -= skillPoints;
        }
    }
}

