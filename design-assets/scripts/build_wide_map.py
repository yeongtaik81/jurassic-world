from __future__ import annotations

from pathlib import Path
import random
from typing import Iterable

from PIL import Image, ImageChops, ImageDraw, ImageFilter


ROOT = Path("/Users/yeongtaik/git/jurassic world")
OUTPUT = ROOT / "design-assets/composites/ranch_island_map_tinyfarm_wide_preview1.png"
FINAL_OUTPUT = ROOT / "unity-ranch/Assets/Resources/Art/Maps/ranch_island_map_tinyfarm.png"

LOGICAL_WIDTH = 2000
LOGICAL_HEIGHT = 1050
SCALE = 2.0
WIDTH = int(LOGICAL_WIDTH * SCALE)
HEIGHT = int(LOGICAL_HEIGHT * SCALE)


def px(value: float) -> int:
    return int(round(value * SCALE))


def rgba(hex_color: str, alpha: int = 255) -> tuple[int, int, int, int]:
    value = hex_color.lstrip("#")
    return tuple(int(value[index:index + 2], 16) for index in (0, 2, 4)) + (alpha,)


def trim_alpha(image: Image.Image) -> Image.Image:
    if "A" not in image.getbands():
        return image
    bbox = image.getbbox()
    if bbox is None:
        return image
    return image.crop(bbox)


def resize_keep_aspect(image: Image.Image, width: int) -> Image.Image:
    ratio = width / float(image.width)
    return image.resize((width, max(1, int(round(image.height * ratio)))), Image.Resampling.LANCZOS)


def alpha_shadow(image: Image.Image, blur: int, alpha: int) -> Image.Image:
    mask = image.getchannel("A").filter(ImageFilter.GaussianBlur(radius=blur))
    shadow = Image.new("RGBA", image.size, (0, 0, 0, 0))
    shadow.putalpha(mask.point(lambda value: int(value * alpha / 255)))
    return shadow


def paste_asset(
    target: Image.Image,
    asset: Image.Image,
    center_x: int,
    ground_y: int,
    width: int,
    shadow_offset: tuple[int, int] = (0, 26),
    shadow_blur: int = 26,
    shadow_alpha: int = 82,
) -> tuple[int, int, int, int]:
    prepared = resize_keep_aspect(trim_alpha(asset), width)
    shadow = alpha_shadow(prepared, shadow_blur, shadow_alpha)
    left = center_x - prepared.width // 2
    top = ground_y - prepared.height
    target.alpha_composite(shadow, (left + shadow_offset[0], top + shadow_offset[1]))
    target.alpha_composite(prepared, (left, top))
    return left, top, left + prepared.width, top + prepared.height


def rounded_box(draw: ImageDraw.ImageDraw, rect: tuple[int, int, int, int], radius: int, fill, outline=None, width: int = 1) -> None:
    draw.rounded_rectangle(rect, radius=radius, fill=fill, outline=outline, width=width)


def gradient_vertical(size: tuple[int, int], top: tuple[int, int, int], bottom: tuple[int, int, int]) -> Image.Image:
    width, height = size
    image = Image.new("RGBA", size)
    draw = ImageDraw.Draw(image)
    for y in range(height):
        t = y / float(max(1, height - 1))
        color = tuple(int(top[index] * (1.0 - t) + bottom[index] * t) for index in range(3))
        draw.line((0, y, width, y), fill=color + (255,))
    return image


def make_land_mask(size: tuple[int, int], points: Iterable[tuple[int, int]]) -> Image.Image:
    mask = Image.new("L", size, 0)
    draw = ImageDraw.Draw(mask)
    draw.polygon(list(points), fill=255)
    return mask.filter(ImageFilter.GaussianBlur(radius=2))


def soft_noise_mask(size: tuple[int, int], seed: int, coarse: int = 64) -> Image.Image:
    rng = random.Random(seed)
    small_width = max(8, size[0] // coarse)
    small_height = max(8, size[1] // coarse)
    noise = Image.new("L", (small_width, small_height))
    noise.putdata([rng.randint(110, 255) for _ in range(small_width * small_height)])
    return noise.resize(size, Image.Resampling.BICUBIC).filter(ImageFilter.GaussianBlur(radius=max(4, coarse // 4)))


def tint_polygon(base: Image.Image, points: list[tuple[int, int]], color: tuple[int, int, int], alpha: int, seed: int, coarse: int = 72) -> None:
    mask = make_land_mask(base.size, points)
    noise = soft_noise_mask(base.size, seed, coarse)
    alpha_mask = ImageChops.multiply(mask, noise.point(lambda value: int(value * alpha / 255)))
    overlay = Image.new("RGBA", base.size, color + (0,))
    overlay.putalpha(alpha_mask)
    base.alpha_composite(overlay)


def add_polygon_layer(base: Image.Image, points: list[tuple[int, int]], fill, blur: int = 0, offset: tuple[int, int] = (0, 0), opacity: int | None = None) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    applied_fill = fill if opacity is None else fill[:3] + (opacity,)
    draw.polygon(points, fill=applied_fill)
    if blur > 0:
        layer = layer.filter(ImageFilter.GaussianBlur(radius=blur))
    base.alpha_composite(layer, offset)


def draw_path_band(base: Image.Image, points: list[tuple[int, int]], width: int, fill, highlight_fill) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    draw.line(points, fill=fill, width=width, joint="curve")
    draw.line(points, fill=highlight_fill, width=max(6, width // 3), joint="curve")
    base.alpha_composite(layer)


def draw_path_ribbon(base: Image.Image, points: list[tuple[int, int]], width: int, fill, edge_fill, highlight_fill, shadow_offset: int) -> None:
    shadow_points = [(x, y + shadow_offset) for x, y in points]
    draw_path_band(base, shadow_points, width, edge_fill, edge_fill)
    draw_path_band(base, points, width, fill, highlight_fill)


def draw_future_pad(base: Image.Image, rect: tuple[int, int, int, int], accent: tuple[int, int, int, int]) -> None:
    pad = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(pad)
    rounded_box(draw, rect, px(20), rgba("#fff8e5", 214), outline=accent, width=px(3))
    inset = (rect[0] + px(12), rect[1] + px(12), rect[2] - px(12), rect[3] - px(12))
    rounded_box(draw, inset, px(16), rgba("#f6f9e2", 184), outline=rgba("#dfe6bb", 180), width=px(2))
    cx = (rect[0] + rect[2]) // 2
    cy = (rect[1] + rect[3]) // 2
    draw.line((cx - px(26), cy, cx + px(26), cy), fill=rgba("#b7c881", 255), width=px(5))
    draw.line((cx, cy - px(26), cx, cy + px(26)), fill=rgba("#b7c881", 255), width=px(5))
    base.alpha_composite(pad)


def draw_raised_pad(base: Image.Image, rect: tuple[int, int, int, int], radius: int, top_fill, edge_fill, shadow_fill) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    bottom = (rect[0], rect[1] + px(22), rect[2], rect[3] + px(22))
    rounded_box(draw, bottom, radius, shadow_fill, outline=edge_fill, width=px(3))
    rounded_box(draw, rect, radius, top_fill, outline=edge_fill, width=px(4))
    sheen = (rect[0] + px(10), rect[1] + px(10), rect[2] - px(10), rect[1] + px(42))
    rounded_box(draw, sheen, max(px(10), radius // 2), rgba("#ffffff", 80))
    base.alpha_composite(layer)


def draw_battle_gate(base: Image.Image, center: tuple[int, int], scale: float = 1.0) -> None:
    gate = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(gate)
    x, y = center
    pad = (x - int(165 * scale), y - int(110 * scale), x + int(165 * scale), y + int(80 * scale))
    rounded_box(draw, pad, int(42 * scale), rgba("#fff4e8", 210), outline=rgba("#d4aa79", 220), width=max(2, int(5 * scale)))
    draw.rounded_rectangle((x - int(88 * scale), y - int(26 * scale), x + int(88 * scale), y + int(48 * scale)), radius=int(18 * scale), fill=rgba("#e4f0c5", 220), outline=rgba("#9fca67", 220), width=max(2, int(4 * scale)))
    draw.rectangle((x - int(122 * scale), y - int(50 * scale), x - int(82 * scale), y + int(28 * scale)), fill=rgba("#f5d7b8", 255))
    draw.rectangle((x + int(82 * scale), y - int(50 * scale), x + int(122 * scale), y + int(28 * scale)), fill=rgba("#f5d7b8", 255))
    draw.polygon([(x - int(122 * scale), y - int(50 * scale)), (x, y - int(110 * scale)), (x + int(122 * scale), y - int(50 * scale))], fill=rgba("#dd7c65", 255))
    draw.line((x - int(70 * scale), y - int(2 * scale), x + int(70 * scale), y - int(2 * scale)), fill=rgba("#b46f3b", 255), width=max(2, int(6 * scale)))
    base.alpha_composite(gate)


def draw_marine_platform(base: Image.Image, center: tuple[int, int], scale: float = 1.0) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    x, y = center
    shadow_rect = (x - int(170 * scale), y - int(66 * scale), x + int(170 * scale), y + int(92 * scale))
    rounded_box(draw, shadow_rect, int(50 * scale), rgba("#7bb8d7", 90))
    outer = (x - int(150 * scale), y - int(88 * scale), x + int(150 * scale), y + int(70 * scale))
    rounded_box(draw, outer, int(48 * scale), rgba("#ece6d6", 235), outline=rgba("#c1a480", 220), width=max(2, int(5 * scale)))
    pool = (x - int(122 * scale), y - int(66 * scale), x + int(122 * scale), y + int(52 * scale))
    rounded_box(draw, pool, int(44 * scale), rgba("#75d6ff", 255), outline=rgba("#449cca", 255), width=max(2, int(6 * scale)))
    inner_pool = (x - int(90 * scale), y - int(42 * scale), x + int(90 * scale), y + int(24 * scale))
    rounded_box(draw, inner_pool, int(34 * scale), rgba("#49bff4", 255))
    draw.rectangle((x - int(16 * scale), y + int(50 * scale), x + int(16 * scale), y + int(120 * scale)), fill=rgba("#8a6b42", 255))
    draw.rounded_rectangle((x - int(72 * scale), y + int(98 * scale), x + int(72 * scale), y + int(134 * scale)), radius=int(12 * scale), fill=rgba("#9dcb6a", 255))
    draw.ellipse((x + int(55 * scale), y - int(112 * scale), x + int(115 * scale), y - int(52 * scale)), fill=rgba("#fff3d2", 255))
    draw.line((x + int(85 * scale), y - int(80 * scale), x + int(85 * scale), y - int(10 * scale)), fill=rgba("#b6c6cf", 255), width=max(2, int(6 * scale)))
    draw.arc((x - int(138 * scale), y - int(30 * scale), x - int(78 * scale), y + int(86 * scale)), 270, 90, fill=rgba("#ffffff", 180), width=max(2, int(5 * scale)))
    base.alpha_composite(layer)


def draw_pterosaur_platform(base: Image.Image, center: tuple[int, int], scale: float = 1.0) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    x, y = center
    rounded_box(
        draw,
        (x - int(124 * scale), y - int(70 * scale), x + int(118 * scale), y + int(74 * scale)),
        int(38 * scale),
        rgba("#fff6e8", 228),
        outline=rgba("#d4b48a", 220),
        width=max(2, int(4 * scale)),
    )
    draw.polygon(
        [
            (x - int(92 * scale), y + int(58 * scale)),
            (x - int(30 * scale), y - int(72 * scale)),
            (x + int(26 * scale), y + int(58 * scale)),
        ],
        fill=rgba("#d0c0a0", 255),
    )
    draw.rounded_rectangle(
        (x - int(54 * scale), y - int(124 * scale), x + int(58 * scale), y + int(26 * scale)),
        radius=int(38 * scale),
        fill=rgba("#f7fbff", 245),
        outline=rgba("#d7c48e", 220),
        width=max(2, int(5 * scale)),
    )
    draw.rounded_rectangle(
        (x - int(24 * scale), y - int(150 * scale), x + int(28 * scale), y + int(24 * scale)),
        radius=int(18 * scale),
        fill=rgba("#4fbfe8", 255),
        outline=rgba("#2699c6", 255),
        width=max(2, int(4 * scale)),
    )
    draw.ellipse((x - int(42 * scale), y - int(194 * scale), x + int(44 * scale), y - int(110 * scale)), fill=rgba("#4cb4dd", 255), outline=rgba("#d8b864", 255), width=max(2, int(5 * scale)))
    draw.polygon(
        [
            (x + int(10 * scale), y - int(202 * scale)),
            (x + int(62 * scale), y - int(164 * scale)),
            (x + int(20 * scale), y - int(128 * scale)),
        ],
        fill=rgba("#f4c45a", 255),
    )
    draw.line((x + int(10 * scale), y - int(168 * scale), x + int(18 * scale), y - int(122 * scale)), fill=rgba("#ad7f3d", 255), width=max(2, int(5 * scale)))
    base.alpha_composite(layer)


def draw_tree_cluster(base: Image.Image, center: tuple[int, int], scale: float = 1.0) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    x, y = center
    colors = ["#7dc96a", "#bdf266", "#95dd75"]
    offsets = [(-52, 0), (-8, -20), (42, 6)]
    sizes = [(78, 96), (86, 108), (74, 88)]
    for (ox, oy), (w, h), color in zip(offsets, sizes, colors):
        draw.rectangle((x + int((ox + 10) * scale), y + int(38 * scale), x + int((ox + 22) * scale), y + int(118 * scale)), fill=rgba("#5f8d38", 255))
        draw.ellipse((x + int((ox - w / 2) * scale), y + int((oy - h / 2) * scale), x + int((ox + w / 2) * scale), y + int((oy + h / 2) * scale)), fill=rgba(color, 255))
    base.alpha_composite(layer)


def draw_plateau(base: Image.Image, top_points: list[tuple[int, int]], depth: int) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)

    top_left, top_right, bottom_right, bottom_left = top_points
    lower_left = (bottom_left[0] - px(68), bottom_left[1] + depth)
    lower_right = (bottom_right[0] + px(86), bottom_right[1] + depth)
    lower_top_left = (top_left[0] - px(54), top_left[1] + depth)
    lower_top_right = (top_right[0] + px(54), top_right[1] + depth)

    draw.polygon([top_left, bottom_left, lower_left, lower_top_left], fill=rgba("#5cab34", 255))
    draw.polygon([bottom_left, bottom_right, lower_right, lower_left], fill=rgba("#73bd42", 255))
    draw.polygon([top_right, bottom_right, lower_right, lower_top_right], fill=rgba("#67b139", 255))
    draw.polygon(top_points, fill=rgba("#84d941", 255))

    inner_points = [
        (top_left[0] + px(48), top_left[1] + px(42)),
        (top_right[0] - px(52), top_right[1] + px(42)),
        (bottom_right[0] - px(44), bottom_right[1] - px(46)),
        (bottom_left[0] + px(58), bottom_left[1] - px(46)),
    ]
    draw.polygon(inner_points, fill=rgba("#defba9", 255))
    draw.polygon(
        [
            (top_left[0] + px(320), top_left[1] + px(80)),
            (top_right[0] - px(110), top_right[1] + px(110)),
            (bottom_right[0] - px(150), bottom_right[1] - px(110)),
            (bottom_left[0] + px(520), bottom_left[1] - px(80)),
        ],
        fill=rgba("#c5ef79", 94),
    )
    draw.polygon(
        [
            (top_left[0] + px(112), top_left[1] + px(310)),
            (top_left[0] + px(500), top_left[1] + px(220)),
            (bottom_right[0] - px(290), bottom_right[1] - px(138)),
            (bottom_left[0] + px(130), bottom_left[1] - px(90)),
        ],
        fill=rgba("#f2ffd8", 62),
    )
    base.alpha_composite(layer)
    tint_polygon(base, top_points, (128, 214, 85), 54, 11, 60)
    tint_polygon(base, [top_left, bottom_left, lower_left, lower_top_left], (72, 118, 36), 34, 12, 42)
    tint_polygon(base, [bottom_left, bottom_right, lower_right, lower_left], (89, 126, 45), 40, 13, 42)
    tint_polygon(base, [top_right, bottom_right, lower_right, lower_top_right], (78, 116, 40), 32, 14, 42)


def draw_shrub_row(base: Image.Image, start: tuple[int, int], count: int, spacing: int, scale: float = 1.0) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    x, y = start
    for index in range(count):
        cx = x + index * spacing
        draw.ellipse((cx - int(14 * scale), y - int(10 * scale), cx + int(14 * scale), y + int(10 * scale)), fill=rgba("#8bcf57", 255))
        draw.ellipse((cx - int(22 * scale), y, cx + int(22 * scale), y + int(18 * scale)), fill=rgba("#7ec34d", 255))
    base.alpha_composite(layer)


def draw_sea_arc(base: Image.Image, box: tuple[int, int, int, int], start: int, end: int, color, width: int) -> None:
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    draw.arc(box, start, end, fill=color, width=width)
    base.alpha_composite(layer)


def build_map() -> Image.Image:
    canvas = gradient_vertical((WIDTH, HEIGHT), (196, 240, 255), (120, 191, 236))

    backdrop = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    draw_backdrop = ImageDraw.Draw(backdrop)
    draw_backdrop.rectangle((0, 0, WIDTH, px(240)), fill=rgba("#edf9cf", 72))
    draw_backdrop.polygon(
        [
            (0, px(242)),
            (px(150), px(158)),
            (px(340), px(274)),
            (px(540), px(136)),
            (px(820), px(282)),
            (px(1040), px(148)),
            (px(1320), px(292)),
            (px(1570), px(150)),
            (px(1810), px(280)),
            (WIDTH, px(234)),
            (WIDTH, 0),
            (0, 0),
        ],
        fill=rgba("#7c9f88", 126),
    )
    draw_backdrop.polygon(
        [
            (0, px(288)),
            (px(220), px(202)),
            (px(420), px(330)),
            (px(690), px(188)),
            (px(980), px(338)),
            (px(1250), px(204)),
            (px(1540), px(346)),
            (px(1810), px(220)),
            (WIDTH, px(306)),
            (WIDTH, px(520)),
            (0, px(520)),
        ],
        fill=rgba("#85ab92", 92),
    )
    forest_colors = ["#5d7d65", "#6f8f77", "#8ba18c"]
    for row, color in enumerate(forest_colors):
        base_y = px(216 + row * 20)
        spacing = px(82 + row * 12)
        for x in range(px(12), WIDTH + spacing, spacing):
            draw_backdrop.polygon(
                [
                    (x, base_y + px(142)),
                    (x + px(26), base_y + px(32 - row * 8)),
                    (x + px(54), base_y + px(142)),
                ],
                fill=rgba(color, 98 + row * 28),
            )
            draw_backdrop.rectangle((x + px(24), base_y + px(134), x + px(30), base_y + px(188)), fill=rgba("#4d5f47", 110))
    canvas.alpha_composite(backdrop)

    top_points = [
        (px(84), px(174)),
        (px(1912), px(174)),
        (px(1748), px(932)),
        (px(248), px(932)),
    ]
    island_shadow = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    draw_island_shadow = ImageDraw.Draw(island_shadow)
    draw_island_shadow.polygon(
        [
            (top_points[0][0] - px(46), top_points[0][1] + px(82)),
            (top_points[1][0] + px(72), top_points[1][1] + px(82)),
            (top_points[2][0] + px(132), top_points[2][1] + px(174)),
            (top_points[3][0] - px(140), top_points[3][1] + px(174)),
        ],
        fill=rgba("#3f87b8", 110),
    )
    island_shadow = island_shadow.filter(ImageFilter.GaussianBlur(radius=34))
    canvas.alpha_composite(island_shadow)

    water = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    draw_water = ImageDraw.Draw(water)
    draw_water.polygon(
        [
            (px(18), px(658)),
            (px(262), px(1048)),
            (px(1728), px(1048)),
            (px(1980), px(688)),
            (px(1860), px(530)),
            (px(164), px(530)),
        ],
        fill=rgba("#5db5ef", 206),
    )
    draw_water.polygon(
        [
            (px(56), px(692)),
            (px(284), px(1020)),
            (px(1702), px(1020)),
            (px(1942), px(716)),
            (px(1818), px(564)),
            (px(204), px(564)),
        ],
        fill=rgba("#8bdcff", 160),
    )
    canvas.alpha_composite(water)

    draw_plateau(canvas, top_points, px(98))

    grass_top = [
        (px(140), px(230)),
        (px(1852), px(230)),
        (px(1698), px(886)),
        (px(302), px(886)),
    ]
    grass_mid = [
        (px(220), px(500)),
        (px(660), px(402)),
        (px(1260), px(432)),
        (px(1624), px(610)),
        (px(1536), px(880)),
        (px(346), px(880)),
    ]
    clear_lane = [
        (px(770), px(248)),
        (px(1188), px(248)),
        (px(1254), px(432)),
        (px(716), px(432)),
    ]
    grass_layer = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    draw_grass = ImageDraw.Draw(grass_layer)
    draw_grass.polygon(grass_top, fill=rgba("#e3fbb2", 255))
    draw_grass.polygon(grass_mid, fill=rgba("#c7eb88", 118))
    draw_grass.polygon(clear_lane, fill=rgba("#f5ffd8", 84))
    canvas.alpha_composite(grass_layer)
    tint_polygon(canvas, grass_top, (135, 205, 80), 34, 21, 54)
    tint_polygon(canvas, grass_mid, (168, 217, 111), 54, 22, 62)

    path_shadow = rgba("#a57d43", 255)
    draw_path_ribbon(canvas, [(px(430), px(300)), (px(1562), px(300))], px(42), rgba("#c99e58", 255), path_shadow, rgba("#edd48f", 255), px(16))
    draw_path_ribbon(canvas, [(px(1000), px(304)), (px(1000), px(796))], px(38), rgba("#c99e58", 255), path_shadow, rgba("#edd48f", 255), px(16))
    draw_path_ribbon(canvas, [(px(430), px(492)), (px(610), px(492))], px(30), rgba("#c99e58", 255), path_shadow, rgba("#edd48f", 255), px(12))
    draw_path_ribbon(canvas, [(px(1390), px(492)), (px(1574), px(492))], px(30), rgba("#c99e58", 255), path_shadow, rgba("#edd48f", 255), px(12))
    draw_path_ribbon(canvas, [(px(420), px(818)), (px(636), px(818))], px(32), rgba("#c99e58", 255), path_shadow, rgba("#edd48f", 255), px(12))
    draw_path_ribbon(canvas, [(px(1362), px(818)), (px(1580), px(818))], px(32), rgba("#c99e58", 255), path_shadow, rgba("#edd48f", 255), px(12))

    sparkle_layer = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    draw_sparkle = ImageDraw.Draw(sparkle_layer)
    for point in [(760, 314), (842, 314), (1160, 314), (1240, 314), (930, 548), (1074, 548), (884, 720), (1122, 720)]:
        draw_sparkle.ellipse((px(point[0]) - px(6), px(point[1]) - px(6), px(point[0]) + px(6), px(point[1]) + px(6)), fill=rgba("#fff7df", 255))
    canvas.alpha_composite(sparkle_layer)

    pad_specs = [
        ((px(352), px(132), px(676), px(338)), px(30), rgba("#fff7f1", 238), rgba("#dbbfa3", 255), rgba("#cfae89", 255)),
        ((px(782), px(112), px(1218), px(352)), px(34), rgba("#fff8e7", 240), rgba("#d7b15f", 255), rgba("#c49445", 255)),
        ((px(1324), px(132), px(1648), px(338)), px(30), rgba("#fff5ef", 238), rgba("#d7baa3", 255), rgba("#c7aa92", 255)),
        ((px(312), px(364), px(694), px(626)), px(34), rgba("#f6fff0", 236), rgba("#74c255", 255), rgba("#61aa43", 255)),
        ((px(1306), px(364), px(1692), px(626)), px(34), rgba("#fff5ea", 236), rgba("#cea589", 255), rgba("#b98b6f", 255)),
        ((px(298), px(684), px(694), px(956)), px(30), rgba("#fff6eb", 218), rgba("#d0ab88", 255), rgba("#c09268", 255)),
        ((px(1290), px(684), px(1702), px(962)), px(30), rgba("#fff7ef", 218), rgba("#cfaf93", 255), rgba("#bd9776", 255)),
    ]
    for rect, radius, top_fill, edge_fill, shadow_fill in pad_specs:
        draw_raised_pad(canvas, rect, radius, top_fill, edge_fill, shadow_fill)

    future_accents = [rgba("#b8d66b", 230), rgba("#cdb6e9", 230), rgba("#8dd0f2", 230), rgba("#f0c37c", 230), rgba("#9fe0c1", 230)]
    future_slots = [
        (px(694), px(154), px(782), px(256)),
        (px(1666), px(220), px(1766), px(334)),
        (px(720), px(698), px(818), px(798)),
        (px(1184), px(698), px(1282), px(798)),
        (px(910), px(860), px(1098), px(954)),
    ]
    for rect, accent in zip(future_slots, future_accents):
        draw_future_pad(canvas, rect, accent)

    for start, count, spacing in [
        ((px(162), px(236)), 3, px(30)),
        ((px(1710), px(782)), 3, px(28)),
        ((px(1762), px(844)), 2, px(30)),
    ]:
        draw_shrub_row(canvas, start, count, spacing, 1.0)

    for position in [(px(164), px(218)), (px(1822), px(242)), (px(1726), px(786))]:
        draw_tree_cluster(canvas, position, 0.7)

    assets = {
        "main": Image.open(ROOT / "design-assets/main_lab_direct.png").convert("RGBA"),
        "herbivore_lab": Image.open(ROOT / "design-assets/generated/final/herbivore_lab_chatgpt_v2_final.png").convert("RGBA"),
        "carnivore_lab": Image.open(ROOT / "design-assets/generated/final/carnivore_lab_chatgpt_v2_final.png").convert("RGBA"),
        "herbivore_pen": Image.open(ROOT / "design-assets/generated/final/herbivore_pen_chatgpt_v3_final.png").convert("RGBA"),
        "carnivore_pen": Image.open(ROOT / "design-assets/generated/final/carnivore_pen_chatgpt_v2_final.png").convert("RGBA"),
        "farm": Image.open(ROOT / "design-assets/generated/final/farm_district_chatgpt_v2_final.png").convert("RGBA"),
        "zoo": Image.open(ROOT / "design-assets/generated/final/zoo_district_chatgpt_v2_final.png").convert("RGBA"),
    }

    draw_pterosaur_platform(canvas, (px(118), px(348)), 0.94)
    paste_asset(canvas, assets["herbivore_lab"], px(514), px(360), px(334), shadow_offset=(0, px(10)), shadow_blur=16, shadow_alpha=72)
    paste_asset(canvas, assets["main"], px(1000), px(404), px(434), shadow_offset=(0, px(11)), shadow_blur=18, shadow_alpha=80)
    paste_asset(canvas, assets["carnivore_lab"], px(1488), px(364), px(340), shadow_offset=(0, px(10)), shadow_blur=16, shadow_alpha=72)
    draw_battle_gate(canvas, (px(1818), px(258)), 0.88)
    paste_asset(canvas, assets["herbivore_pen"], px(492), px(656), px(416), shadow_offset=(0, px(8)), shadow_blur=14, shadow_alpha=64)
    paste_asset(canvas, assets["carnivore_pen"], px(1490), px(660), px(420), shadow_offset=(0, px(8)), shadow_blur=14, shadow_alpha=66)
    paste_asset(canvas, assets["farm"], px(494), px(1002), px(362), shadow_offset=(0, px(8)), shadow_blur=14, shadow_alpha=70)
    paste_asset(canvas, assets["zoo"], px(1498), px(1008), px(366), shadow_offset=(0, px(8)), shadow_blur=14, shadow_alpha=70)
    draw_marine_platform(canvas, (px(1846), px(786)), 0.92)

    embellish = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    draw_embellish = ImageDraw.Draw(embellish)
    for x in [px(250), px(536), px(1480), px(1782)]:
        draw_embellish.arc((x - px(104), px(748), x + px(104), px(850)), 200, 332, fill=rgba("#ffffff", 170), width=px(5))
    draw_embellish.arc((px(688), px(910), px(1318), px(1028)), 188, 352, fill=rgba("#ffffff", 145), width=px(4))
    for center in [(px(828), px(474)), (px(902), px(468)), (px(1096), px(474)), (px(1170), px(468)), (px(950), px(620)), (px(1050), px(620))]:
        draw_embellish.ellipse((center[0] - px(5), center[1] - px(5), center[0] + px(5), center[1] + px(5)), fill=rgba("#fff6de", 255))
    canvas.alpha_composite(embellish)

    draw_sea_arc(canvas, (px(0), px(540), px(460), px(1044)), 250, 338, rgba("#ffffff", 135), px(5))
    draw_sea_arc(canvas, (px(1550), px(540), px(2000), px(1010)), 200, 300, rgba("#ffffff", 135), px(5))

    return canvas


if __name__ == "__main__":
    image = build_map()
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    image.save(OUTPUT)
    FINAL_OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    image.save(FINAL_OUTPUT)
    print(f"saved {OUTPUT}")
    print(f"saved {FINAL_OUTPUT}")
