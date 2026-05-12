# Dino Frontier Ranch

레벨에 따라 새로운 공룡을 해금하며 키우는 브라우저용 공룡 농장 게임 프로토타입입니다.

## 추가 구성

- 웹 프로토타입: 이 저장소 루트의 `Vite + Vanilla JS`
- Unity 스캐폴드: [unity-ranch](/Users/yeongtaik/git/jurassic%20world/unity-ranch)
- Godot 오픈소스 베이스: [godot-farmer-base](/Users/yeongtaik/git/jurassic%20world/godot-farmer-base)

## 실행

```bash
pnpm install
pnpm dev
```

브라우저에서 표시되는 Vite 주소를 열면 됩니다.

## 현재 플레이 루프

- 공룡을 부화시키고 빈 서식지에 자동 배치
- 먹이를 줘서 포만감과 안정도를 유지
- 시간이 지나면 수익이 쌓이고 회수 시 XP 획득
- 레벨업하면 서식지와 신규 공룡 종 해금
- 미션 완료로 추가 보상 획득

## 프레임워크 메모

이 프로토타입은 빠른 제작을 위해 `Vite + Vanilla JS`로 만들었습니다.
더 큰 게임으로 확장할 때는 아래 계열이 잘 맞습니다.

- `Phaser`: 웹에서 바로 배포하기 좋은 2D 게임 프레임워크
- `Godot`: 농장 시뮬레이션을 크게 키우기 좋은 범용 엔진
- `Defold`: 가볍고 HTML5 배포가 쉬운 2D 중심 엔진
