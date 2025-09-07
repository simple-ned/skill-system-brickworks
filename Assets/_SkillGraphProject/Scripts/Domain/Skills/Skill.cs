namespace SkillGraphProject.Domain.Skills
{
    public class Skill
    {
        public int Id { get; }
        public int Cost { get; }
        public string Name { get; }
        public string Description { get; }

        public Skill(int id, string name, int cost, string description)
        {
            Id = id;
            Name = name;
            Cost = cost;
            Description = description;
        }
    }
}
