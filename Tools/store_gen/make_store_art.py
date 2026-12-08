"""Store art for 7 Qaraqshy (A14-15 part C): 512x512 icon (RGBA) and 1024x500 feature graphic (RGB, no alpha).
Usage: python make_store_art.py <out_dir> [<unity_icon_path>]   (needs Pillow)"""
import sys, math
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter, ImageFont

FONT_BLACK = "/System/Library/Fonts/Supplemental/Arial Black.ttf"
FONT_UNICODE = "/System/Library/Fonts/Supplemental/Arial Unicode.ttf"   # has the Kazakh letters
SAND_TOP, SAND_BOTTOM = (255, 170, 60), (150, 50, 25)
NIGHT_TOP, NIGHT_BOTTOM = (20, 24, 48), (70, 30, 50)
GOLD, RED, WHITE = (255, 200, 70), (230, 50, 40), (255, 255, 255)


def gradient(size, top, bottom):
    w, h = size
    img = Image.new("RGB", size)
    px = img.load()
    for y in range(h):
        t = y / (h - 1)
        c = tuple(int(a + (b - a) * t) for a, b in zip(top, bottom))
        for x in range(w):
            px[x, y] = c
    return img


def crosshair(draw, cx, cy, r, width, color):
    draw.ellipse([cx - r, cy - r, cx + r, cy + r], outline=color, width=width)
    gap = r * 0.35
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        draw.line([cx + dx * gap, cy + dy * gap, cx + dx * r * 1.35, cy + dy * r * 1.35], fill=color, width=width)
    draw.ellipse([cx - width, cy - width, cx + width, cy + width], fill=color)


def shadow_text(img, xy, text, font, fill, anchor="mm", blur=6, offset=6):
    layer = Image.new("RGBA", img.size, (0, 0, 0, 0))
    ImageDraw.Draw(layer).text((xy[0] + offset, xy[1] + offset), text, font=font, fill=(0, 0, 0, 170), anchor=anchor)
    img.alpha_composite(layer.filter(ImageFilter.GaussianBlur(blur)))
    ImageDraw.Draw(img).text(xy, text, font=font, fill=fill, anchor=anchor)


def icon(size=512):
    bg = gradient((size, size), SAND_TOP, SAND_BOTTOM).convert("RGBA")
    d = ImageDraw.Draw(bg)
    crosshair(d, size * 0.5, size * 0.5, size * 0.36, size // 40, (255, 255, 255, 90))
    shadow_text(bg, (size * 0.5, size * 0.46), "7", ImageFont.truetype(FONT_BLACK, int(size * 0.62)), WHITE)
    shadow_text(bg, (size * 0.5, size * 0.85), "QARAQSHY", ImageFont.truetype(FONT_BLACK, int(size * 0.105)), GOLD, blur=4, offset=4)
    # rounded corners: Google Play masks icons itself, but the alpha keeps it clean in Unity too
    mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, size - 1, size - 1], radius=size // 6, fill=255)
    out = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    out.paste(bg, (0, 0), mask)
    return out


def feature(w=1024, h=500):
    img = gradient((w, h), NIGHT_TOP, NIGHT_BOTTOM).convert("RGBA")
    d = ImageDraw.Draw(img)
    # desert dunes + crate silhouettes
    d.polygon([(0, h), (0, h * 0.72), (w * 0.3, h * 0.62), (w * 0.62, h * 0.74), (w, h * 0.6), (w, h)], fill=(120, 60, 35))
    d.polygon([(0, h), (0, h * 0.85), (w * 0.45, h * 0.78), (w, h * 0.88), (w, h)], fill=(80, 40, 30))
    for x, s in ((120, 70), (190, 50), (860, 80)):
        d.rectangle([x, h * 0.86 - s, x + s, h * 0.86], fill=(45, 28, 25))
    d.ellipse([w * 0.78, h * 0.08, w * 0.78 + 90, h * 0.08 + 90], fill=(255, 230, 170))   # moon
    crosshair(d, w * 0.78, h * 0.52, 95, 7, RED)
    shadow_text(img, (w * 0.36, h * 0.36), "7 QARAQSHY", ImageFont.truetype(FONT_BLACK, 92), WHITE)
    shadow_text(img, (w * 0.36, h * 0.56), "7 ҚАРАҚШЫ · 7 РАЗБОЙНИКОВ", ImageFont.truetype(FONT_UNICODE, 36), GOLD, blur=3, offset=3)
    return img.convert("RGB")   # feature graphic: no alpha


def main():
    out = Path(sys.argv[1])
    out.mkdir(parents=True, exist_ok=True)
    ic = icon()
    ic.save(out / "icon_512.png")
    feature().save(out / "feature_1024x500.png")
    if len(sys.argv) > 2:
        ic.save(sys.argv[2])
    print("written:", *(p.name for p in sorted(out.glob("*.png"))))


if __name__ == "__main__":
    main()
