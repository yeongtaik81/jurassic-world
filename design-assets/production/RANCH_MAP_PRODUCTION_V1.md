# Ranch Map Production V1

## 산출물

- 마스터 원본:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_wide_production_master_v1.png`
- 런타임용 와이드 크롭:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_wide_runtime_v1_4000x2100.png`
- Unity 적용 파일:
  `/Users/yeongtaik/git/jurassic world/unity-ranch/Assets/Resources/Art/Maps/ranch_island_map_production_v1.png`

## 생성 방식

- 사용 모드: built-in `image_gen`
- 사용 타입: `generate`
- 레퍼런스:
  - 컨셉 아트
  - 와이어 시트 오버레이

## 최종 프롬프트

```text
Use case: stylized-concept
Asset type: premium mobile game world map background
Primary request: create a polished production-ready wide dinosaur ranch world map illustration for a cozy collectible mobile management game. Use the latest attached concept image as the visual style reference and the latest attached wiresheet image as the layout reference only. Do not copy any overlay labels, boxes, or text.
Input images: Image 1 = reference concept art for rendering quality and building style. Image 2 = reference wiresheet for zone placement and world structure only.
Scene/backdrop: a bright hand-painted floating ranch island surrounded by vivid blue sea, with layered pine forest horizon and soft mountains in the distance. The world should fill almost the entire width with very little wasted empty side space.
Subject: top-center grand golden main research lab as the landmark; top-left herbivore research lab with eco greenhouse feel; top-right carnivore research lab with heavier sharper silhouette; far left cliffside pterosaur research tower with landing platform and wind elements; far right coastal marine research lab connected to water with docks, circular sea pen, glass dome details; upper-right battle gate integrated into the cliff edge; mid-left herbivore habitat with water and lush vegetation; mid-right carnivore habitat with rock, fences, rugged terrain; large central plaza with decorative path pattern, walking space, expansion pads hidden naturally in the environment; bottom-left farming district with barn, crops, fences, hay and tinyfarm-like charm; bottom-right zoo and meat production district with visitor-friendly structures and decorative details.
Style/medium: premium hand-painted mobile game illustration, slight isometric top-down diorama, rich depth, collectible-building game art, not flat, not vector, not UI.
Composition/framing: wide horizontal landscape composition around 2:1 ratio, edge-to-edge usable world space, readable gameplay zones, strong central axis, balanced left and right expansion zones, paths connecting all districts naturally.
Lighting/mood: warm morning sunlight from upper-left, crisp shadows, inviting, magical but believable, premium and cheerful.
Color palette: vivid greens, warm gold, creamy stone, turquoise blue water, soft atmospheric forest blues.
Materials/textures: lush grass tone variation, worn stone paths, layered cliffs, reflective water, flower beds, shrubs, fences, docks, subtle decorative props.
Constraints: no text, no UI, no labels, no characters, no watermark, no duplicate buildings, no empty blank center, background and buildings must feel painted by the same art team, stronger three-dimensional diorama feel than the reference concept.
Avoid: flat board-game look, cheap mobile art, oversized empty sea borders, muddy lighting, blurry buildings, disconnected background, repeated copy-paste structures.
```

## 크롭 메모

- 원본 해상도: `1536 x 1024`
- 런타임용 크롭 박스: `(0, 110) ~ (1536, 916)`
- 최종 런타임 출력: `4000 x 2100`

상단 하늘과 하단 바다를 일부 줄여서
섬 본체와 건물 밀도가 더 크게 보이도록 조정했다.

## 런타임 적용 메모

- 맵 로드 우선순위:
  `ranch_island_map_production_v1 -> ranch_island_map_tinyfarm -> ranch_island_map`
- 존 rect와 토큰 앵커는 새 production 맵 기준으로 재조정했다.
- 검증 캡처:
  `/Users/yeongtaik/git/jurassic world/unity-ranch/Verification/dino-ranch-ui-production-v1-gfx.png`
- 참고 오버레이:
  `/Users/yeongtaik/git/jurassic world/design-assets/production/ranch_map_proposed_rect_overlay.png`
