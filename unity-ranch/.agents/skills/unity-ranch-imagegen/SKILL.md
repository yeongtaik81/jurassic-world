---
name: "unity-ranch-imagegen"
description: "Generate or edit raster art assets for the Unity Ranch prototype. Use when the task is to create or refine cute mobile-farm style PNG art such as map backgrounds, icons, dinos, or UI visuals for this project. Prefer the built-in image_gen tool; only use the CLI fallback when the user explicitly asks for it and OPENAI_API_KEY is available."
---

# Unity Ranch Image Generation Skill

Use this skill when working on the Unity runtime prototype in `/Users/yeongtaik/git/jurassic world/unity-ranch`.

This skill is a project-specific wrapper around the bundled image generation workflow, with the art direction and asset paths for the ranch prototype baked in.

## Modes

- Default built-in tool mode: use the built-in `image_gen` tool when it is available in the current session.
- Fallback CLI mode: use the bundled CLI workflow only if the user explicitly asks for CLI fallback and `OPENAI_API_KEY` is set.

Rules:
- Do not switch to CLI fallback automatically.
- If the built-in `image_gen` tool is unavailable in the current session, say so clearly before doing anything else.
- If the user wants CLI fallback, confirm that `OPENAI_API_KEY` is available locally before proceeding.

## Project scope

The target is the Unity runtime prototype, not the web app.

Primary visual direction:
- Tiny Farm level of cute, dense, bright, mobile ranch presentation
- rounded forms, soft shadows, high readability
- candy-like colors, glossy sticker-style icons
- charming rather than realistic Jurassic World tone

Current asset buckets:
- Map background: `Assets/Resources/Art/Maps/`
- Icons: `Assets/Resources/Art/Icons/`
- Dino sprites: `Assets/Resources/Art/Dinos/`

## Output policy

- For built-in image generation, generated files may first land under `$CODEX_HOME/generated_images/...`.
- For any project-bound final, move or copy the selected PNG into the Unity workspace before finishing.
- Do not leave Unity-referenced assets only in `$CODEX_HOME/generated_images/...`.
- Do not overwrite an existing asset unless the user explicitly asked for replacement. Otherwise save a versioned sibling and update Unity load paths if needed.

## Standard workflow

1. Confirm whether the current request is a new image or an edit.
2. Prefer the built-in `image_gen` tool.
3. If the request covers multiple assets, issue one built-in generation call per asset or per accepted variant.
4. Save the accepted final PNGs into the Unity project.
5. Update any resource load paths if versioned filenames were introduced.
6. Re-run the existing Unity batch verification flow and regenerate the validation screenshot.
7. Show the resulting screenshot when possible.

## Prompt shaping

Use a short, structured prompt with:
- use case
- asset type
- primary request
- style/medium
- composition/framing
- lighting/mood
- color palette
- constraints
- avoid list

Keep prompts concrete and production-oriented. Add detail only when it helps the requested result.

## Unity Ranch-specific guidance

For this project, bias prompts toward:
- top-down ranch island readability for the full map
- transparent background PNGs for icons and character sprites
- clear silhouettes that stay readable on mobile
- playful, chunky, rounded proportions
- enough density to avoid a placeholder prototype look

When asked for the ranch island map, preserve readable zoning for:
- `main_lab`
- `herbivore_lab`
- `carnivore_lab`
- `battle_gate`
- `herbivore_pen`
- `carnivore_pen`
- `farm_district`
- `zoo_district`

When asked for icons, prefer:
- glossy sticker look
- simple silhouette
- bright, contrasting fills
- soft highlight and shadow

When asked for hatchling dinos, prefer:
- baby proportions
- cute facial expression
- 3/4 side view
- transparent background

## Verification

After art assets are integrated:
- reuse the existing batch screenshot verification code
- regenerate the validation PNG
- report the saved screenshot path

## Limits

- This skill improves project-specific reuse and prompt consistency.
- It does not guarantee that the built-in `image_gen` tool will be available in an already-open thread.
- If the built-in tool is not attached to the session, tell the user and offer the explicit CLI fallback path instead of improvising a different image pipeline.
