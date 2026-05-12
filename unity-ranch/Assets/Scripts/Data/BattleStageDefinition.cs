namespace DinoFrontierRanch.Data
{
    public sealed class BattleStageDefinition
    {
        public BattleStageDefinition(string id, string title, string enemyName, int enemyPower, int rewardVegetables, int rewardMeat)
        {
            Id = id;
            Title = title;
            EnemyName = enemyName;
            EnemyPower = enemyPower;
            RewardVegetables = rewardVegetables;
            RewardMeat = rewardMeat;
        }

        public string Id { get; private set; }
        public string Title { get; private set; }
        public string EnemyName { get; private set; }
        public int EnemyPower { get; private set; }
        public int RewardVegetables { get; private set; }
        public int RewardMeat { get; private set; }
    }
}
