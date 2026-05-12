# Ranch Map Production V2

## 산출물

- 마스터 원본:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_wide_production_master_v2.png`
- 런타임용 와이드 크롭:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_wide_runtime_v2_4000x2100.png`
- Unity 적용 파일:
  `/Users/yeongtaik/git/jurassic world/unity-ranch/Assets/Resources/Art/Maps/ranch_island_map_production_v2.png`

## 목표

v1에서 남아 있던 문제였던
`우상단 육식 연구소와 전투 게이트가 하나처럼 읽히는 문제`를 해결하는 것이 목적이다.

## 생성 방식

- 사용 모드: built-in `image_gen`
- 사용 타입: `edit`
- 편집 대상:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_wide_runtime_v1_4000x2100.png`
- 레이아웃 참고:
  `/Users/yeongtaik/git/jurassic world/design-assets/concepts/ranch_map_diorama_wiresheet_v1.png`

## 변경 요약

- 전체 구도는 최대한 유지
- 우상단 `육식 연구소`를 독립적인 건물 실루엣으로 분리
- `전투 게이트`를 별도 랜드마크로 하향 분리
- 해양 지구와 농장 지구는 유지
- 메인 연구소가 잘리지 않도록 크롭 기준을 `top=55`로 조정

## 크롭 메모

- 원본 해상도: `1536 x 1024`
- 런타임용 크롭 박스: `(0, 55) ~ (1536, 861)`
- 최종 런타임 출력: `4000 x 2100`

## 런타임 적용 메모

- 맵 로드 우선순위:
  `ranch_island_map_production_v2 -> ranch_island_map_production_v1 -> ranch_island_map_tinyfarm -> ranch_island_map`
- 우상단 포커스 개선을 위해 `carnivore_lab`, `battle_gate` rect를 v2 기준으로 조정
- 참고 오버레이:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_v2_rect_overlay_crop55.png`
