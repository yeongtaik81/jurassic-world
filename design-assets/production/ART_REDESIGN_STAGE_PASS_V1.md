# Dino Frontier Ranch Stage Pass V1

`ART_REDESIGN_BRIEF.md`를 실제 런타임 화면에 반영한 1차 마감 문서다.

기준 일자:
- `2026-04-21`

기준 코드:
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Assets/Scripts/Runtime/DinoRanchPrototype.cs`

기준 맵:
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Assets/Resources/Art/Maps/ranch_island_map_final.png`

기준 검증 화면:
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-final-art-1600x900.png`

## Stage 1. Art Lock

### 고정 자산

- 메인 맵:
  `/Users/yeongtaik/git/jurassic world/unity-ranch/Assets/Resources/Art/Maps/ranch_island_map_final.png`
- 원본 런타임 크롭:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_final_runtime_v1_4000x2100.png`
- 아이콘 시트:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/icon_v2_contact_sheet.png`

### 런타임 맵 로드 우선순위

`ranch_island_map_final -> ranch_island_map_production_v3 -> ranch_island_map_production_v2 -> ranch_island_map_production_v1 -> ranch_island_map_tinyfarm -> ranch_island_map`

### 최종 존 배치 Rect

- `main_lab`: `(520, 35, 305, 220)`
- `herbivore_lab`: `(90, 155, 330, 195)`
- `pterosaur_lab`: `(35, 65, 190, 235)`
- `carnivore_lab`: `(760, 115, 275, 205)`
- `battle_gate`: `(965, 165, 250, 220)`
- `herbivore_pen`: `(150, 235, 405, 220)`
- `carnivore_pen`: `(650, 285, 410, 250)`
- `farm_district`: `(115, 510, 520, 280)`
- `zoo_district`: `(680, 575, 475, 245)`
- `marine_lab`: `(960, 385, 405, 275)`

### 고정된 방향성

- 배치판 느낌 대신 `와이드 디오라마 섬` 구도를 유지한다.
- 메인 연구소는 시선의 중앙 랜드마크로 유지한다.
- 익룡/해양/육식/배틀 게이트를 각각 독립 실루엣으로 읽히게 유지한다.

## Stage 2. UI Lock

다음 UI 패스를 런타임에 반영했다.

- 상단 요약 타일에 `v2 건물 아이콘`을 직접 연결했다.
- 상단 액션 버튼의 크기와 간격을 정리해 터치 대상과 시인성을 올렸다.
- 진행 카드에 `다음 확장` 헤더와 우측 상태 라벨을 추가했다.
- 우측 인스펙터 상단 프리뷰 카드에 선택 존 색감을 반영하도록 정리했다.

## Stage 3. Motion Lock

다음 연출을 런타임에 고정했다.

- 선택 존 하이라이트 펄스
- 선택 존 배지/칩 스케일 펄스
- 선택 존 아이콘 보브 애니메이션
- 인스펙터 프리뷰 아이콘의 은은한 호흡 모션
- 진행 바 내부 shine 이동

## Stage 4. Asset Lock

추가 자산 제작보다, 이미 만든 `v2 프리미엄 아이콘 팩`을 UI 전역에 연결하는 것을 우선 마감으로 본다.

### 연결된 아이콘

- `main_lab -> Art/Icons/main_lab_v2`
- `herbivore_lab / herbivore_pen -> Art/Icons/herbivore_v2`
- `pterosaur_lab -> Art/Icons/pterosaur_v2`
- `carnivore_lab / carnivore_pen -> Art/Icons/carnivore_v2`
- `battle_gate -> Art/Icons/battle_gate_v2`
- `farm_district -> Art/Icons/farm_v2`
- `zoo_district -> Art/Icons/zoo_v2`
- `marine_lab -> Art/Icons/marine_v2`

### UI 연결 범위

- 맵 선택 존 오버레이
- 우측 인스펙터 프리뷰
- 인스펙터 카드 헤더 아이콘
- 상단 요약 타일

## Stage 5. QA Lock

아래 해상도에서 Unity 배치 캡처를 통과했다.

- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-final-art-1280x720.png`
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-final-art-1600x900.png`
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-final-art-1920x1080.png`

관련 로그:

- `/Users/yeongtaik/git/jurassic world/unity-ranch/Logs/dino-ranch-ui-final-art-1280x720.log`
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Logs/dino-ranch-ui-final-art-1600x900.log`
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Logs/dino-ranch-ui-final-art-1920x1080.log`

## 이번 패스에서 의도적으로 남긴 것

아래는 2차 패스에서 더 강하게 밀 수 있는 항목이다.

- 상단 HUD 자체를 `완전 전용 일러스트 프레임`으로 교체
- 생산 완료 팝업, 코인/고기 획득 이펙트 추가
- 물가 반짝임과 공용 광장 ambient FX 추가
- 인스펙터 카드별 전용 배경 패턴 추가
- 공룡 토큰의 이동 루프와 상호작용 다양화

## 다음 출시 기준 문서

- 출시 마스터 플랜:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/RELEASE_MASTER_PLAN_V1.md`
- 최종 공룡 로스터 락:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/DINOSAUR_ROSTER_LOCK_V1.md`
