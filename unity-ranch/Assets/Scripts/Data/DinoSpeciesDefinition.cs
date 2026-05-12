using UnityEngine;

namespace DinoFrontierRanch.Data
{
    public enum DinoFamily
    {
        Herbivore,
        Carnivore
    }

    public sealed class DinoSpeciesDefinition
    {
        public DinoSpeciesDefinition(
            string id,
            string displayName,
            string title,
            string shortMark,
            DinoFamily family,
            int researchLevel,
            int vegetableCost,
            int meatCost,
            int baseAttack,
            int baseDefense,
            int attackGrowth,
            int defenseGrowth,
            int sellVegetables,
            int sellMeat,
            Color accentColor,
            float guiScale)
        {
            Id = id;
            DisplayName = displayName;
            Title = title;
            ShortMark = shortMark;
            Family = family;
            ResearchLevel = researchLevel;
            VegetableCost = vegetableCost;
            MeatCost = meatCost;
            BaseAttack = baseAttack;
            BaseDefense = baseDefense;
            AttackGrowth = attackGrowth;
            DefenseGrowth = defenseGrowth;
            SellVegetables = sellVegetables;
            SellMeat = sellMeat;
            AccentColor = accentColor;
            GuiScale = guiScale;
        }

        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public string Title { get; private set; }
        public string ShortMark { get; private set; }
        public DinoFamily Family { get; private set; }
        public int ResearchLevel { get; private set; }
        public int VegetableCost { get; private set; }
        public int MeatCost { get; private set; }
        public int BaseAttack { get; private set; }
        public int BaseDefense { get; private set; }
        public int AttackGrowth { get; private set; }
        public int DefenseGrowth { get; private set; }
        public int SellVegetables { get; private set; }
        public int SellMeat { get; private set; }
        public Color AccentColor { get; private set; }
        public float GuiScale { get; private set; }
    }
}
