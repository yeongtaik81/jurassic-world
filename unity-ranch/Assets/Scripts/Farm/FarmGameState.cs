using System.Collections.Generic;

namespace DinoFrontierRanch.Farm
{
    public sealed class FarmTotals
    {
        public int VegetablesProduced;
        public int MeatProduced;
        public int DinosCreated;
        public int DinosSold;
        public int BattlesWon;
    }

    public sealed class LogEntry
    {
        public string Stamp;
        public string Message;
    }

    public sealed class DinoInstance
    {
        public int Id;
        public string SpeciesId;
        public int Level;
        public int Attack;
        public int Defense;
    }

    public sealed class FarmGameState
    {
        public int Level;
        public int Day;
        public int Tick;
        public int Vegetables;
        public int Meat;
        public int FarmCount;
        public int ZooCount;
        public int FarmLevel;
        public int ZooLevel;
        public int HerbivoreLabLevel;
        public int CarnivoreLabLevel;
        public int BattleStage;
        public int NextId;

        public readonly FarmTotals Totals = new FarmTotals();
        public readonly List<DinoInstance> Paddocks = new List<DinoInstance>();
        public readonly List<LogEntry> Log = new List<LogEntry>();
    }
}
