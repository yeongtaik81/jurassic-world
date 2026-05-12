#!/bin/zsh
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")" && pwd)"
PROJECT_PATH="$ROOT_DIR/unity-ranch"
EDITOR_ROOT="/Applications/Unity/Hub/Editor"

if [[ ! -d "$PROJECT_PATH" ]]; then
  osascript -e 'display alert "Unity 프로젝트를 찾지 못했습니다." message "unity-ranch 폴더가 현재 저장소 루트에 없습니다."'
  exit 1
fi

if [[ ! -d "$EDITOR_ROOT" ]]; then
  osascript -e 'display alert "Unity Editor가 설치되어 있지 않습니다." message "Unity Hub에서 에디터를 먼저 설치해주세요."'
  exit 1
fi

LATEST_EDITOR="$(ls -1 "$EDITOR_ROOT" 2>/dev/null | sort -V | tail -n 1)"

if [[ -z "$LATEST_EDITOR" || ! -d "$EDITOR_ROOT/$LATEST_EDITOR/Unity.app" ]]; then
  osascript -e 'display alert "Unity Editor 경로를 찾지 못했습니다." message "Unity Hub 설치 경로를 확인해주세요."'
  exit 1
fi

open -a "$EDITOR_ROOT/$LATEST_EDITOR/Unity.app" --args -projectPath "$PROJECT_PATH"
