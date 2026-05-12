using System;
using System.Collections.Generic;
using System.Linq;
using DinoFrontierRanch.Data;
using UnityEngine;

namespace DinoFrontierRanch.Farm
{
    public sealed class FarmSimulator
    {
        public const int MaxDistrictCount = 10;
        public const int PenCapacity = 10;

        private readonly List<LevelDefinition> levels = new List<LevelDefinition>
        {
            new LevelDefinition(1, 0, 0, 1, 0, 0),
            new LevelDefinition(2, 1800, 1800, 2, 0, 0),
            new LevelDefinition(3, 2700, 2700, 3, 0, 0),
            new LevelDefinition(4, 3600, 3600, 4, 0, 0),
            new LevelDefinition(5, 4700, 4700, 5, 1, 0),
            new LevelDefinition(6, 5900, 5900, 6, 1, 0),
            new LevelDefinition(7, 7300, 7300, 7, 1, 0),
            new LevelDefinition(8, 8900, 8900, 8, 1, 0),
            new LevelDefinition(9, 10600, 10600, 9, 1, 0),
            new LevelDefinition(10, 12500, 12500, 10, 2, 1)
        };

        private readonly List<DinoSpeciesDefinition> species = new List<DinoSpeciesDefinition>
        {
            new DinoSpeciesDefinition("gallimimus", "Gallimimus", "소형 초식종", "GA", DinoFamily.Herbivore, 1, 120, 60, 18, 14, 6, 4, 60, 45, new Color(0.70f, 0.95f, 0.41f), 0.92f),
            new DinoSpeciesDefinition("triceratops", "Triceratops", "장갑 초식종", "TRI", DinoFamily.Herbivore, 2, 220, 140, 30, 34, 8, 9, 120, 100, new Color(0.45f, 0.88f, 0.74f), 0.98f),
            new DinoSpeciesDefinition("ankylosaurus", "Ankylosaurus", "철벽 초식종", "ANK", DinoFamily.Herbivore, 3, 360, 210, 40, 46, 10, 11, 170, 150, new Color(0.51f, 0.70f, 0.92f), 1.02f),
            new DinoSpeciesDefinition("parasaurolophus", "Parasaurolophus", "축제 초식종", "PARA", DinoFamily.Herbivore, 4, 470, 280, 44, 42, 11, 10, 220, 190, new Color(0.90f, 0.79f, 0.45f), 1.00f),
            new DinoSpeciesDefinition("stegosaurus", "Stegosaurus", "가시 초식종", "STE", DinoFamily.Herbivore, 5, 620, 360, 52, 58, 12, 13, 290, 240, new Color(0.65f, 0.84f, 0.41f), 1.06f),
            new DinoSpeciesDefinition("brachiosaurus", "Brachiosaurus", "거대 초식종", "BRA", DinoFamily.Herbivore, 6, 780, 470, 62, 68, 14, 14, 360, 300, new Color(0.82f, 0.86f, 0.60f), 1.12f),
            new DinoSpeciesDefinition("apatosaurus", "Apatosaurus", "장거리 초식종", "APA", DinoFamily.Herbivore, 7, 960, 580, 70, 76, 15, 15, 430, 350, new Color(0.74f, 0.90f, 0.67f), 1.10f),
            new DinoSpeciesDefinition("stygimoloch", "Stygimoloch", "충돌 초식종", "STY", DinoFamily.Herbivore, 8, 1160, 720, 82, 70, 18, 15, 520, 410, new Color(0.97f, 0.74f, 0.49f), 0.96f),
            new DinoSpeciesDefinition("sinoceratops", "Sinoceratops", "중갑 초식종", "SINO", DinoFamily.Herbivore, 9, 1380, 860, 90, 88, 18, 18, 610, 470, new Color(0.90f, 0.61f, 0.40f), 1.02f),
            new DinoSpeciesDefinition("nasutoceratops", "Nasutoceratops", "희귀 초식종", "NASU", DinoFamily.Herbivore, 10, 1650, 1020, 100, 95, 20, 20, 720, 560, new Color(0.82f, 0.57f, 0.35f), 1.00f),
            new DinoSpeciesDefinition("velociraptor", "Velociraptor", "민첩 육식종", "VEL", DinoFamily.Carnivore, 1, 160, 110, 28, 18, 10, 7, 70, 70, new Color(0.96f, 0.54f, 0.34f), 0.94f),
            new DinoSpeciesDefinition("dilophosaurus", "Dilophosaurus", "맹독 육식종", "DILO", DinoFamily.Carnivore, 2, 260, 190, 38, 24, 11, 8, 120, 120, new Color(0.94f, 0.70f, 0.40f), 0.96f),
            new DinoSpeciesDefinition("carnotaurus", "Carnotaurus", "돌진 육식종", "CAR", DinoFamily.Carnivore, 3, 410, 300, 50, 30, 13, 9, 170, 180, new Color(0.91f, 0.42f, 0.30f), 1.02f),
            new DinoSpeciesDefinition("allosaurus", "Allosaurus", "사냥 육식종", "ALLO", DinoFamily.Carnivore, 4, 540, 420, 60, 36, 14, 10, 220, 240, new Color(0.84f, 0.49f, 0.33f), 1.04f),
            new DinoSpeciesDefinition("suchomimus", "Suchomimus", "수렵 육식종", "SUCHO", DinoFamily.Carnivore, 5, 700, 560, 72, 44, 15, 12, 290, 320, new Color(0.72f, 0.55f, 0.37f), 1.06f),
            new DinoSpeciesDefinition("baryonyx", "Baryonyx", "습격 육식종", "BARY", DinoFamily.Carnivore, 6, 880, 720, 82, 52, 17, 12, 360, 390, new Color(0.69f, 0.47f, 0.32f), 1.08f),
            new DinoSpeciesDefinition("indoraptor", "Indoraptor", "하이브리드 육식종", "INDO", DinoFamily.Carnivore, 7, 1080, 900, 96, 58, 19, 14, 440, 480, new Color(0.54f, 0.40f, 0.36f), 1.08f),
            new DinoSpeciesDefinition("trex", "Tyrannosaurus", "최상위 육식종", "T-REX", DinoFamily.Carnivore, 8, 1320, 1120, 110, 68, 22, 15, 540, 590, new Color(0.78f, 0.33f, 0.25f), 1.12f),
            new DinoSpeciesDefinition("indominus", "Indominus Rex", "초대형 육식종", "INDX", DinoFamily.Carnivore, 9, 1600, 1360, 126, 76, 24, 16, 660, 720, new Color(0.83f, 0.36f, 0.32f), 1.14f),
            new DinoSpeciesDefinition("giganotosaurus", "Giganotosaurus", "보스급 육식종", "GIGA", DinoFamily.Carnivore, 10, 1920, 1640, 142, 86, 26, 18, 820, 900, new Color(0.91f, 0.46f, 0.41f), 1.16f)
        };

        private readonly List<BattleStageDefinition> battleStages = new List<BattleStageDefinition>
        {
            new BattleStageDefinition("rogue_pack_1", "야생 무리 1", "사나운 Gallimimus 무리", 90, 180, 120),
            new BattleStageDefinition("rogue_pack_2", "야생 무리 2", "도망친 Triceratops 편대", 180, 260, 180),
            new BattleStageDefinition("rogue_pack_3", "사냥꾼 출현", "Velociraptor 돌격대", 320, 380, 260),
            new BattleStageDefinition("rogue_pack_4", "중장갑 돌파", "Ankylosaurus 방벽", 470, 520, 360),
            new BattleStageDefinition("rogue_pack_5", "대형 포식자", "Carnotaurus 제압", 650, 720, 540),
            new BattleStageDefinition("rogue_pack_6", "최종 실험체", "폭주한 T-Rex", 860, 980, 760)
        };

        private readonly Dictionary<string, DinoSpeciesDefinition> speciesById;

        public FarmSimulator()
        {
            speciesById = species.ToDictionary(entry => entry.Id, entry => entry);
        }

        public event Action<string> NotificationRaised;

        public IReadOnlyList<LevelDefinition> Levels
        {
            get { return levels; }
        }

        public IReadOnlyList<DinoSpeciesDefinition> Species
        {
            get { return species; }
        }

        public IReadOnlyList<BattleStageDefinition> BattleStages
        {
            get { return battleStages; }
        }

        public FarmGameState CreateDefaultState()
        {
            FarmGameState state = new FarmGameState
            {
                Level = 1,
                Day = 1,
                Tick = 0,
                Vegetables = 420,
                Meat = 420,
                FarmCount = 1,
                ZooCount = 1,
                FarmLevel = 1,
                ZooLevel = 1,
                HerbivoreLabLevel = 0,
                CarnivoreLabLevel = 0,
                BattleStage = 1,
                NextId = 1
            };

            PushLog(state, "메인 연구소가 가동을 시작했습니다.");
            PushLog(state, "채소 농장 1개와 고기 동물원 1개가 준비되었습니다.");
            PushLog(state, "목장 목표: 채소와 고기를 모아 연구소를 확장하세요.");
            return state;
        }

        public void Tick(FarmGameState state)
        {
            state.Tick += 1;
            int previousDay = state.Day;
            state.Day = 1 + state.Tick / 12;

            int vegetableGain = GetFarmProductionPerTick(state);
            int meatGain = GetZooProductionPerTick(state);

            state.Vegetables += vegetableGain;
            state.Meat += meatGain;
            state.Totals.VegetablesProduced += vegetableGain;
            state.Totals.MeatProduced += meatGain;

            if (state.Day > previousDay)
            {
                PushLog(state, "D" + state.Day + " 생산 보고: 채소 +" + vegetableGain + " / 고기 +" + meatGain);
                Notify("생산 보고 도착");
            }
        }

        public OperationResult UpgradeMainLab(FarmGameState state)
        {
            LevelDefinition next = GetNextLevel(state);
            if (next == null)
            {
                return OperationResult.Fail("메인 연구소가 이미 최고 레벨입니다.");
            }

            if (state.Vegetables < next.VegetableCost || state.Meat < next.MeatCost)
            {
                return OperationResult.Fail("메인 연구소 업그레이드 자원이 부족합니다.");
            }

            state.Vegetables -= next.VegetableCost;
            state.Meat -= next.MeatCost;
            state.Level = next.Level;

            PushLog(state, "메인 연구소를 Lv." + state.Level + "로 확장했습니다.");
            if (GetHerbivoreLabCap(state) > 0 && state.HerbivoreLabLevel == 0)
            {
                PushLog(state, "초식 연구소를 건설할 수 있게 되었습니다.");
            }

            if (GetCarnivoreLabCap(state) > 0 && state.CarnivoreLabLevel == 0)
            {
                PushLog(state, "육식 연구소를 건설할 수 있게 되었습니다.");
            }

            Notify("메인 연구소 Lv." + state.Level);
            return OperationResult.Ok();
        }

        public OperationResult BuildFarmDistrict(FarmGameState state)
        {
            if (state.FarmCount >= GetMaxDistrictCount(state))
            {
                return OperationResult.Fail("채소 농장은 메인 연구소 레벨만큼만 지을 수 있습니다.");
            }

            int vegetableCost = GetFarmBuildVegetableCost(state);
            int meatCost = GetFarmBuildMeatCost(state);
            if (!TrySpend(state, vegetableCost, meatCost, "새 채소 농장을 지을 자원이 부족합니다."))
            {
                return OperationResult.Fail("새 채소 농장을 지을 자원이 부족합니다.");
            }

            state.FarmCount += 1;
            PushLog(state, "채소 농장을 추가했습니다. 총 " + state.FarmCount + "개.");
            Notify("채소 농장 추가");
            return OperationResult.Ok();
        }

        public OperationResult BuildZooDistrict(FarmGameState state)
        {
            if (state.ZooCount >= GetMaxDistrictCount(state))
            {
                return OperationResult.Fail("고기 동물원은 메인 연구소 레벨만큼만 지을 수 있습니다.");
            }

            int vegetableCost = GetZooBuildVegetableCost(state);
            int meatCost = GetZooBuildMeatCost(state);
            if (!TrySpend(state, vegetableCost, meatCost, "새 고기 동물원을 지을 자원이 부족합니다."))
            {
                return OperationResult.Fail("새 고기 동물원을 지을 자원이 부족합니다.");
            }

            state.ZooCount += 1;
            PushLog(state, "고기 동물원을 추가했습니다. 총 " + state.ZooCount + "개.");
            Notify("고기 동물원 추가");
            return OperationResult.Ok();
        }

        public OperationResult UpgradeFarmDistrict(FarmGameState state)
        {
            if (state.FarmLevel >= GetMaxDistrictLevel(state))
            {
                return OperationResult.Fail("채소 농장 레벨은 메인 연구소 레벨을 넘을 수 없습니다.");
            }

            int vegetableCost = GetFarmUpgradeVegetableCost(state);
            int meatCost = GetFarmUpgradeMeatCost(state);
            if (!TrySpend(state, vegetableCost, meatCost, "채소 농장 강화 자원이 부족합니다."))
            {
                return OperationResult.Fail("채소 농장 강화 자원이 부족합니다.");
            }

            state.FarmLevel += 1;
            PushLog(state, "채소 농장을 Lv." + state.FarmLevel + "로 강화했습니다.");
            Notify("채소 농장 Lv." + state.FarmLevel);
            return OperationResult.Ok();
        }

        public OperationResult UpgradeZooDistrict(FarmGameState state)
        {
            if (state.ZooLevel >= GetMaxDistrictLevel(state))
            {
                return OperationResult.Fail("고기 동물원 레벨은 메인 연구소 레벨을 넘을 수 없습니다.");
            }

            int vegetableCost = GetZooUpgradeVegetableCost(state);
            int meatCost = GetZooUpgradeMeatCost(state);
            if (!TrySpend(state, vegetableCost, meatCost, "고기 동물원 강화 자원이 부족합니다."))
            {
                return OperationResult.Fail("고기 동물원 강화 자원이 부족합니다.");
            }

            state.ZooLevel += 1;
            PushLog(state, "고기 동물원을 Lv." + state.ZooLevel + "로 강화했습니다.");
            Notify("고기 동물원 Lv." + state.ZooLevel);
            return OperationResult.Ok();
        }

        public OperationResult UpgradeHerbivoreLab(FarmGameState state)
        {
            return UpgradeResearchLab(state, false);
        }

        public OperationResult UpgradeCarnivoreLab(FarmGameState state)
        {
            return UpgradeResearchLab(state, true);
        }

        public OperationResult HatchDino(FarmGameState state, string speciesId)
        {
            DinoSpeciesDefinition definition;
            if (!speciesById.TryGetValue(speciesId, out definition))
            {
                return OperationResult.Fail("알 수 없는 공룡입니다.");
            }

            if (!IsSpeciesUnlocked(state, definition))
            {
                return OperationResult.Fail("해당 공룡 연구가 아직 완료되지 않았습니다.");
            }

            if (CountFamily(state, definition.Family) >= PenCapacity)
            {
                return OperationResult.Fail("해당 우리에 더 이상 공룡을 배치할 수 없습니다.");
            }

            if (!TrySpend(state, definition.VegetableCost, definition.MeatCost, "공룡 제작 자원이 부족합니다."))
            {
                return OperationResult.Fail("공룡 제작 자원이 부족합니다.");
            }

            state.Paddocks.Add(new DinoInstance
            {
                Id = state.NextId,
                SpeciesId = definition.Id,
                Level = 1,
                Attack = definition.BaseAttack,
                Defense = definition.BaseDefense
            });
            state.NextId += 1;
            state.Totals.DinosCreated += 1;

            PushLog(state, definition.DisplayName + "를 제작해 우리에 배치했습니다.");
            Notify(definition.DisplayName + " 제작 완료");
            return OperationResult.Ok();
        }

        public OperationResult LevelUpDino(FarmGameState state, int dinoId)
        {
            DinoInstance instance = FindDinoById(state, dinoId);
            if (instance == null)
            {
                return OperationResult.Fail("공룡을 찾지 못했습니다.");
            }

            DinoSpeciesDefinition definition = GetSpecies(instance.SpeciesId);
            int vegetableCost = GetDinoLevelUpVegetableCost(definition, instance.Level);
            int meatCost = GetDinoLevelUpMeatCost(definition, instance.Level);
            if (!TrySpend(state, vegetableCost, meatCost, "공룡 레벨업 자원이 부족합니다."))
            {
                return OperationResult.Fail("공룡 레벨업 자원이 부족합니다.");
            }

            instance.Level += 1;
            instance.Attack += definition.AttackGrowth;
            instance.Defense += definition.DefenseGrowth;

            PushLog(state, definition.DisplayName + "를 Lv." + instance.Level + "로 강화했습니다.");
            Notify(definition.DisplayName + " 레벨업");
            return OperationResult.Ok();
        }

        public OperationResult SellDino(FarmGameState state, int dinoId)
        {
            for (int index = 0; index < state.Paddocks.Count; index += 1)
            {
                DinoInstance instance = state.Paddocks[index];
                if (instance == null || instance.Id != dinoId)
                {
                    continue;
                }

                DinoSpeciesDefinition definition = GetSpecies(instance.SpeciesId);
                int vegetables = GetSellVegetables(definition, instance.Level);
                int meat = GetSellMeat(definition, instance.Level);

                state.Vegetables += vegetables;
                state.Meat += meat;
                state.Paddocks.RemoveAt(index);
                state.Totals.DinosSold += 1;

                PushLog(state, definition.DisplayName + "를 판매해 채소 +" + vegetables + ", 고기 +" + meat + "를 얻었습니다.");
                Notify(definition.DisplayName + " 판매");
                return OperationResult.Ok();
            }

            return OperationResult.Fail("공룡을 찾지 못했습니다.");
        }

        public OperationResult ChallengeBattle(FarmGameState state)
        {
            BattleStageDefinition stage = GetCurrentBattleStage(state);
            if (stage == null)
            {
                return OperationResult.Fail("모든 악당 공룡을 제압했습니다.");
            }

            int power = GetTotalBattlePower(state);
            if (power < stage.EnemyPower)
            {
                return OperationResult.Fail("전투력이 부족합니다. 필요: " + stage.EnemyPower);
            }

            state.Vegetables += stage.RewardVegetables;
            state.Meat += stage.RewardMeat;
            state.BattleStage += 1;
            state.Totals.BattlesWon += 1;

            PushLog(state, stage.Title + " 승리! 채소 +" + stage.RewardVegetables + ", 고기 +" + stage.RewardMeat);
            Notify(stage.Title + " 돌파");
            return OperationResult.Ok();
        }

        public int CountOccupied(FarmGameState state)
        {
            return state.Paddocks.Count;
        }

        public int CountUniqueSpecies(FarmGameState state)
        {
            return state.Paddocks.Select(entry => entry.SpeciesId).Distinct().Count();
        }

        public int CountFamily(FarmGameState state, DinoFamily family)
        {
            int count = 0;
            for (int index = 0; index < state.Paddocks.Count; index += 1)
            {
                if (GetSpecies(state.Paddocks[index].SpeciesId).Family == family)
                {
                    count += 1;
                }
            }

            return count;
        }

        public DinoSpeciesDefinition GetSpecies(string speciesId)
        {
            return speciesById[speciesId];
        }

        public LevelDefinition GetCurrentLevel(FarmGameState state)
        {
            return levels[Mathf.Clamp(state.Level - 1, 0, levels.Count - 1)];
        }

        public LevelDefinition GetNextLevel(FarmGameState state)
        {
            return state.Level >= levels.Count ? null : levels[state.Level];
        }

        public float GetLevelProgress(FarmGameState state)
        {
            LevelDefinition next = GetNextLevel(state);
            if (next == null)
            {
                return 1f;
            }

            float vegetableProgress = next.VegetableCost <= 0 ? 1f : (float)state.Vegetables / next.VegetableCost;
            float meatProgress = next.MeatCost <= 0 ? 1f : (float)state.Meat / next.MeatCost;
            return Mathf.Clamp01(Mathf.Min(vegetableProgress, meatProgress));
        }

        public string GetNextUnlockText(FarmGameState state)
        {
            LevelDefinition next = GetNextLevel(state);
            if (next == null)
            {
                return "메인 연구소 최대 단계 도달 · 남은 목표는 연구소 확장과 전투 정복입니다.";
            }

            List<string> unlocks = new List<string>();
            if (next.HerbivoreLabCap > GetHerbivoreLabCap(state))
            {
                unlocks.Add(next.HerbivoreLabCap == 1 ? "초식 연구소 건설 가능" : "초식 연구소 최대 Lv." + next.HerbivoreLabCap);
            }

            if (next.CarnivoreLabCap > GetCarnivoreLabCap(state))
            {
                unlocks.Add(next.CarnivoreLabCap == 1 ? "육식 연구소 건설 가능" : "육식 연구소 최대 Lv." + next.CarnivoreLabCap);
            }

            if (next.BuildingCap > GetMaxDistrictCount(state))
            {
                unlocks.Add("농장/동물원 최대 " + next.BuildingCap + "개");
            }

            string unlockText = unlocks.Count > 0 ? " · " + string.Join(", ", unlocks.ToArray()) : string.Empty;
            return "다음 메인 연구소 Lv." + next.Level + " · 채소 " + next.VegetableCost + " / 고기 " + next.MeatCost + unlockText;
        }

        public int GetMaxDistrictCount(FarmGameState state)
        {
            return Mathf.Min(GetCurrentLevel(state).BuildingCap, MaxDistrictCount);
        }

        public int GetMaxDistrictLevel(FarmGameState state)
        {
            return state.Level;
        }

        public int GetHerbivoreLabCap(FarmGameState state)
        {
            return GetCurrentLevel(state).HerbivoreLabCap;
        }

        public int GetCarnivoreLabCap(FarmGameState state)
        {
            return GetCurrentLevel(state).CarnivoreLabCap;
        }

        public int GetFarmProductionPerTick(FarmGameState state)
        {
            return state.FarmCount * (10 + Mathf.Max(0, state.FarmLevel - 1) * 5);
        }

        public int GetZooProductionPerTick(FarmGameState state)
        {
            return state.ZooCount * (10 + Mathf.Max(0, state.ZooLevel - 1) * 5);
        }

        public int GetFarmBuildVegetableCost(FarmGameState state)
        {
            return 180 + state.FarmCount * 140;
        }

        public int GetFarmBuildMeatCost(FarmGameState state)
        {
            return 70 + state.FarmCount * 50;
        }

        public int GetZooBuildVegetableCost(FarmGameState state)
        {
            return 70 + state.ZooCount * 50;
        }

        public int GetZooBuildMeatCost(FarmGameState state)
        {
            return 180 + state.ZooCount * 140;
        }

        public int GetFarmUpgradeVegetableCost(FarmGameState state)
        {
            return 180 + state.FarmLevel * 110;
        }

        public int GetFarmUpgradeMeatCost(FarmGameState state)
        {
            return 90 + state.FarmLevel * 70;
        }

        public int GetZooUpgradeVegetableCost(FarmGameState state)
        {
            return 90 + state.ZooLevel * 70;
        }

        public int GetZooUpgradeMeatCost(FarmGameState state)
        {
            return 180 + state.ZooLevel * 110;
        }

        public int GetLabUpgradeVegetableCost(bool carnivore, int targetLevel)
        {
            return carnivore ? 960 + targetLevel * 380 : 860 + targetLevel * 320;
        }

        public int GetLabUpgradeMeatCost(bool carnivore, int targetLevel)
        {
            return carnivore ? 1120 + targetLevel * 420 : 680 + targetLevel * 260;
        }

        public int GetDinoLevelUpVegetableCost(DinoSpeciesDefinition definition, int currentLevel)
        {
            return 50 + definition.ResearchLevel * 26 + currentLevel * 44;
        }

        public int GetDinoLevelUpMeatCost(DinoSpeciesDefinition definition, int currentLevel)
        {
            return 44 + definition.ResearchLevel * 24 + currentLevel * 40;
        }

        public int GetSellVegetables(DinoSpeciesDefinition definition, int level)
        {
            return definition.SellVegetables + Mathf.Max(0, level - 1) * Mathf.CeilToInt(definition.SellVegetables * 0.35f);
        }

        public int GetSellMeat(DinoSpeciesDefinition definition, int level)
        {
            return definition.SellMeat + Mathf.Max(0, level - 1) * Mathf.CeilToInt(definition.SellMeat * 0.35f);
        }

        public int GetTotalBattlePower(FarmGameState state)
        {
            int total = 0;
            for (int index = 0; index < state.Paddocks.Count; index += 1)
            {
                DinoInstance dino = state.Paddocks[index];
                total += dino.Attack + dino.Defense + dino.Level * 6;
            }

            return total;
        }

        public BattleStageDefinition GetCurrentBattleStage(FarmGameState state)
        {
            if (state.BattleStage < 1 || state.BattleStage > battleStages.Count)
            {
                return null;
            }

            return battleStages[state.BattleStage - 1];
        }

        private OperationResult UpgradeResearchLab(FarmGameState state, bool carnivore)
        {
            int current = carnivore ? state.CarnivoreLabLevel : state.HerbivoreLabLevel;
            int cap = carnivore ? GetCarnivoreLabCap(state) : GetHerbivoreLabCap(state);
            if (cap <= 0)
            {
                return OperationResult.Fail(carnivore ? "메인 연구소 Lv.10부터 육식 연구소를 열 수 있습니다." : "메인 연구소 Lv.5부터 초식 연구소를 열 수 있습니다.");
            }

            if (current >= cap)
            {
                return OperationResult.Fail("현재 메인 연구소 단계에서는 더 올릴 수 없습니다.");
            }

            int targetLevel = current + 1;
            int vegetableCost = GetLabUpgradeVegetableCost(carnivore, targetLevel);
            int meatCost = GetLabUpgradeMeatCost(carnivore, targetLevel);
            if (!TrySpend(state, vegetableCost, meatCost, "연구소 확장 자원이 부족합니다."))
            {
                return OperationResult.Fail("연구소 확장 자원이 부족합니다.");
            }

            if (carnivore)
            {
                state.CarnivoreLabLevel = targetLevel;
            }
            else
            {
                state.HerbivoreLabLevel = targetLevel;
            }

            string label = carnivore ? "육식 연구소" : "초식 연구소";
            PushLog(state, label + "를 Lv." + targetLevel + "로 확장했습니다.");
            Notify(label + " Lv." + targetLevel);
            return OperationResult.Ok();
        }

        private bool TrySpend(FarmGameState state, int vegetables, int meat, string _)
        {
            if (state.Vegetables < vegetables || state.Meat < meat)
            {
                return false;
            }

            state.Vegetables -= vegetables;
            state.Meat -= meat;
            return true;
        }

        private DinoInstance FindDinoById(FarmGameState state, int dinoId)
        {
            for (int index = 0; index < state.Paddocks.Count; index += 1)
            {
                if (state.Paddocks[index].Id == dinoId)
                {
                    return state.Paddocks[index];
                }
            }

            return null;
        }

        private bool IsSpeciesUnlocked(FarmGameState state, DinoSpeciesDefinition definition)
        {
            int currentLabLevel = definition.Family == DinoFamily.Carnivore ? state.CarnivoreLabLevel : state.HerbivoreLabLevel;
            return currentLabLevel >= definition.ResearchLevel;
        }

        private void PushLog(FarmGameState state, string message)
        {
            LogEntry entry = new LogEntry
            {
                Stamp = "D" + state.Day + " · T" + ((state.Tick % 12) + 1).ToString("00"),
                Message = message
            };

            state.Log.Insert(0, entry);
            if (state.Log.Count > 8)
            {
                state.Log.RemoveRange(8, state.Log.Count - 8);
            }
        }

        private void Notify(string message)
        {
            Action<string> handler = NotificationRaised;
            if (handler != null)
            {
                handler(message);
            }
        }
    }
}
