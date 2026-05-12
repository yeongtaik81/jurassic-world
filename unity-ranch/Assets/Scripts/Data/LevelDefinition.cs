namespace DinoFrontierRanch.Data
{
    public sealed class LevelDefinition
    {
        public LevelDefinition(int level, int vegetableCost, int meatCost, int buildingCap, int herbivoreLabCap, int carnivoreLabCap)
        {
            Level = level;
            VegetableCost = vegetableCost;
            MeatCost = meatCost;
            BuildingCap = buildingCap;
            HerbivoreLabCap = herbivoreLabCap;
            CarnivoreLabCap = carnivoreLabCap;
        }

        public int Level { get; private set; }
        public int VegetableCost { get; private set; }
        public int MeatCost { get; private set; }
        public int BuildingCap { get; private set; }
        public int HerbivoreLabCap { get; private set; }
        public int CarnivoreLabCap { get; private set; }
    }
}
