namespace DinoFrontierRanch.Data
{
    public enum MissionType
    {
        HarvestCredits,
        ReachLevel,
        HatchSpecies
    }

    public sealed class RewardDefinition
    {
        public RewardDefinition(int credits, int feed, int xp)
        {
            Credits = credits;
            Feed = feed;
            Xp = xp;
        }

        public int Credits { get; private set; }
        public int Feed { get; private set; }
        public int Xp { get; private set; }

        public string ToDisplayText()
        {
            return "보상: 크레딧 +" + Credits + " / 사료 +" + Feed + " / XP +" + Xp;
        }
    }

    public sealed class MissionDefinition
    {
        public MissionDefinition(
            string id,
            string title,
            string description,
            MissionType type,
            int targetValue,
            string targetSpeciesId,
            RewardDefinition reward)
        {
            Id = id;
            Title = title;
            Description = description;
            Type = type;
            TargetValue = targetValue;
            TargetSpeciesId = targetSpeciesId;
            Reward = reward;
        }

        public string Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public MissionType Type { get; private set; }
        public int TargetValue { get; private set; }
        public string TargetSpeciesId { get; private set; }
        public RewardDefinition Reward { get; private set; }
    }
}
