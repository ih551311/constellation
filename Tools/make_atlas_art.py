# 별자리 도감 화면의 종이와 잉크 그림을 만든다. 실행: python Tools/make_atlas_art.py
# 잉크 그림은 흰색으로 만들고, 색은 유니티의 Image.color로 입힌다.
import math
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = Path(__file__).resolve().parent.parent / "Assets/Art/Atlas"
S = 3  # 크게 그린 뒤 줄여서 선을 매끈하게 한다
rng = np.random.default_rng(12)


def noise(w, h, cell):
    grid = rng.random((max(2, h // cell + 2), max(2, w // cell + 2))) * 255
    return np.asarray(Image.fromarray(grid.astype(np.uint8)).resize((w, h), Image.BICUBIC), float) / 255


def wobble(points, amount, step=14):
    """손으로 그은 것처럼 조금씩 흔들리는 선."""
    out = []
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        n = max(2, int(math.hypot(x1 - x0, y1 - y0) / step))
        drift = np.convolve(rng.normal(0, amount, n + 5), np.ones(6) / 6, "valid")[:n]
        length = math.hypot(x1 - x0, y1 - y0) or 1
        nx, ny = -(y1 - y0) / length, (x1 - x0) / length
        for i in range(n):
            t = i / n
            fade = math.sin(math.pi * t)
            out.append((x0 + (x1 - x0) * t + nx * drift[i] * fade, y0 + (y1 - y0) * t + ny * drift[i] * fade))
    return out + [points[-1]]


def stroke(draw, points, width, fill=255, amount=3.0):
    """굵기가 고르지 않은 펜 선."""
    pts = wobble([(x * S, y * S) for x, y in points], amount * S)
    phase = rng.random() * 6
    for i, (x, y) in enumerate(pts):
        nxt = pts[min(i + 1, len(pts) - 1)]
        for k in range(8):
            px, py = x + (nxt[0] - x) * k / 8, y + (nxt[1] - y) * k / 8
            r = width * S / 2 * (0.82 + 0.25 * math.sin(phase + (i + k / 8) * 0.55))
            draw.ellipse((px - r, py - r, px + r, py + r), fill=fill)


def star_points(cx, cy, r, turn=0.0, inner=0.45, jitter=0.05):
    pts = []
    for i in range(10):
        a = -math.pi / 2 + turn + i * math.pi / 5
        rr = r * (1 if i % 2 == 0 else inner) * (1 + rng.normal(0, jitter))
        pts.append((cx + rr * math.cos(a), cy + rr * math.sin(a)))
    return pts


def ink(size, paint, dry=0.0):
    w, h = size
    mask = Image.new("L", (w * S, h * S), 0)
    paint(ImageDraw.Draw(mask))
    mask = np.asarray(mask.resize((w, h), Image.LANCZOS), float) / 255
    if dry:
        grain = noise(w, h, 3) * 0.6 + noise(w, h, 14) * 0.4
        mask *= np.clip((grain - dry) * 6, 0, 1) * 0.35 + 0.65 * (grain > dry * 0.8)
    rgba = np.full((h, w, 4), 255, np.uint8)
    rgba[..., 3] = (mask * 255).astype(np.uint8)
    return Image.fromarray(rgba)


def paper(w, h, tear, paint):
    tone = noise(w, h, 260) * 0.45 + noise(w, h, 70) * 0.3 + noise(w, h, 4) * 0.25
    edge = np.minimum.reduce([*np.meshgrid(np.minimum(np.arange(w), w - 1 - np.arange(w)),
                                           np.minimum(np.arange(h), h - 1 - np.arange(h)))]).astype(float)
    rough = noise(w, h, 40) * 0.6 + noise(w, h, 9) * 0.4
    alpha = np.clip(edge - rough * tear, 0, 1)
    light, dark = np.array([243, 230, 199.0]), np.array([221, 199, 156.0])
    color = light + (dark - light) * np.clip((tone - 0.3) * 1.5, 0, 1)[..., None]
    burn = np.exp(-np.clip(edge - rough * tear, 0, None) / (tear * 1.6))[..., None]
    color = color * (1 - 0.32 * burn)

    layer = Image.new("L", (w * S, h * S), 0)
    paint(ImageDraw.Draw(layer))
    lines = np.asarray(layer.resize((w, h), Image.LANCZOS), float)[..., None] / 255
    color = color * (1 - lines) + np.array([120, 84, 48.0]) * lines
    return Image.fromarray(np.dstack([color, alpha * 255]).clip(0, 255).astype(np.uint8))


def page(d):
    w, h, m = 860, 1000, 34
    # 뒤에 깔린 별자리판의 원과 방위선은 아주 옅게
    for r in (250, 400, 560):
        stroke(d, [(760 + r * math.cos(a / 30 * math.pi), 900 + r * math.sin(a / 30 * math.pi)) for a in range(28, 48)], 1.5, 46, 0.6)
    for a in range(182, 275, 15):
        t = math.radians(a)
        stroke(d, [(760 + 250 * math.cos(t), 900 + 250 * math.sin(t)), (760 + 700 * math.cos(t), 900 + 700 * math.sin(t))], 1.3, 40, 0.6)
    d.rectangle((0, 0, w * S, m * S), fill=0); d.rectangle((0, 0, m * S, h * S), fill=0)
    d.rectangle(((w - m) * S, 0, w * S, h * S), fill=0); d.rectangle((0, (h - m) * S, w * S, h * S), fill=0)
    # 별자리판 눈금이 있는 테두리
    for inset, width in ((m, 2.6), (m + 15, 1.4)):
        a, b, c, e = inset, inset, w - inset, h - inset
        for seg in ([(a, b), (c, b)], [(c, b), (c, e)], [(c, e), (a, e)], [(a, e), (a, b)]):
            stroke(d, seg, width, 200, 1.2)
    for i, x in enumerate(range(m + 27, w - m - 20, 12)):
        long = 13 if i % 5 == 0 else 7
        for y, s in ((m, 1), (h - m, -1)):
            d.line((x * S, y * S, x * S, (y + s * long) * S), fill=170, width=4)
    for i, y in enumerate(range(m + 27, h - m - 20, 12)):
        long = 13 if i % 5 == 0 else 7
        for x, s in ((m, 1), (w - m, -1)):
            d.line((x * S, y * S, (x + s * long) * S, y * S), fill=170, width=4)


def tag(d):
    w, h, m = 380, 84, 11
    for seg in ([(m, m), (w - m, m + 1)], [(w - m, m - 3), (w - m, h - m + 3)], [(w - m + 3, h - m), (m - 2, h - m)], [(m, h - m + 2), (m, m - 3)]):
        stroke(d, seg, 2, 190, 1.4)


# 무기는 이 게임답게 작은 별자리로 그린다: (별 자리, 이을 선, 큰 별)
WEAPONS = {
    "Tank": ([(80, 24), (132, 44), (128, 96), (80, 138), (32, 96), (28, 44), (80, 76)],
             [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 0), (0, 6), (6, 3)], {6}),
    "Melee": ([(132, 22), (72, 84), (48, 62), (94, 108), (32, 130)],
              [(0, 1), (1, 4), (2, 1), (1, 3)], {0}),
    "Ranged": ([(46, 20), (104, 40), (124, 80), (104, 120), (46, 140), (22, 80), (146, 80)],
               [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 0), (5, 2), (2, 6)], {6}),
    "Healer": ([(100, 18), (66, 26), (52, 56), (72, 84), (106, 82), (84, 54), (64, 142)],
               [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 0), (3, 6)], {6}),
}


def weapon(stars, links, big):
    def paint(d):
        for a, b in links:
            (x0, y0), (x1, y1) = stars[a], stars[b]
            n = math.hypot(x1 - x0, y1 - y0)
            ga, gb = ((15 if i in big else 10) / n for i in (a, b))  # 별 앞에서 선을 끊는다
            stroke(d, [(x0 + (x1 - x0) * ga, y0 + (y1 - y0) * ga), (x1 - (x1 - x0) * gb, y1 - (y1 - y0) * gb)], 2.8, 255, 1.0)
        for i, (x, y) in enumerate(stars):
            d.polygon([(px * S, py * S) for px, py in star_points(x, y, 13 if i in big else 8, rng.normal(0, 0.2))], fill=255)
    return ink((160, 160), paint)


OUT.mkdir(parents=True, exist_ok=True)
paper(860, 1000, 16, page).save(OUT / "Page.png")
paper(380, 84, 6, tag).save(OUT / "Tag.png")
for name, parts in WEAPONS.items():
    weapon(*parts).save(OUT / f"{name}.png")

ink((120, 120), lambda d: d.polygon([(x * S, y * S) for x, y in star_points(60, 62, 52, 0.06, 0.5, 0.03)], fill=255), 0.3).save(OUT / "Stamp.png")


def sky_star():
    """밤하늘에서 찍는 별. 밝은 배경에서도 보이게 남색 테두리를 두른다."""
    shape = star_points(64, 67, 50, 0.05, 0.5, 0.02)
    def fill(grow):
        im = Image.new("L", (128 * S, 128 * S), 0)
        d = ImageDraw.Draw(im)
        pts = [(x * S, y * S) for x, y in shape]
        d.polygon(pts, fill=255)
        d.line(pts + pts[:2], fill=255, width=grow * S, joint="curve")
        return np.asarray(im.resize((128, 128), Image.LANCZOS), float) / 255
    body, edge = fill(6), fill(18)
    color = np.array([24, 28, 62.0]) * (1 - body[..., None]) + 255 * body[..., None]
    return Image.fromarray(np.dstack([color, edge * 255]).astype(np.uint8))


ink((560, 12), lambda d: stroke(d, [(6, 6), (554, 6)], 2.6, 255, 1.6)).save(OUT / "Underline.png")
ink((190, 190), lambda d: stroke(d, [(95 + (80 + a * 0.12) * math.cos(a / 8), 95 + (76 + a * 0.12) * math.sin(a / 8)) for a in range(-8, 48)], 3.2, 255, 1.0)).save(OUT / "Ring.png")
sky_star().save(OUT / "SkyStar.png")


# 스킬도 작은 별자리로 그린다. 이름은 Skills.cs의 id와 같다
SKILLS = {
    # 둥근 지붕이 별 하나를 덮는다
    "StarShield": ([(22, 112), (36, 58), (80, 30), (124, 58), (138, 112), (80, 104)], [(0, 1), (1, 2), (2, 3), (3, 4), (0, 4)], {5}),
    # 크게 뜬 눈
    "Taunt": ([(16, 80), (54, 48), (106, 48), (144, 80), (106, 112), (54, 112), (80, 80)], [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 0)], {6}),
    # 소용돌이
    "Whirl": ([(80, 80), (100, 66), (108, 92), (78, 112), (46, 92), (52, 48), (98, 28), (140, 62)], [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 7)], {7}),
    # 나란한 칼자국 셋
    "Flurry": ([(28, 98), (74, 24), (54, 122), (108, 34), (84, 138), (136, 56)], [(0, 1), (2, 3), (4, 5)], {1, 3, 5}),
    # 비스듬히 떨어지는 별 셋
    "MeteorShower": ([(40, 84), (76, 28), (84, 128), (128, 58), (112, 74), (136, 30)], [(0, 1), (2, 3)], {0, 2}),
    # 과녁에 꽂히는 화살
    "StarStrike": ([(80, 136), (80, 34), (54, 62), (106, 62), (60, 118), (100, 118)], [(0, 1), (1, 2), (1, 3)], {1}),
    # 심장
    "StardustHeal": ([(80, 136), (28, 84), (34, 44), (62, 34), (80, 58), (98, 34), (126, 44), (132, 84)], [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 7), (7, 0)], {4}),
    # 펄럭이는 깃발
    "TwinkleCheer": ([(44, 142), (44, 24), (92, 40), (136, 26), (130, 80), (88, 92), (44, 78)], [(0, 6), (6, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6)], {1}),
}


def card(d):
    w, h = 200, 270
    for inset, width in ((13, 2.2), (20, 1.1)):
        a, c, e = inset, w - inset, h - inset
        for seg in ([(a, a), (c, a)], [(c, a), (c, e)], [(c, e), (a, e)], [(a, e), (a, a)]):
            stroke(d, seg, width, 190, 0.9)


def blot():
    """역할 색을 칠하는 수채화 얼룩."""
    y, x = np.mgrid[0:160, 0:160]
    angle, far = np.arctan2(y - 80, x - 80), np.hypot(x - 80, y - 80)
    edge = 60 + 5 * np.sin(angle * 3 + 1) + 4 * np.sin(angle * 5) + 2.5 * np.sin(angle * 9 + 2)
    inside = np.clip((edge - far) / 3, 0, 1)
    rim = np.exp(-((edge - far - 3) / 4) ** 2) * 0.35  # 물감이 가장자리에 고인 자국
    alpha = inside * np.clip(0.42 + 0.22 * noise(160, 160, 30) + rim, 0, 1)
    rgba = np.full((160, 160, 4), 255, np.uint8)
    rgba[..., 3] = (alpha * 255).astype(np.uint8)
    return Image.fromarray(rgba)


for name, parts in SKILLS.items():
    weapon(*parts).save(OUT / f"{name}.png")
paper(200, 270, 7, card).save(OUT / "Card.png")
paper(620, 76, 6, lambda d: None).save(OUT / "Strip.png")
blot().save(OUT / "Blot.png")


# 로비의 메달 버튼에 넣는 그림도 작은 별자리다
ICONS = {
    "Camera": ([(18, 54), (54, 54), (64, 36), (98, 36), (108, 54), (142, 54), (142, 124), (18, 124), (80, 88)],
               [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 7), (7, 0)], {8}),
    "Book": ([(80, 44), (22, 34), (22, 116), (80, 130), (138, 116), (138, 34), (50, 74), (110, 74)],
             [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 0), (0, 3)], {6, 7}),
    "Shop": ([(18, 64), (36, 30), (124, 30), (142, 64), (32, 134), (128, 134), (80, 98)],
             [(0, 1), (1, 2), (2, 3), (3, 0), (0, 4), (4, 5), (5, 3)], {6}),
    "Trophy": ([(40, 26), (120, 26), (108, 80), (80, 100), (52, 80), (54, 140), (106, 140), (80, 58)],
               [(0, 1), (1, 2), (2, 3), (3, 4), (4, 0), (3, 5), (5, 6), (6, 3)], {7}),
    "Gear": ([(80 + 56 * math.cos(math.pi / 8 + i * math.pi / 4), 80 + 56 * math.sin(math.pi / 8 + i * math.pi / 4)) for i in range(8)] + [(80, 80)],
             [(i, (i + 1) % 8) for i in range(8)], {8}),
    "Deploy": ([(80, 46), (80, 124), (22, 24), (34, 84), (138, 24), (126, 84)],
               [(0, 2), (2, 3), (3, 0), (0, 4), (4, 5), (5, 0), (0, 1)], {0}),
}


def medal(size=360):
    """나침반 바늘이 여덟 개 달린 둥근 종이 메달."""
    c = size / 2
    needles = Image.new("L", (size * S, size * S), 0)
    d = ImageDraw.Draw(needles)
    for i in range(16):
        a = i * math.pi / 8
        far = c - 6 if i % 4 == 0 else c - 20 if i % 2 == 0 else c - 36
        half = 0.13 if i % 2 == 0 else 0.07
        d.polygon([((c + far * math.sin(a)) * S, (c - far * math.cos(a)) * S)] +
                  [((c + (c - 44) * math.sin(a + k)) * S, (c - (c - 44) * math.cos(a + k)) * S) for k in (half, -half)], fill=255)
    needles = np.asarray(needles.resize((size, size), Image.LANCZOS), float)[..., None] / 255

    y, x = np.mgrid[0:size, 0:size]
    far = np.hypot(x - c + 0.5, y - c + 0.5)
    disc = np.clip(c - 42 + 1.5 * np.sin(np.arctan2(y - c, x - c) * 11) - far, 0, 1)[..., None]
    sheet = np.asarray(paper(size + 80, size + 80, 6, lambda _: None).crop((40, 40, size + 40, size + 40)), float)[..., :3]
    sheet *= (1 - 0.28 * np.exp(-np.clip(c - 42 - far, 0, None) / 12))[..., None]

    def rings(d):
        for r, w in ((c - 56, 2.4), (c - 66, 1.3)):
            stroke(d, [(c + r * math.cos(k / 24 * math.pi), c + r * math.sin(k / 24 * math.pi)) for k in range(49)], w, 200, 0.5)
        for k in range(72):
            a, long = k * math.pi / 36, 8 if k % 6 == 0 else 5
            d.line([((c + r * math.cos(a)) * S, (c + r * math.sin(a)) * S) for r in (c - 57, c - 57 - long)], fill=170, width=4)
    layer = Image.new("L", (size * S, size * S), 0)
    rings(ImageDraw.Draw(layer))
    ink_lines = np.asarray(layer.resize((size, size), Image.LANCZOS), float)[..., None] / 255
    sheet = sheet * (1 - ink_lines) + np.array([120, 84, 48.0]) * ink_lines
    metal = np.array([176, 134, 78.0]) * (0.86 + 0.28 * noise(size, size, 24)[..., None])
    color = metal * (1 - disc) + sheet * disc
    return Image.fromarray(np.dstack([color, np.maximum(needles, disc)[..., 0] * 255]).clip(0, 255).astype(np.uint8))


for name, parts in ICONS.items():
    weapon(*parts).save(OUT / f"{name}.png")
medal().save(OUT / "Medal.png")
paper(1500, 900, 16, lambda _: None).save(OUT / "Sheet.png")
paper(330, 430, 8, lambda d: [stroke(d, seg, w, 190, 0.9) for i, w in ((15, 2.2), (23, 1.1)) for seg in
      ([(i, i), (330 - i, i)], [(330 - i, i), (330 - i, 430 - i)], [(330 - i, 430 - i), (i, 430 - i)], [(i, 430 - i), (i, i)])]).save(OUT / "FairyCard.png")


def painted(size, shapes):
    """색을 칠하고 잉크로 테두리를 두른 작은 그림: (모양, 색) 목록."""
    color, alpha = np.zeros((size, size, 3)), np.zeros((size, size, 1))
    for points, rgb in shapes:
        im = Image.new("L", (size * S, size * S), 0)
        ImageDraw.Draw(im).polygon([(x * S, y * S) for x, y in points], fill=255)
        fill = np.asarray(im.resize((size, size), Image.LANCZOS), float)[..., None] / 255
        im = Image.new("L", (size * S, size * S), 0)
        stroke(ImageDraw.Draw(im), list(points) + [points[0]], size / 26, 255, 0.5)
        line = np.asarray(im.resize((size, size), Image.LANCZOS), float)[..., None] / 255
        wash = np.array(rgb, float) * (0.9 + 0.2 * noise(size, size, size // 5)[..., None])
        color = color * (1 - fill) + wash * fill
        color = color * (1 - line) + np.array([74, 46, 24.0]) * line
        alpha = np.maximum(alpha, np.maximum(fill, line))
    return Image.fromarray(np.dstack([color, alpha * 255]).clip(0, 255).astype(np.uint8))


def circle(cx, cy, r, n=40):
    return [(cx + r * math.cos(k * 2 * math.pi / n), cy + r * math.sin(k * 2 * math.pi / n)) for k in range(n)]


painted(128, [(circle(64, 64, 54), (232, 178, 74)), (star_points(64, 66, 34, 0, 0.5, 0.02), (250, 218, 130))]).save(OUT / "Coin.png")
painted(128, [([(34, 20), (94, 20), (118, 50), (64, 114), (10, 50)], (120, 206, 176)), ([(44, 50), (84, 50), (64, 110)], (168, 232, 206)),
              ([(34, 20), (64, 50), (94, 20)], (196, 242, 224))]).save(OUT / "Gem.png")
painted(128, [([(66, 40), (120, 40), (120, 100), (66, 100)], (150, 118, 84)), ([(74, 52), (112, 52), (112, 88), (74, 88)], (52, 66, 112)),
              ([(14, 26), (74, 26), (74, 114), (14, 114)], (196, 84, 60)), ([(14, 50), (74, 50), (74, 88), (14, 88)], (240, 214, 160)),
              ([(32, 10), (56, 10), (56, 26), (32, 26)], (120, 92, 66)), (star_points(44, 70, 14, 0, 0.5, 0.02), (232, 178, 74))]).save(OUT / "Film.png")


# 15번에서 더한 스킬 9종의 그림
MORE_SKILLS = {
    # 방패에서 번져 나가는 물결
    "StarWave": ([(30, 80), (62, 44), (74, 80), (62, 116), (98, 28), (118, 80), (98, 132), (142, 80)],
                 [(1, 2), (2, 3), (4, 5), (5, 6)], {0}),
    # 성벽
    "SturdyStar": ([(26, 128), (26, 48), (54, 48), (54, 72), (80, 72), (106, 72), (106, 48), (134, 48), (134, 128), (80, 104)],
                   [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 7), (7, 8), (8, 0)], {9}),
    # 두 팔로 감싼 별
    "Embrace": ([(80, 74), (36, 34), (24, 82), (48, 126), (80, 138), (112, 126), (136, 82), (124, 34)],
                [(1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 7)], {0}),
    # 별 셋을 꿰고 나가는 화살
    "PiercingLight": ([(20, 140), (52, 108), (82, 78), (138, 22), (104, 24), (136, 56)],
                      [(0, 1), (1, 2), (2, 3), (3, 4), (3, 5)], {1, 2}),
    # 나란히 날아가는 화살 셋
    "RapidStars": ([(20, 44), (112, 30), (30, 86), (138, 72), (20, 130), (112, 116)],
                   [(0, 1), (2, 3), (4, 5)], {1, 3, 5}),
    # 과녁
    "StarMark": ([(80, 80), (80, 20), (122, 38), (140, 80), (122, 122), (80, 140), (38, 122), (20, 80), (38, 38)],
                 [(1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 7), (7, 8), (8, 1)], {0}),
    # 사방으로 터지는 별
    "BurstingStar": ([(80, 80), (80, 20), (134, 50), (134, 112), (80, 142), (26, 112), (26, 50)],
                     [(0, 1), (0, 2), (0, 3), (0, 4), (0, 5), (0, 6)], {0}),
    # 뜬 눈
    "DazzlingLight": ([(18, 88), (50, 58), (110, 58), (142, 88), (110, 118), (50, 118), (80, 88), (80, 22), (34, 32), (126, 32)],
                      [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 0)], {6}),
    # 휘감는 바람
    "StarWind": ([(18, 66), (96, 66), (120, 44), (96, 24), (18, 98), (118, 98), (142, 120), (114, 140)],
                 [(0, 1), (1, 2), (2, 3), (4, 5), (5, 6), (6, 7)], {3, 7}),
}
for name, parts in MORE_SKILLS.items():
    weapon(*parts).save(OUT / f"{name}.png")
