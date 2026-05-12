# Ranch Map Production V3

## 산출물

- 생성 원본:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_wide_production_master_v3.png`
- 런타임 크롭 원본:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_wide_runtime_v3_crop_y35.png`
- 런타임용 와이드 출력:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_wide_runtime_v3_4000x2100.png`
- Unity 적용 파일:
  `/Users/yeongtaik/git/jurassic world/unity-ranch/Assets/Resources/Art/Maps/ranch_island_map_production_v3.png`

## 목표

`v2`에서 확보한 와이드 디오라마 구도를 유지하면서, 건물과 배경의 결을 더 자연스럽게 맞추고 Tiny Farm류 모바일 팜 게임에 가까운 밝고 입체적인 일러스트 감성을 강화한다.

## 생성 방식

- 사용 모드: built-in `image_gen`
- 사용 타입: `generate`
- 생성 해상도: `1536 x 1024`
- 런타임 변환:
  - 크롭 비율: `4000:2100`
  - 크롭 기준: `y=35`
  - 최종 출력: `4000 x 2100`

## 변경 요약

- 섬 전체가 더 하나의 디오라마 월드처럼 읽히도록 건물/절벽/길/바다 톤을 통합
- 메인 연구소, 익룡 타워, 초식 온실, 육식 연구소, 배틀 게이트, 해양 연구소를 한 화면에 명확히 배치
- 바다와 해안선의 채도/반사광을 강화
- 농장/동물원/해양 구역에 소품 밀도를 추가
- 중앙 광장과 경로가 더 자연스럽게 연결되도록 구성

## 런타임 적용 메모

- 맵 로드 우선순위:
  `ranch_island_map_production_v3 -> ranch_island_map_production_v2 -> ranch_island_map_production_v1 -> ranch_island_map_tinyfarm -> ranch_island_map`
- v3 기준으로 `zoneBaseRects`를 재보정했다.
- `MapBaseSize`는 기존 `2000 x 1050`을 유지한다.

## 검증 화면

- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-art-v3-1280x720.png`
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-art-v3-1600x900.png`
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-art-v3-1920x1080.png`

## 현재 평가

v3는 v2보다 `타이니팜형 수집 목장` 감성에 더 가깝다. 특히 건물과 지형의 이질감이 줄었고, 바다/절벽/농장/해양 구역이 더 자연스럽게 연결된다.

다만 원본 생성 비율이 런타임 비율보다 세로로 길어 하단 일부를 크롭해야 하므로, 차후 최종 원화 제작 시에는 처음부터 `4000 x 2100` 또는 동일 비율 원본을 확보하는 것이 가장 좋다.
