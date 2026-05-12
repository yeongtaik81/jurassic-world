import "./styles.css";

const STORAGE_KEY = "dino-frontier-ranch-save-v1";
const formatter = new Intl.NumberFormat("ko-KR");

const LEVELS = [
  { level: 1, xpRequired: 0, paddocks: 2 },
  { level: 2, xpRequired: 120, paddocks: 3 },
  { level: 3, xpRequired: 280, paddocks: 4 },
  { level: 4, xpRequired: 500, paddocks: 5 },
  { level: 5, xpRequired: 780, paddocks: 6 },
  { level: 6, xpRequired: 1120, paddocks: 7 },
  { level: 7, xpRequired: 1520, paddocks: 8 },
  { level: 8, xpRequired: 1980, paddocks: 9 },
  { level: 9, xpRequired: 2500, paddocks: 10 },
  { level: 10, xpRequired: 3080, paddocks: 11 },
  { level: 11, xpRequired: 3720, paddocks: 12 },
  { level: 12, xpRequired: 4420, paddocks: 13 },
  { level: 13, xpRequired: 5180, paddocks: 14 },
  { level: 14, xpRequired: 6000, paddocks: 15 },
  { level: 15, xpRequired: 6880, paddocks: 16 },
  { level: 16, xpRequired: 7820, paddocks: 16 }
];

const MAX_PADDOCKS = LEVELS[LEVELS.length - 1].paddocks;
const SPECIAL_GROUPS = new Set(["flyer", "aquatic", "hybrid"]);

const GROUP_LABELS = {
  herbivore: "초식",
  predator: "포식",
  flyer: "비행",
  aquatic: "해양",
  hybrid: "하이브리드"
};

const SIZE_LABELS = {
  tiny: "소형",
  small: "경량",
  medium: "중형",
  large: "대형",
  giant: "거대",
  colossal: "초대형"
};

const SIZE_PROFILES = {
  tiny: { cost: -25, income: -0.4, appetite: -0.1, growth: 0.6, feed: 0 },
  small: { cost: 0, income: 0, appetite: 0.1, growth: 0.25, feed: 0 },
  medium: { cost: 40, income: 0.6, appetite: 0.25, growth: 0, feed: 1 },
  large: { cost: 95, income: 1.2, appetite: 0.45, growth: -0.35, feed: 1 },
  giant: { cost: 160, income: 2, appetite: 0.6, growth: -0.6, feed: 2 },
  colossal: { cost: 240, income: 2.8, appetite: 0.8, growth: -0.9, feed: 3 }
};

const GROUP_PROFILES = {
  herbivore: { cost: 0, income: 0.1, appetite: 0.05, growth: 0.25, feed: 0 },
  predator: { cost: 45, income: 0.7, appetite: 0.55, growth: -0.05, feed: 1 },
  flyer: { cost: 35, income: 0.5, appetite: 0.2, growth: 0.1, feed: 0 },
  aquatic: { cost: 75, income: 1, appetite: 0.35, growth: -0.1, feed: 1 },
  hybrid: { cost: 150, income: 1.6, appetite: 0.7, growth: -0.5, feed: 1 }
};

const MARKET_FILTERS = [
  { id: "all", label: "전체" },
  { id: "ready", label: "지금 부화" },
  { id: "unlocked", label: "해금됨" },
  { id: "locked", label: "잠김" },
  { id: "herbivore", label: "초식" },
  { id: "predator", label: "포식" },
  { id: "special", label: "특수" }
];

const SPECIES_BLUEPRINTS = [
  {
    id: "gallimimus",
    name: "Gallimimus",
    title: "질주 초식종",
    shortMark: "GA",
    unlockLevel: 1,
    tint: "#d5ff67",
    group: "herbivore",
    size: "small",
    habitat: "초원 지대",
    rig: "runner"
  },
  {
    id: "compsognathus",
    name: "Compsognathus",
    title: "소형 군집종",
    shortMark: "COMP",
    unlockLevel: 1,
    tint: "#ffe28a",
    group: "predator",
    size: "tiny",
    habitat: "관목 군락",
    rig: "tiny"
  },
  {
    id: "pachycephalosaurus",
    name: "Pachycephalosaurus",
    title: "돌진 초식종",
    shortMark: "PACH",
    unlockLevel: 2,
    tint: "#ffc77a",
    group: "herbivore",
    size: "medium",
    habitat: "암석 평원",
    rig: "runner"
  },
  {
    id: "aquilops",
    name: "Aquilops",
    title: "초기 각룡종",
    shortMark: "AQ",
    unlockLevel: 2,
    tint: "#c8f48d",
    group: "herbivore",
    size: "tiny",
    habitat: "숲 가장자리",
    rig: "tiny"
  },
  {
    id: "triceratops",
    name: "Triceratops",
    title: "장갑 초식종",
    shortMark: "TRI",
    unlockLevel: 3,
    tint: "#71e0bf",
    group: "herbivore",
    size: "large",
    habitat: "방벽 초원",
    rig: "horned"
  },
  {
    id: "parasaurolophus",
    name: "Parasaurolophus",
    title: "공명 초식종",
    shortMark: "PARA",
    unlockLevel: 3,
    tint: "#97f1d5",
    group: "herbivore",
    size: "large",
    habitat: "강변 습지",
    rig: "runner"
  },
  {
    id: "stegosaurus",
    name: "Stegosaurus",
    title: "등판 방어종",
    shortMark: "STEG",
    unlockLevel: 4,
    tint: "#9ad46f",
    group: "herbivore",
    size: "large",
    habitat: "양치 초원",
    rig: "armored"
  },
  {
    id: "sinoceratops",
    name: "Sinoceratops",
    title: "능선 각룡종",
    shortMark: "SINO",
    unlockLevel: 4,
    tint: "#6dd8f1",
    group: "herbivore",
    size: "large",
    habitat: "붉은 평원",
    rig: "horned"
  },
  {
    id: "ankylosaurus",
    name: "Ankylosaurus",
    title: "중장갑 방어종",
    shortMark: "ANK",
    unlockLevel: 5,
    tint: "#79baff",
    group: "herbivore",
    size: "large",
    habitat: "방어 구릉",
    rig: "armored"
  },
  {
    id: "kentrosaurus",
    name: "Kentrosaurus",
    title: "극침 방어종",
    shortMark: "KENT",
    unlockLevel: 5,
    tint: "#91d1ff",
    group: "herbivore",
    size: "medium",
    habitat: "가시 협곡",
    rig: "armored"
  },
  {
    id: "brachiosaurus",
    name: "Brachiosaurus",
    title: "거대 초식종",
    shortMark: "BRA",
    unlockLevel: 6,
    tint: "#e2e498",
    group: "herbivore",
    size: "giant",
    habitat: "수목 캐노피",
    rig: "sauropod"
  },
  {
    id: "titanosaurus",
    name: "Titanosaurus",
    title: "초대형 초식종",
    shortMark: "TITA",
    unlockLevel: 6,
    tint: "#efe7a4",
    group: "herbivore",
    size: "colossal",
    habitat: "거목 분지",
    rig: "sauropod"
  },
  {
    id: "dimorphodon",
    name: "Dimorphodon",
    title: "기동 비행종",
    shortMark: "DIMO",
    unlockLevel: 7,
    tint: "#ffd38d",
    group: "flyer",
    size: "small",
    habitat: "소형 조류장",
    rig: "flyer"
  },
  {
    id: "pteranodon",
    name: "Pteranodon",
    title: "활공 비행종",
    shortMark: "PTER",
    unlockLevel: 7,
    tint: "#ffb67f",
    group: "flyer",
    size: "medium",
    habitat: "해안 조류장",
    rig: "flyer"
  },
  {
    id: "quetzalcoatlus",
    name: "Quetzalcoatlus",
    title: "거대 비행종",
    shortMark: "QUET",
    unlockLevel: 8,
    tint: "#f6a36f",
    group: "flyer",
    size: "giant",
    habitat: "고고도 항공장",
    rig: "flyer"
  },
  {
    id: "mosasaurus",
    name: "Mosasaurus",
    title: "심해 해양종",
    shortMark: "MOSA",
    unlockLevel: 8,
    tint: "#68d2ff",
    group: "aquatic",
    size: "colossal",
    habitat: "라군 수역",
    rig: "marine"
  },
  {
    id: "dilophosaurus",
    name: "Dilophosaurus",
    title: "이중 볏 포식종",
    shortMark: "DILO",
    unlockLevel: 9,
    tint: "#f2c270",
    group: "predator",
    size: "medium",
    habitat: "안개 숲",
    rig: "predator"
  },
  {
    id: "ceratosaurus",
    name: "Ceratosaurus",
    title: "뿔 장착 포식종",
    shortMark: "CERA",
    unlockLevel: 9,
    tint: "#ff8d7d",
    group: "predator",
    size: "large",
    habitat: "암석 협곡",
    rig: "predator"
  },
  {
    id: "baryonyx",
    name: "Baryonyx",
    title: "습지 포식종",
    shortMark: "BARY",
    unlockLevel: 10,
    tint: "#84d9cb",
    group: "predator",
    size: "large",
    habitat: "수변 사냥장",
    rig: "predator"
  },
  {
    id: "allosaurus",
    name: "Allosaurus",
    title: "강습 포식종",
    shortMark: "ALLO",
    unlockLevel: 10,
    tint: "#ff9f73",
    group: "predator",
    size: "large",
    habitat: "절벽 고원",
    rig: "predator"
  },
  {
    id: "carnotaurus",
    name: "Carnotaurus",
    title: "질주 포식종",
    shortMark: "CARNO",
    unlockLevel: 11,
    tint: "#ff7f69",
    group: "predator",
    size: "large",
    habitat: "붉은 사냥장",
    rig: "predator"
  },
  {
    id: "velociraptor",
    name: "Velociraptor",
    title: "민첩 포식종",
    shortMark: "VR",
    unlockLevel: 11,
    tint: "#ff9b4a",
    group: "predator",
    size: "medium",
    habitat: "전술 우리",
    rig: "runner"
  },
  {
    id: "spinosaurus",
    name: "Spinosaurus",
    title: "강변 최상위종",
    shortMark: "SPINO",
    unlockLevel: 12,
    tint: "#7fc2ff",
    group: "predator",
    size: "giant",
    habitat: "범람 수역",
    rig: "predator"
  },
  {
    id: "tyrannosaurus",
    name: "Tyrannosaurus rex",
    title: "최상위 포식종",
    shortMark: "TREX",
    unlockLevel: 12,
    tint: "#ff6f66",
    group: "predator",
    size: "giant",
    habitat: "정점 우리",
    rig: "predator"
  },
  {
    id: "giganotosaurus",
    name: "Giganotosaurus",
    title: "거대 포식종",
    shortMark: "GIGA",
    unlockLevel: 13,
    tint: "#ff7d92",
    group: "predator",
    size: "colossal",
    habitat: "거대 사냥장",
    rig: "predator"
  },
  {
    id: "therizinosaurus",
    name: "Therizinosaurus",
    title: "낫발톱 초식종",
    shortMark: "THERI",
    unlockLevel: 13,
    tint: "#c9f18a",
    group: "herbivore",
    size: "large",
    habitat: "수풀 구역",
    rig: "predator"
  },
  {
    id: "stygimoloch",
    name: "Stygimoloch",
    title: "격돌 초식종",
    shortMark: "STYG",
    unlockLevel: 14,
    tint: "#f6c47c",
    group: "herbivore",
    size: "medium",
    habitat: "훈련 평원",
    rig: "runner"
  },
  {
    id: "mutadon",
    name: "Mutadon",
    title: "비행 하이브리드",
    shortMark: "MUTA",
    unlockLevel: 14,
    tint: "#e796ff",
    group: "hybrid",
    size: "large",
    habitat: "격리 비행장",
    rig: "hybrid"
  },
  {
    id: "indoraptor",
    name: "Indoraptor",
    title: "야행 하이브리드",
    shortMark: "INDO",
    unlockLevel: 15,
    tint: "#cc85ff",
    group: "hybrid",
    size: "large",
    habitat: "암전 격리장",
    rig: "hybrid"
  },
  {
    id: "indominus-rex",
    name: "Indominus rex",
    title: "실험 하이브리드",
    shortMark: "IDRX",
    unlockLevel: 15,
    tint: "#f2efff",
    group: "hybrid",
    size: "colossal",
    habitat: "실험 격리장",
    rig: "hybrid"
  },
  {
    id: "distortus-rex",
    name: "Distortus rex",
    title: "불안정 하이브리드",
    shortMark: "DREX",
    unlockLevel: 16,
    tint: "#ff6eb0",
    group: "hybrid",
    size: "colossal",
    habitat: "최종 봉쇄장",
    rig: "hybrid"
  }
];

const SPECIES = SPECIES_BLUEPRINTS.map(createSpeciesRecord);
const SPECIES_BY_ID = Object.fromEntries(SPECIES.map((species) => [species.id, species]));

const MISSIONS = [
  {
    id: "opening_cycle",
    title: "오프닝 운영 사이클",
    description: "총 수익 240 크레딧을 회수하세요.",
    rewardText: "보상: 크레딧 +120 / 사료 +6 / XP +60",
    check: (state) => state.totals.harvested >= 240,
    grant: (state) => {
      state.credits += 120;
      state.feed += 6;
      state.xp += 60;
    }
  },
  {
    id: "field_catalog",
    title: "초기 도감 확보",
    description: "서로 다른 공룡 3종을 운영하세요.",
    rewardText: "보상: 크레딧 +160 / XP +90",
    check: (state) => countDiscoveredSpecies(state) >= 3,
    grant: (state) => {
      state.credits += 160;
      state.xp += 90;
    }
  },
  {
    id: "aviary_license",
    title: "비행 구역 허가",
    description: "비행종을 한 종 이상 부화시키세요.",
    rewardText: "보상: 사료 +12 / XP +120",
    check: (state) => countGroup(state, "flyer") >= 1,
    grant: (state) => {
      state.feed += 12;
      state.xp += 120;
    }
  },
  {
    id: "lagoon_open",
    title: "라군 관람 개장",
    description: "Mosasaurus를 확보하세요.",
    rewardText: "보상: 크레딧 +320 / XP +160",
    check: (state) => countSpecies(state, "mosasaurus") >= 1,
    grant: (state) => {
      state.credits += 320;
      state.xp += 160;
    }
  },
  {
    id: "predator_permit",
    title: "포식 구역 확장",
    description: "포식종 3종을 동시에 운영하세요.",
    rewardText: "보상: 크레딧 +380 / 사료 +14 / XP +180",
    check: (state) => countGroup(state, "predator") >= 3,
    grant: (state) => {
      state.credits += 380;
      state.feed += 14;
      state.xp += 180;
    }
  },
  {
    id: "apex_tier",
    title: "정점 연구 승격",
    description: "연구 단지를 레벨 12까지 올리세요.",
    rewardText: "보상: 크레딧 +520 / XP +240",
    check: (state) => state.level >= 12,
    grant: (state) => {
      state.credits += 520;
      state.xp += 240;
    }
  },
  {
    id: "hybrid_clearance",
    title: "하이브리드 격리 승인",
    description: "하이브리드 개체를 한 종 이상 확보하세요.",
    rewardText: "보상: 크레딧 +680 / 사료 +18 / XP +320",
    check: (state) => countGroup(state, "hybrid") >= 1,
    grant: (state) => {
      state.credits += 680;
      state.feed += 18;
      state.xp += 320;
    }
  },
  {
    id: "full_spectrum",
    title: "풀 스펙트럼 파크",
    description: "서로 다른 공룡 12종을 도감에 등록하세요.",
    rewardText: "보상: 크레딧 +900 / 사료 +24 / XP +420",
    check: (state) => countDiscoveredSpecies(state) >= 12,
    grant: (state) => {
      state.credits += 900;
      state.feed += 24;
      state.xp += 420;
    }
  }
];

function createSpeciesRecord(definition) {
  const tier = definition.unlockLevel;
  const sizeProfile = SIZE_PROFILES[definition.size];
  const groupProfile = GROUP_PROFILES[definition.group];
  const cost = 40 + tier * 64 + sizeProfile.cost + groupProfile.cost;
  const incomePerTick = 2.2 + tier * 1.02 + sizeProfile.income + groupProfile.income;
  const appetite = 0.9 + sizeProfile.appetite + groupProfile.appetite;
  const growthRate = 4.8 - tier * 0.15 + sizeProfile.growth + groupProfile.growth;
  const feedCost = clamp(Math.round(tier / 4 + sizeProfile.feed + groupProfile.feed), 1, 6);

  return {
    ...definition,
    cost: Math.round(cost),
    feedCost,
    incomePerTick: Number(incomePerTick.toFixed(1)),
    appetite: Number(appetite.toFixed(1)),
    growthRate: Number(Math.max(1.1, growthRate).toFixed(1)),
    groupLabel: GROUP_LABELS[definition.group],
    sizeLabel: SIZE_LABELS[definition.size],
    rarityLabel: getRarityLabel(tier)
  };
}

function getRarityLabel(unlockLevel) {
  if (unlockLevel >= 15) {
    return "Mythic";
  }

  if (unlockLevel >= 11) {
    return "Apex";
  }

  if (unlockLevel >= 7) {
    return "Rare";
  }

  return "Core";
}

const overviewEl = document.querySelector("#overview");
const farmGridEl = document.querySelector("#farmGrid");
const speciesMarketEl = document.querySelector("#speciesMarket");
const missionListEl = document.querySelector("#missionList");
const eventLogEl = document.querySelector("#eventLog");
const nextUnlockEl = document.querySelector("#nextUnlock");
const toastEl = document.querySelector("#toast");

let toastTimeoutId = 0;
let saveTimeoutId = 0;
let marketFilter = "all";
let state = loadState();

syncStaticProgression(state);
resolveMissions();
render();
startClock();

document.addEventListener("click", (event) => {
  const trigger = event.target.closest("[data-action]");
  if (!trigger) {
    return;
  }

  const { action, id, speciesId, filterId } = trigger.dataset;

  switch (action) {
    case "buy-feed":
      buyFeedPack();
      break;
    case "feed-all":
      feedAll();
      break;
    case "harvest-all":
      harvestAll();
      break;
    case "reset-save":
      resetSave();
      break;
    case "hatch":
      hatchDino(speciesId);
      break;
    case "set-market-filter":
      marketFilter = filterId || "all";
      renderMarket();
      break;
    case "feed-dino":
      feedDino(Number(id));
      break;
    case "harvest-dino":
      harvestDino(Number(id));
      break;
    default:
      break;
  }
});

window.addEventListener("beforeunload", saveStateNow);

function startClock() {
  window.setInterval(() => {
    tickWorld();
    syncAndRender();
  }, 1000);
}

function createDefaultState() {
  const starterDino = createDino("gallimimus", 1, {
    comfort: 78,
    growth: 34,
    hunger: 84,
    storedIncome: 24
  });

  return {
    credits: 340,
    feed: 22,
    xp: 40,
    level: 1,
    day: 1,
    tick: 0,
    paddocksUnlocked: 2,
    nextId: 2,
    paddocks: Array.from({ length: MAX_PADDOCKS }, (_, index) =>
      index === 0 ? starterDino : null
    ),
    totals: {
      fed: 0,
      harvested: 0,
      hatched: 1
    },
    missionStatus: Object.fromEntries(MISSIONS.map((mission) => [mission.id, false])),
    log: [
      createLogEntry(1, 0, "연구 단지가 가동을 시작했습니다."),
      createLogEntry(1, 0, "기본 Gallimimus 서식지가 활성화되었습니다."),
      createLogEntry(1, 0, `${SPECIES.length}종 유전자 카탈로그가 등록되었습니다.`)
    ]
  };
}

function createDino(speciesId, id, overrides = {}) {
  return {
    id,
    speciesId,
    hunger: 76,
    comfort: 72,
    growth: 12,
    storedIncome: 0,
    ...overrides
  };
}

function loadState() {
  try {
    const saved = window.localStorage.getItem(STORAGE_KEY);
    if (!saved) {
      return createDefaultState();
    }

    const raw = JSON.parse(saved);
    return normalizeState(raw);
  } catch (error) {
    return createDefaultState();
  }
}

function normalizeState(raw) {
  const base = createDefaultState();
  const safePaddocks = Array.from({ length: MAX_PADDOCKS }, (_, index) => {
    const dino = raw?.paddocks?.[index];
    if (!dino || !SPECIES_BY_ID[dino.speciesId]) {
      return null;
    }

    return {
      id: Number(dino.id),
      speciesId: dino.speciesId,
      hunger: clamp(Number(dino.hunger), 0, 100),
      comfort: clamp(Number(dino.comfort), 0, 100),
      growth: clamp(Number(dino.growth), 0, 100),
      storedIncome: Math.max(0, Number(dino.storedIncome) || 0)
    };
  });

  return {
    ...base,
    ...raw,
    credits: Math.max(0, Number(raw?.credits) || 0),
    feed: Math.max(0, Number(raw?.feed) || 0),
    xp: Math.max(0, Number(raw?.xp) || 0),
    level: Math.max(1, Number(raw?.level) || 1),
    day: Math.max(1, Number(raw?.day) || 1),
    tick: Math.max(0, Number(raw?.tick) || 0),
    paddocksUnlocked: Math.max(2, Number(raw?.paddocksUnlocked) || 2),
    nextId: Math.max(2, Number(raw?.nextId) || 2),
    paddocks: safePaddocks,
    totals: {
      ...base.totals,
      ...(raw?.totals || {})
    },
    missionStatus: {
      ...base.missionStatus,
      ...(raw?.missionStatus || {})
    },
    log: Array.isArray(raw?.log) && raw.log.length ? raw.log.slice(0, 8) : base.log
  };
}

function saveStateSoon() {
  window.clearTimeout(saveTimeoutId);
  saveTimeoutId = window.setTimeout(saveStateNow, 250);
}

function saveStateNow() {
  window.localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
}

function syncStaticProgression(targetState) {
  const levelConfig = getLevelConfigByXp(targetState.xp);
  targetState.level = levelConfig.level;
  targetState.paddocksUnlocked = levelConfig.paddocks;
}

function syncAndRender() {
  applyLevelUps();
  resolveMissions();
  render();
  saveStateSoon();
}

function applyLevelUps() {
  const targetLevel = getLevelConfigByXp(state.xp).level;
  if (targetLevel <= state.level) {
    state.paddocksUnlocked = getLevelConfig(state.level).paddocks;
    return;
  }

  for (let level = state.level + 1; level <= targetLevel; level += 1) {
    const config = getLevelConfig(level);
    const unlockedSpecies = SPECIES.filter((species) => species.unlockLevel === level)
      .map((species) => species.name)
      .join(", ");

    state.level = level;
    state.paddocksUnlocked = config.paddocks;
    state.credits += 70 * level;
    state.feed += 4 + level;

    pushLog(
      `연구 단지가 레벨 ${level}에 도달했습니다.${unlockedSpecies ? ` ${unlockedSpecies} 해금.` : ""}`
    );
    showToast(`레벨 ${level} 달성! 신규 서식지와 보급이 지급되었습니다.`);
  }
}

function resolveMissions() {
  let completedMission = false;

  do {
    completedMission = false;

    for (const mission of MISSIONS) {
      if (state.missionStatus[mission.id]) {
        continue;
      }

      if (!mission.check(state)) {
        continue;
      }

      state.missionStatus[mission.id] = true;
      mission.grant(state);
      completedMission = true;

      pushLog(`미션 완료: ${mission.title}`);
      showToast(`${mission.title} 완료`);
      applyLevelUps();
    }
  } while (completedMission);
}

function tickWorld() {
  state.tick += 1;
  const previousDay = state.day;
  state.day = 1 + Math.floor(state.tick / 24);

  if (state.day > previousDay) {
    state.feed += 3 + Math.ceil(state.level * 0.8);
    state.credits += 24 + state.level * 9;
    pushLog("보급 드론이 도착해 사료와 운영 자금을 전달했습니다.");
  }

  for (const dino of state.paddocks) {
    if (!dino) {
      continue;
    }

    const species = SPECIES_BY_ID[dino.speciesId];
    const stageFactor = getStageFactor(dino);
    const comfortDelta = dino.hunger < 25 ? -1.15 : 0.55;
    const growthFactor = 0.45 + getEfficiency(dino) * 0.55;

    dino.hunger = clamp(dino.hunger - species.appetite, 0, 100);
    dino.comfort = clamp(dino.comfort + comfortDelta, 12, 100);
    dino.growth = clamp(dino.growth + species.growthRate * growthFactor, 0, 100);

    const earnings =
      species.incomePerTick * stageFactor * (0.35 + getEfficiency(dino) * 0.65);
    const storageCap = species.incomePerTick * 18;

    dino.storedIncome = clamp(dino.storedIncome + earnings, 0, storageCap);
  }
}

function getLevelConfigByXp(xp) {
  return LEVELS.reduce(
    (current, config) => (xp >= config.xpRequired ? config : current),
    LEVELS[0]
  );
}

function getLevelConfig(level) {
  return LEVELS.find((entry) => entry.level === level) || LEVELS[LEVELS.length - 1];
}

function getNextLevelConfig(level) {
  return LEVELS.find((entry) => entry.level === level + 1) || null;
}

function getEfficiency(dino) {
  return clamp(dino.hunger / 100 * 0.62 + dino.comfort / 100 * 0.38, 0.08, 1);
}

function getStageFactor(dino) {
  if (dino.growth >= 100) {
    return 1;
  }

  if (dino.growth >= 38) {
    return 0.74;
  }

  return 0.42;
}

function getStageLabel(dino) {
  if (dino.growth >= 100) {
    return "완전체";
  }

  if (dino.growth >= 38) {
    return "성장기";
  }

  return "부화 직후";
}

function getEmptyUnlockedSlotIndex() {
  return state.paddocks.findIndex((slot, index) => index < state.paddocksUnlocked && !slot);
}

function hasCapacity() {
  return getEmptyUnlockedSlotIndex() !== -1;
}

function buyFeedPack() {
  const packCost = 70 + state.level * 14;
  const feedGain = 10 + Math.ceil(state.level * 1.8);

  if (state.credits < packCost) {
    showToast("사료 팩 구매에 필요한 크레딧이 부족합니다.");
    return;
  }

  state.credits -= packCost;
  state.feed += feedGain;
  pushLog(`사료 팩을 구매했습니다. 사료 +${feedGain}`);
  syncAndRender();
}

function feedAll() {
  let fedCount = 0;

  for (const dino of state.paddocks) {
    if (!dino) {
      continue;
    }

    if (dino.hunger >= 82) {
      continue;
    }

    const species = SPECIES_BY_ID[dino.speciesId];
    if (state.feed < species.feedCost) {
      continue;
    }

    state.feed -= species.feedCost;
    state.totals.fed += species.feedCost;
    dino.hunger = clamp(dino.hunger + 38 + species.feedCost * 6, 0, 100);
    dino.comfort = clamp(dino.comfort + 8, 0, 100);
    fedCount += 1;
  }

  if (!fedCount) {
    showToast("지금은 먹일 필요가 없거나 사료가 부족합니다.");
    return;
  }

  pushLog(`${fedCount}개 서식지에 급식을 완료했습니다.`);
  syncAndRender();
}

function harvestAll() {
  let total = 0;

  for (const dino of state.paddocks) {
    if (!dino) {
      continue;
    }

    total += collectFromDino(dino);
  }

  if (!total) {
    showToast("회수할 수익이 아직 충분하지 않습니다.");
    return;
  }

  pushLog(`전체 서식지에서 ${formatNumber(total)} 크레딧을 회수했습니다.`);
  syncAndRender();
}

function hatchDino(speciesId) {
  const species = SPECIES_BY_ID[speciesId];
  if (!species) {
    return;
  }

  if (state.level < species.unlockLevel) {
    showToast(`레벨 ${species.unlockLevel}부터 해금됩니다.`);
    return;
  }

  if (!hasCapacity()) {
    showToast("비어 있는 서식지가 없습니다.");
    return;
  }

  if (state.credits < species.cost) {
    showToast("부화에 필요한 크레딧이 부족합니다.");
    return;
  }

  const targetSlot = getEmptyUnlockedSlotIndex();
  state.credits -= species.cost;
  state.paddocks[targetSlot] = createDino(speciesId, state.nextId, {
    comfort: 74,
    growth: 8,
    hunger: 86
  });

  state.nextId += 1;
  state.totals.hatched += 1;
  state.xp += 12 + species.unlockLevel * 10;

  pushLog(`${species.name}를 ${targetSlot + 1}번 서식지에 부화시켰습니다.`);
  syncAndRender();
}

function feedDino(id) {
  const dino = findDinoById(id);
  if (!dino) {
    return;
  }

  const species = SPECIES_BY_ID[dino.speciesId];
  if (state.feed < species.feedCost) {
    showToast("사료가 부족합니다.");
    return;
  }

  state.feed -= species.feedCost;
  state.totals.fed += species.feedCost;
  dino.hunger = clamp(dino.hunger + 38 + species.feedCost * 6, 0, 100);
  dino.comfort = clamp(dino.comfort + 10, 0, 100);

  pushLog(`${species.name}에게 먹이를 공급했습니다.`);
  syncAndRender();
}

function harvestDino(id) {
  const dino = findDinoById(id);
  if (!dino) {
    return;
  }

  const total = collectFromDino(dino);
  if (!total) {
    showToast("이 서식지는 아직 수익이 적습니다.");
    return;
  }

  pushLog(`${SPECIES_BY_ID[dino.speciesId].name} 서식지에서 ${formatNumber(total)} 크레딧 회수.`);
  syncAndRender();
}

function collectFromDino(dino) {
  const total = Math.floor(dino.storedIncome);
  if (!total) {
    return 0;
  }

  state.credits += total;
  state.xp += Math.ceil(total * 0.45);
  state.totals.harvested += total;
  dino.storedIncome = 0;
  return total;
}

function resetSave() {
  const confirmed = window.confirm("현재 농장을 초기화할까요?");
  if (!confirmed) {
    return;
  }

  window.localStorage.removeItem(STORAGE_KEY);
  state = createDefaultState();
  render();
  saveStateSoon();
  showToast("새로운 연구 단지를 시작했습니다.");
}

function findDinoById(id) {
  return state.paddocks.find((dino) => dino?.id === id) || null;
}

function render() {
  renderOverview();
  renderFarm();
  renderMarket();
  renderMissions();
  renderEventLog();
}

function renderOverview() {
  const occupied = state.paddocks.filter(Boolean).length;
  const nextLevelConfig = getNextLevelConfig(state.level);
  const uniqueSpecies = countDiscoveredSpecies(state);
  const currentLevelConfig = getLevelConfig(state.level);
  const currentXpBase = currentLevelConfig.xpRequired;
  const nextXpBase = nextLevelConfig ? nextLevelConfig.xpRequired : currentLevelConfig.xpRequired;
  const feedPackCost = 70 + state.level * 14;
  const feedPackGain = 10 + Math.ceil(state.level * 1.8);
  const progress =
    nextXpBase === currentXpBase
      ? 100
      : ((state.xp - currentXpBase) / (nextXpBase - currentXpBase)) * 100;
  const nextUnlockSpecies = SPECIES.filter((species) => species.unlockLevel === state.level + 1)
    .map((species) => species.name)
    .join(", ");

  overviewEl.innerHTML = `
    <div class="hud-top">
      <div>
        <p class="eyebrow">Ranch Control</p>
        <h2 class="status-title">Level ${state.level} Genome Park</h2>
        <p class="status-copy">
          Day ${state.day} · ${occupied}/${state.paddocksUnlocked} 서식지 운영 중 · 도감 ${uniqueSpecies}/${SPECIES.length}
        </p>
      </div>
      <div class="action-row">
        <button class="action-button action-button--primary" data-action="buy-feed">
          사료 팩 +${feedPackGain}
        </button>
        <button class="action-button" data-action="feed-all">전체 급식</button>
        <button class="action-button" data-action="harvest-all">전체 회수</button>
        <button class="action-button action-button--danger" data-action="reset-save">초기화</button>
      </div>
    </div>

    <div class="hud-stats">
      <article class="hud-stat">
        <p class="hud-stat__label">운영 크레딧</p>
        <p class="hud-stat__value">${formatNumber(state.credits)}</p>
        <p class="hud-stat__hint">부화와 보급에 사용</p>
      </article>
      <article class="hud-stat">
        <p class="hud-stat__label">보유 사료</p>
        <p class="hud-stat__value">${formatNumber(state.feed)}</p>
        <p class="hud-stat__hint">사료 팩 비용 ${formatNumber(feedPackCost)}</p>
      </article>
      <article class="hud-stat">
        <p class="hud-stat__label">누적 수익</p>
        <p class="hud-stat__value">${formatNumber(state.totals.harvested)}</p>
        <p class="hud-stat__hint">미션과 레벨업의 핵심</p>
      </article>
      <article class="hud-stat">
        <p class="hud-stat__label">도감 진행도</p>
        <p class="hud-stat__value">${uniqueSpecies}/${SPECIES.length}</p>
        <p class="hud-stat__hint">누적 부화 ${formatNumber(state.totals.hatched)}</p>
      </article>
    </div>

    <article class="hud-progress">
      <div class="hud-progress__head">
        <p class="progress-label">연구 XP</p>
        <p class="progress-value">${formatNumber(state.xp)} XP</p>
      </div>
      <div class="progress-bar" role="presentation">
        <span style="width: ${clamp(progress, 0, 100)}%"></span>
      </div>
      <div class="hud-progress__foot">
        <p>
          ${
            nextLevelConfig
              ? `다음 레벨까지 ${formatNumber(nextLevelConfig.xpRequired - state.xp)} XP`
              : "최고 레벨에 도달했습니다"
          }
        </p>
        <p>${nextUnlockSpecies || "최상위 조합 운영 가능"}</p>
      </div>
    </article>
  `;
}

function renderFarm() {
  nextUnlockEl.textContent = buildNextUnlockText();

  farmGridEl.innerHTML = Array.from({ length: MAX_PADDOCKS }, (_, index) => {
    const staggeredClass = index % 2 === 1 ? "is-staggered" : "";

    if (index >= state.paddocksUnlocked) {
      const unlockLevel = getUnlockLevelForSlot(index);
      return `
        <article class="habitat-slot ${staggeredClass}">
          <div class="habitat-slot__float">Lv ${unlockLevel}</div>
          <div class="habitat-slot__island">
            <div class="habitat-slot__shadow"></div>
            <div class="habitat-slot__base"></div>
            <div class="slot-marker slot-marker--locked">
              <span>LOCK</span>
              <strong>${index + 1}번 섬</strong>
              <small>레벨 ${unlockLevel}</small>
            </div>
          </div>
          <div class="habitat-slot__panel">
            <div class="habitat-slot__panel-top">
              <div>
                <h3>잠긴 서식지</h3>
                <p>레벨 ${unlockLevel}에 새로운 공중 섬이 열립니다.</p>
              </div>
              <span class="stage-chip">Locked</span>
            </div>
          </div>
        </article>
      `;
    }

    const dino = state.paddocks[index];
    if (!dino) {
      return `
        <article class="habitat-slot ${staggeredClass}">
          <div class="habitat-slot__float">빈 서식지</div>
          <div class="habitat-slot__island">
            <div class="habitat-slot__shadow"></div>
            <div class="habitat-slot__base"></div>
            <div class="habitat-slot__pond"></div>
            <div class="habitat-slot__fence"></div>
            <div class="slot-marker">
              <span>+</span>
              <strong>${index + 1}번 섬</strong>
              <small>공룡을 배치하세요</small>
            </div>
          </div>
          <div class="habitat-slot__panel">
            <div class="habitat-slot__panel-top">
              <div>
                <h3>새 공중 섬</h3>
                <p>오른쪽 마켓에서 공룡을 부화시키면 이 섬에 배치됩니다.</p>
              </div>
              <span class="stage-chip">Open</span>
            </div>
          </div>
        </article>
      `;
    }

    const species = SPECIES_BY_ID[dino.speciesId];
    const storedIncome = Math.floor(dino.storedIncome);

    return `
      <article class="habitat-slot ${staggeredClass}" style="--species-accent: ${species.tint};">
        <div class="habitat-slot__float">
          ${storedIncome > 0 ? `+${formatNumber(storedIncome)}` : getStageLabel(dino)}
        </div>
        <div class="habitat-slot__island">
          <div class="habitat-slot__shadow"></div>
          <div class="habitat-slot__base"></div>
          <div class="habitat-slot__pond"></div>
          <div class="habitat-slot__fence"></div>
          ${buildDinoSprite(dino, species)}
        </div>
        <div class="habitat-slot__panel">
          <div class="habitat-slot__panel-top">
            <div>
              <h3>${species.name}</h3>
              <p>${species.title} · ${species.habitat} · ${index + 1}번 섬</p>
            </div>
            <span class="stage-chip">${getStageLabel(dino)}</span>
          </div>

          <div class="tile-tags">
            <span class="tag-chip">${species.groupLabel}</span>
            <span class="tag-chip">${species.sizeLabel}</span>
            <span class="tag-chip">${species.rarityLabel}</span>
          </div>

          <div class="tiny-meters">
            ${buildCompactMeter("포만감", dino.hunger, "mini-meter__track--hunger")}
            ${buildCompactMeter("안정도", dino.comfort, "mini-meter__track--comfort")}
            ${buildCompactMeter("성장도", dino.growth, "mini-meter__track--growth")}
          </div>

          <div class="tile-meta">
            <span>수익 ${formatNumber(storedIncome)}</span>
            <span>${getMoodLabel(dino)} · ${species.groupLabel}</span>
          </div>

          <div class="tile-actions">
            <button class="action-button" data-action="feed-dino" data-id="${dino.id}">
              먹이 주기
            </button>
            <button class="action-button action-button--primary" data-action="harvest-dino" data-id="${dino.id}">
              수익 회수
            </button>
          </div>
        </div>
      </article>
    `;
  }).join("");
}

function renderMarket() {
  const slotIndex = getEmptyUnlockedSlotIndex();
  const unlockedCount = SPECIES.filter((species) => state.level >= species.unlockLevel).length;
  const readyCount = SPECIES.filter((species) => canHatchSpecies(species, slotIndex)).length;
  const filteredSpecies = getFilteredSpecies(slotIndex);
  const cards = filteredSpecies
    .map((species) => {
      const unlocked = state.level >= species.unlockLevel;
      const canHatch = canHatchSpecies(species, slotIndex);
      const marketStateText = unlocked
        ? slotIndex === -1
          ? "사용 가능한 서식지 없음"
          : `${slotIndex + 1}번 서식지에 즉시 배치`
        : `레벨 ${species.unlockLevel}에서 해금`;

      return `
        <article class="market-card ${unlocked ? "" : "is-locked"} ${canHatch ? "is-ready" : ""}" style="--species-accent: ${species.tint};">
          <div class="market-card__hero">
            <div class="market-card__egg" style="--egg-accent: ${species.tint};">
              <span>${species.shortMark}</span>
            </div>
            <div>
              <p class="chip ${unlocked ? "" : "chip--muted"}">
                ${unlocked ? species.rarityLabel : `Lv.${species.unlockLevel}`}
              </p>
              <h3 class="market-card__title">${species.name}</h3>
              <p class="market-card__subtitle">${species.title}</p>
            </div>
          </div>

          <div class="market-card__tags">
            <span class="tag-chip">${species.groupLabel}</span>
            <span class="tag-chip">${species.sizeLabel}</span>
            <span class="tag-chip">${species.habitat}</span>
          </div>

          <div class="market-card__stats">
            <div class="mini-stat">
              <p class="mini-stat__label">부화 비용</p>
              <p class="mini-stat__value">${formatNumber(species.cost)}</p>
            </div>
            <div class="mini-stat">
              <p class="mini-stat__label">급식 비용</p>
              <p class="mini-stat__value">${species.feedCost}</p>
            </div>
            <div class="mini-stat">
              <p class="mini-stat__label">기본 수익</p>
              <p class="mini-stat__value">${species.incomePerTick.toFixed(1)}</p>
            </div>
          </div>

          <p class="market-card__cost">${marketStateText}</p>
          <div class="market-card__actions">
            <button
              class="action-button ${canHatch ? "action-button--primary" : ""}"
              data-action="hatch"
              data-species-id="${species.id}"
              ${canHatch ? "" : "disabled"}
            >
              ${unlocked ? "부화하기" : "잠금 상태"}
            </button>
          </div>
          <p class="market-card__action-note">
            성장 ${species.growthRate.toFixed(1)} · 포만감과 안정도가 높을수록 수익이 더 빨리 쌓입니다.
          </p>
        </article>
      `;
    })
    .join("");

  speciesMarketEl.innerHTML = `
    <div class="market-toolbar">
      <div class="market-summary">
        <p class="market-summary__title">${filteredSpecies.length}종 표시</p>
        <p class="market-summary__copy">
          해금 ${unlockedCount}/${SPECIES.length} · 즉시 부화 ${readyCount} · 현재 필터 ${getMarketFilterLabel(marketFilter)}
        </p>
      </div>
      <div class="market-filters">
        ${MARKET_FILTERS.map(
          (filter) => `
            <button
              class="filter-chip ${marketFilter === filter.id ? "is-active" : ""}"
              data-action="set-market-filter"
              data-filter-id="${filter.id}"
              type="button"
            >
              ${filter.label}
              <span>${getFilteredSpeciesCount(filter.id, slotIndex)}</span>
            </button>
          `
        ).join("")}
      </div>
    </div>
    <div class="market-grid">
      ${cards || '<article class="market-empty">조건에 맞는 공룡이 없습니다.</article>'}
    </div>
  `;
}

function renderMissions() {
  missionListEl.innerHTML = MISSIONS.map((mission) => {
    const done = state.missionStatus[mission.id];
    return `
      <article class="mission-card ${done ? "is-complete" : ""}">
        <div class="mission-card__top">
          <div>
            <h3>${mission.title}</h3>
            <p>${mission.description}</p>
          </div>
          <span class="chip ${done ? "" : "chip--muted"}">
            ${done ? "완료" : "진행 중"}
          </span>
        </div>
        <p>${mission.rewardText}</p>
      </article>
    `;
  }).join("");
}

function renderEventLog() {
  eventLogEl.innerHTML = state.log
    .slice(0, 7)
    .map(
      (entry) => `
        <article class="event-item">
          <span class="event-item__stamp">${entry.stamp}</span>
          <div class="event-item__message">${entry.message}</div>
        </article>
      `
    )
    .join("");
}

function buildNextUnlockText() {
  const nextLevelConfig = getNextLevelConfig(state.level);
  if (!nextLevelConfig) {
    return "모든 서식지가 개방되었습니다.";
  }

  const unlocks = SPECIES.filter((species) => species.unlockLevel === nextLevelConfig.level)
    .map((species) => species.name)
    .join(", ");

  return `다음 해금: 레벨 ${nextLevelConfig.level} · ${unlocks || "운영 보너스"} · 서식지 ${nextLevelConfig.paddocks}칸`;
}

function buildCompactMeter(label, value, className) {
  return `
    <div class="mini-meter">
      <div class="mini-meter__label">
        <span>${label}</span>
        <strong>${Math.round(value)}%</strong>
      </div>
      <div class="mini-meter__track ${className}">
        <span style="width: ${clamp(value, 0, 100)}%"></span>
      </div>
    </div>
  `;
}

function buildDinoSprite(dino, species) {
  const sizeScaleMap = {
    tiny: 0.74,
    small: 0.82,
    medium: 0.92,
    large: 1.02,
    giant: 1.12,
    colossal: 1.2
  };
  const baseScale = sizeScaleMap[species.size] || 0.92;
  const scale = clamp(baseScale + dino.growth / 220, 0.72, 1.36).toFixed(2);
  const hungerClass = dino.hunger < 28 ? "is-hungry" : "";

  return `
    <div
      class="dino-sprite sprite--${species.id} sprite-rig--${species.rig} ${hungerClass}"
      style="--dino-color: ${species.tint}; --sprite-scale: ${scale};"
    >
      <div class="dino-sprite__tail"></div>
      <div class="dino-sprite__body"></div>
      <div class="dino-sprite__belly"></div>
      <div class="dino-sprite__head"></div>
      <div class="dino-sprite__crest"></div>
      <div class="dino-sprite__eye"></div>
      <div class="dino-sprite__horn"></div>
      <div class="dino-sprite__spine"></div>
      <div class="dino-sprite__wing dino-sprite__wing--front"></div>
      <div class="dino-sprite__wing dino-sprite__wing--back"></div>
      <div class="dino-sprite__fin dino-sprite__fin--front"></div>
      <div class="dino-sprite__fin dino-sprite__fin--back"></div>
      <div class="dino-sprite__leg dino-sprite__leg--front"></div>
      <div class="dino-sprite__leg dino-sprite__leg--back"></div>
      <span class="dino-sprite__tag">${species.shortMark}</span>
    </div>
  `;
}

function getMoodLabel(dino) {
  if (dino.hunger < 25) {
    return "배고픔";
  }

  if (dino.comfort < 40) {
    return "예민함";
  }

  if (dino.growth >= 100) {
    return "안정적";
  }

  return "쾌적함";
}

function getUnlockLevelForSlot(index) {
  return LEVELS.find((config) => config.paddocks > index)?.level || LEVELS[LEVELS.length - 1].level;
}

function createLogEntry(day, tick, message) {
  return {
    stamp: `D${day} · T${String((tick % 24) + 1).padStart(2, "0")}`,
    message
  };
}

function pushLog(message) {
  state.log.unshift(createLogEntry(state.day, state.tick, message));
  state.log = state.log.slice(0, 8);
}

function showToast(message) {
  toastEl.textContent = message;
  toastEl.classList.add("is-visible");
  window.clearTimeout(toastTimeoutId);
  toastTimeoutId = window.setTimeout(() => {
    toastEl.classList.remove("is-visible");
  }, 1800);
}

function countSpecies(targetState, speciesId) {
  return targetState.paddocks.filter((dino) => dino?.speciesId === speciesId).length;
}

function countDiscoveredSpecies(targetState) {
  return new Set(targetState.paddocks.filter(Boolean).map((dino) => dino.speciesId)).size;
}

function countGroup(targetState, group) {
  const groups = Array.isArray(group) ? new Set(group) : new Set([group]);
  return targetState.paddocks.filter((dino) => dino && groups.has(SPECIES_BY_ID[dino.speciesId].group)).length;
}

function canHatchSpecies(species, slotIndex = getEmptyUnlockedSlotIndex()) {
  const unlocked = state.level >= species.unlockLevel;
  const canAfford = state.credits >= species.cost;
  return unlocked && slotIndex !== -1 && canAfford;
}

function getFilteredSpecies(slotIndex = getEmptyUnlockedSlotIndex(), filter = marketFilter) {
  return SPECIES
    .filter((species) => matchesMarketFilter(species, filter, slotIndex))
    .sort((left, right) => compareSpeciesForMarket(left, right, slotIndex));
}

function matchesMarketFilter(species, filter, slotIndex) {
  const unlocked = state.level >= species.unlockLevel;

  switch (filter) {
    case "ready":
      return canHatchSpecies(species, slotIndex);
    case "unlocked":
      return unlocked;
    case "locked":
      return !unlocked;
    case "herbivore":
      return species.group === "herbivore";
    case "predator":
      return species.group === "predator";
    case "special":
      return SPECIAL_GROUPS.has(species.group);
    case "all":
    default:
      return true;
  }
}

function compareSpeciesForMarket(left, right, slotIndex) {
  const priorityDiff = getMarketPriority(left, slotIndex) - getMarketPriority(right, slotIndex);
  if (priorityDiff !== 0) {
    return priorityDiff;
  }

  if (left.unlockLevel !== right.unlockLevel) {
    return left.unlockLevel - right.unlockLevel;
  }

  if (left.cost !== right.cost) {
    return left.cost - right.cost;
  }

  return left.name.localeCompare(right.name);
}

function getMarketPriority(species, slotIndex) {
  if (canHatchSpecies(species, slotIndex)) {
    return 0;
  }

  if (state.level >= species.unlockLevel) {
    return 1;
  }

  return 2;
}

function getFilteredSpeciesCount(filterId, slotIndex) {
  return SPECIES.filter((species) => matchesMarketFilter(species, filterId, slotIndex)).length;
}

function getMarketFilterLabel(filterId) {
  return MARKET_FILTERS.find((filter) => filter.id === filterId)?.label || "전체";
}

function formatNumber(value) {
  return formatter.format(Math.round(value));
}

function clamp(value, min, max) {
  return Math.min(max, Math.max(min, value));
}
