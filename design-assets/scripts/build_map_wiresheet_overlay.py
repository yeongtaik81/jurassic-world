from __future__ import annotations

from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


ROOT = Path("/Users/yeongtaik/git/jurassic world")
SOURCE = ROOT / "design-assets/concepts/ranch_map_diorama_concept_v1.png"
OUTPUT = ROOT / "design-assets/concepts/ranch_map_diorama_wiresheet_v1.png"

FONT_CANDIDATES = [
    "/System/Library/Fonts/AppleSDGothicNeo.ttc",
    "/System/Library/Fonts/Supplemental/AppleGothic.ttf",
    "/System/Library/Fonts/Supplemental/Arial Unicode.ttf",
]

ZONES = [
    {
        "label": "초식 연구소",
        "key": "HERB LAB",
        "rect": (180, 120, 500, 300),
        "color": (112, 196, 98, 112),
    },
    {
        "label": "메인 연구소",
        "key": "MAIN LAB",
        "rect": (560, 82, 980, 300),
        "color": (255, 199, 73, 128),
    },
    {
        "label": "육식 연구소",
        "key": "CARN LAB",
        "rect": (1015, 120, 1350, 300),
        "color": (205, 127, 89, 120),
    },
    {
        "label": "전투 게이트",
        "key": "BATTLE",
        "rect": (1245, 264, 1490, 430),
        "color": (235, 114, 101, 118),
    },
    {
        "label": "익룡 연구소",
        "key": "PTERO",
        "rect": (16, 380, 185, 620),
        "color": (83, 194, 221, 118),
    },
    {
        "label": "초식 우리",
        "key": "HERB PEN",
        "rect": (170, 330, 565, 565),
        "color": (81, 187, 89, 110),
    },
    {
        "label": "공용 광장",
        "key": "PLAZA",
        "rect": (585, 390, 965, 740),
        "color": (255, 247, 173, 118),
    },
    {
        "label": "육식 우리",
        "key": "CARN PEN",
        "rect": (995, 330, 1388, 580),
        "color": (183, 118, 84, 110),
    },
    {
        "label": "농장 지구",
        "key": "FARM",
        "rect": (132, 660, 485, 882),
        "color": (115, 199, 102, 116),
    },
    {
        "label": "확장 패드",
        "key": "FUTURE",
        "rect": (602, 760, 945, 920),
        "color": (241, 241, 241, 104),
    },
    {
        "label": "동물원 지구",
        "key": "ZOO",
        "rect": (1005, 652, 1392, 888),
        "color": (220, 196, 119, 112),
    },
    {
        "label": "해양 연구소",
        "key": "MARINE",
        "rect": (1340, 790, 1525, 985),
        "color": (89, 182, 233, 122),
    },
]

EXTENSION_BANDS = [
    {
        "label": "좌측 확장",
        "rect": (0, 0, 150, 1024),
        "color": (102, 184, 255, 52),
    },
    {
        "label": "우측 확장",
        "rect": (1386, 0, 1536, 1024),
        "color": (102, 184, 255, 52),
    },
]


def load_font(size: int) -> ImageFont.FreeTypeFont | ImageFont.ImageFont:
    for candidate in FONT_CANDIDATES:
        path = Path(candidate)
        if path.exists():
            return ImageFont.truetype(str(path), size=size)
    return ImageFont.load_default()


def draw_label(
    draw: ImageDraw.ImageDraw,
    rect: tuple[int, int, int, int],
    label: str,
    key: str,
    fill: tuple[int, int, int, int],
    title_font: ImageFont.ImageFont,
    body_font: ImageFont.ImageFont,
) -> None:
    x1, y1, x2, _ = rect
    text = f"{label}"
    sub = key
    title_box = draw.textbbox((0, 0), text, font=title_font)
    body_box = draw.textbbox((0, 0), sub, font=body_font)
    width = max(title_box[2] - title_box[0], body_box[2] - body_box[0]) + 28
    height = (title_box[3] - title_box[1]) + (body_box[3] - body_box[1]) + 22
    pill = (x1 + 12, y1 + 12, x1 + 12 + width, y1 + 12 + height)
    draw.rounded_rectangle(pill, radius=18, fill=(255, 255, 255, 228), outline=fill[:3] + (220,), width=3)
    draw.text((pill[0] + 14, pill[1] + 8), text, font=title_font, fill=(46, 42, 36, 255))
    draw.text((pill[0] + 14, pill[1] + 8 + (title_box[3] - title_box[1]) + 2), sub, font=body_font, fill=(84, 78, 70, 230))
    draw.rounded_rectangle((x1, y1, x2, rect[3]), radius=28, outline=fill[:3] + (255,), width=5)


def main() -> None:
    image = Image.open(SOURCE).convert("RGBA")
    overlay = Image.new("RGBA", image.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(overlay)
    title_font = load_font(28)
    label_font = load_font(14)
    band_font = load_font(20)
    header_font = load_font(30)
    small_font = load_font(16)

    for band in EXTENSION_BANDS:
        draw.rectangle(band["rect"], fill=band["color"])
        text_box = draw.textbbox((0, 0), band["label"], font=band_font)
        text_w = text_box[2] - text_box[0]
        text_h = text_box[3] - text_box[1]
        cx = max(band["rect"][0] + 14, min((band["rect"][0] + band["rect"][2] - text_w) / 2, band["rect"][2] - text_w - 14))
        cy = 186 if band["rect"][0] == 0 else 1024 - text_h - 186
        draw.rounded_rectangle(
            (cx - 14, cy - 10, cx + text_w + 14, cy + text_h + 10),
            radius=18,
            fill=(255, 255, 255, 194),
            outline=(117, 185, 255, 220),
            width=2,
        )
        draw.text((cx, cy), band["label"], font=band_font, fill=(53, 90, 134, 255))

    for zone in ZONES:
        rect = zone["rect"]
        color = zone["color"]
        draw.rounded_rectangle(rect, radius=28, fill=color, outline=color[:3] + (255,), width=4)
        draw_label(draw, rect, zone["label"], zone["key"], color, title_font, label_font)

    banner = (38, 28, 1498, 150)
    draw.rounded_rectangle(banner, radius=30, fill=(255, 255, 255, 208), outline=(80, 69, 49, 210), width=3)
    draw.text((64, 52), "Dino Frontier Ranch Map Wiresheet v1", font=header_font, fill=(58, 47, 31, 255))
    draw.text(
        (64, 96),
        "중앙 디오라마 유지 + 좌측 익룡 절벽 확장 + 우측 해양/게이트 확장 + 중앙 광장 활성화",
        font=small_font,
        fill=(93, 82, 68, 235),
    )

    result = Image.alpha_composite(image, overlay)
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    result.save(OUTPUT)
    print(OUTPUT)


if __name__ == "__main__":
    main()
