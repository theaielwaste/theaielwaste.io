#!/usr/bin/env python3
"""Regenerate favicons and the default Open Graph card from the GitHub avatar.

The profile repo has no vector logo. Source of the mark is the public avatar
at https://avatars.githubusercontent.com/u/29011220 (highest file GitHub
returns is 460×460 JPEG). Requires Pillow. Not part of `npm run build`.

    python3 scripts/build-brand.py /path/to/avatar.jpg
"""

from __future__ import annotations

import base64
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[1]
SERIF = "/usr/share/fonts/truetype/liberation/LiberationSerif-Bold.ttf"
SERIF_ITALIC = "/usr/share/fonts/truetype/liberation/LiberationSerif-Italic.ttf"
SANS = "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf"

INK = (26, 18, 16)
CREAM = (246, 241, 232)
EMBER = (246, 179, 154)
DRAGON = (186, 60, 39)
BLACK = (16, 14, 12)


def emblem_from(src: Image.Image) -> Image.Image:
    """Dragon and mountains, without the wordmark along the bottom."""
    rgb = src.convert("RGB")
    width, height = rgb.size
    pixels = rgb.load()

    def is_cream(r: int, g: int, b: int) -> bool:
        return r > 170 and g > 145 and b > 110 and abs(r - g) < 55

    def is_red(r: int, g: int, b: int) -> bool:
        return r > 80 and r > g + 25 and r > b + 25

    wordmark_y = height
    for y in range(height // 2, height):
        cream = 0
        red = 0
        for x in range(width):
            r, g, b = pixels[x, y]
            if is_cream(r, g, b):
                cream += 1
            elif is_red(r, g, b):
                red += 1
        if cream > 40 and cream > red:
            wordmark_y = y
            break

    min_x, min_y, max_x, max_y = width, height, 0, 0
    limit = max(0, wordmark_y - 6)
    for y in range(limit):
        for x in range(width):
            r, g, b = pixels[x, y]
            if is_red(r, g, b):
                min_x = min(min_x, x)
                min_y = min(min_y, y)
                max_x = max(max_x, x)
                max_y = max(max_y, y)
    pad = 16
    min_x = max(0, min_x - pad)
    min_y = max(0, min_y - pad)
    max_x = min(width - 1, max_x + pad)
    max_y = min(limit - 1, max_y + pad)
    crop = rgb.crop((min_x, min_y, max_x + 1, max_y + 1))
    side = max(crop.size)
    square = Image.new("RGB", (side, side), BLACK)
    offset_x = (side - crop.size[0]) // 2
    offset_y = (side - crop.size[1]) // 2
    square.paste(crop, (offset_x, offset_y))
    return square


def save_png(image: Image.Image, path: Path, size: int) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    image.resize((size, size), Image.Resampling.LANCZOS).save(path, "PNG", optimize=True)


def write_favicon_svg(mark: Path, dest: Path) -> None:
    encoded = base64.b64encode(mark.read_bytes()).decode("ascii")
    dest.write_text(
        f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32" role="img" aria-label="theaielwaste.io">
  <image width="32" height="32" href="data:image/png;base64,{encoded}"/>
</svg>
''',
        encoding="utf-8",
    )


def write_og(mark: Image.Image, dest: Path) -> None:
    card = Image.new("RGB", (1200, 630), (28, 20, 18))
    draw = ImageDraw.Draw(card)
    # Quiet two-tone, matching the homepage band. No glow baked into the file.
    for x in range(1200):
        t = x / 1200
        draw.line([(x, 0), (x, 630)], fill=(
            int(42 + (22 - 42) * t),
            int(28 + (20 - 28) * t),
            int(24 + (18 - 24) * t),
        ))
    draw.rectangle((0, 0, 14, 630), fill=(224, 161, 90))
    logo = mark.resize((340, 340), Image.Resampling.LANCZOS)
    card.paste(logo, (72, 145))
    name_font = ImageFont.truetype(SERIF, 84)
    role_font = ImageFont.truetype(SERIF_ITALIC, 36)
    domain_font = ImageFont.truetype(SANS, 24)
    draw.text((460, 200), "Andrew Bell", font=name_font, fill=CREAM)
    draw.text((460, 320), "I love to figure out", font=role_font, fill=(240, 181, 156))
    draw.text((460, 372), "how things work.", font=role_font, fill=(240, 181, 156))
    draw.text((460, 470), "theaielwaste.io", font=domain_font, fill=(216, 195, 180))
    dest.parent.mkdir(parents=True, exist_ok=True)
    card.save(dest, "PNG", optimize=True)


def main() -> None:
    source = Path(sys.argv[1] if len(sys.argv) > 1 else "/tmp/brand/avatar-512.png")
    mark = emblem_from(Image.open(source))
    brand = ROOT / "public" / "brand"
    icons = ROOT / "public" / "icons"
    save_png(mark, brand / "mark.png", 320)
    save_png(mark, brand / "mark-80.png", 80)
    save_png(mark, brand / "mark-160.png", 160)
    save_png(mark, ROOT / "public" / "favicon-32x32.png", 32)
    save_png(mark, ROOT / "public" / "apple-touch-icon.png", 180)
    save_png(mark, icons / "icon-192.png", 192)
    save_png(mark, icons / "icon-512.png", 512)
    ico_base = mark.resize((64, 64), Image.Resampling.LANCZOS)
    ico_base.save(
        ROOT / "public" / "favicon.ico",
        format="ICO",
        sizes=[(16, 16), (32, 32), (48, 48)],
    )
    write_favicon_svg(icons / "icon-192.png", ROOT / "public" / "favicon.svg")
    write_og(mark, ROOT / "public" / "og.png")
    print("wrote brand assets from", source)


if __name__ == "__main__":
    main()
