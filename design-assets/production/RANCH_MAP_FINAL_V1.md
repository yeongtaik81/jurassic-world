# Ranch Map Final V1

## 산출물

- 최종 원화 후보 원본:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_final_master_v1.png`
- 런타임용 최종 맵:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_final_runtime_v1_4000x2100.png`
- Unity 적용 파일:
  `/Users/yeongtaik/git/jurassic world/unity-ranch/Assets/Resources/Art/Maps/ranch_island_map_final.png`
- 후보 A 원본:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_final_candidate_a_master.png`
- 후보 B 원본:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_final_candidate_b_master.png`

## 제작 방식

- 사용 모드: built-in `image_gen`
- 후보 생성 수: `2`
- 선택 후보: `A`
- 선택 이유:
  - 섬이 좌우 공간을 더 잘 사용한다.
  - 메인 연구소, 익룡 타워, 초식 온실, 육식 연구소, 배틀 게이트, 해양 연구소가 한 화면에서 더 잘 읽힌다.
  - 오른쪽 바다 여백이 후보 B보다 적어 목장 면적이 더 넓게 느껴진다.

## 최종 프롬프트 요지

`Dino Frontier Ranch`의 최종 인게임 배경으로 사용할 `4000:2100` 비율의 초광각 3/4 탑다운 디오라마 섬을 생성한다. 중앙 상단에는 황금 메인 연구소, 좌측에는 익룡 절벽 타워와 초식 온실 연구소, 우측에는 육식 연구소와 배틀 게이트, 우하단에는 해양 연구소와 부두, 하단에는 농장/동물원 생산 지구를 배치한다. 전체 톤은 Tiny Farm 계열의 프리미엄 손그림 모바일 목장 감성으로 맞추고, UI/텍스트/라벨/워터마크 없이 게임 배경으로 바로 쓸 수 있게 만든다.

## 해상도 메모

built-in `image_gen` 결과 원본은 `1536 x 1024`로 저장됐다.

런타임 적용을 위해 다음 변환을 수행했다.

- 목표 비율: `4000:2100`
- 크롭 기준: `y=35`
- 최종 출력: `4000 x 2100`

현재 최종 파일은 Unity 런타임에서는 `4000 x 2100` 최종 맵으로 사용한다.

## 런타임 적용

맵 로드 우선순위:

`ranch_island_map_final -> ranch_island_map_production_v3 -> ranch_island_map_production_v2 -> ranch_island_map_production_v1 -> ranch_island_map_tinyfarm -> ranch_island_map`

`zoneBaseRects`는 Final V1 기준으로 재보정했다.

## 최종 Rect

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

## 검증 화면

- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-final-art-1280x720.png`
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-final-art-1600x900.png`
- `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-final-art-1920x1080.png`

## 평가

Final V1은 v3보다 `타이니팜형 수집 목장` 감성, 가로 공간 활용, 건물 구분감이 더 좋다.

남은 리스크는 built-in 생성 원본이 진짜 `4000 x 2100` 네이티브 원화가 아니라는 점이다. 외부 원화 제작이나 명시적 고해상도 생성 파이프라인을 사용할 수 있다면, 이 구도와 Rect를 기준으로 네이티브 4000 x 2100 마스터를 다시 제작하는 것이 최종 최종본에 가장 좋다.
