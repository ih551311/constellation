# 받아 둔 Deep Space Skybox Pack의 GalaxyFire 하늘에서 별을 지우고 남색과 보라색으로 바꾼다.
# 별이 있어도 되는 화면을 위해, 원래 별빛을 은은하게 되살린 그림도 함께 만든다(이름 끝에 _stars).
# 실행: python Tools/make_space_sky.py
# 결과(Assets/SpaceSky)는 에셋을 고친 것이라 깃허브에 올리지 않는다.
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter

ROOT = Path(__file__).resolve().parent.parent / "Assets"
SOURCE = ROOT / "DeepSpaceSkyboxPack/GalaxyFire/Textures"
OUT = ROOT / "SpaceSky"

NIGHT = np.array([13, 19, 44.0])     # 빈 하늘
SHADE = np.array([34, 46, 98.0])     # 옅은 성운
VIOLET = np.array([94, 94, 156.0])  # 붉던 성운
TEAL = np.array([92, 128, 164.0])    # 노랗던 성운


def spots(gray):
    around = np.asarray(Image.fromarray(gray.astype(np.uint8)).filter(ImageFilter.MedianFilter(9)), float)
    ring = np.maximum.reduce([np.roll(gray, s, a) for s in (1, -1) for a in (0, 1)])
    return int(((gray - around > 18) & (gray >= ring)).sum())


def make(face):
    source = Image.open(SOURCE / f"{face}_galaxyfire.tif").convert("RGB").resize((1024, 1024), Image.LANCZOS)
    pad = 16  # 가장자리에서 이음매가 생기지 않게 넓혀서 거른다
    wide = Image.fromarray(np.pad(np.asarray(source), ((pad, pad), (pad, pad), (0, 0)), "edge"))
    clean = wide.filter(ImageFilter.MedianFilter(11)).filter(ImageFilter.MedianFilter(5)).crop((pad, pad, pad + 1024, pad + 1024))

    rgb = np.asarray(clean, float) / 255
    light = np.clip(rgb @ [0.6, 0.35, 0.05], 0, 1)[..., None] ** 0.85
    gold = np.clip((rgb[..., 1] / (rgb[..., 0] + 0.05) - 0.35) * 2.6, 0, 1)[..., None]
    bright = VIOLET + (TEAL - VIOLET) * gold
    low, high = np.clip(light / 0.35, 0, 1), np.clip((light - 0.25) / 0.5, 0, 1)
    color = NIGHT + (SHADE - NIGHT) * low
    color = color + (bright - color) * high
    color += np.random.default_rng(1).uniform(-0.6, 0.6, color.shape)  # 색 띠가 보이지 않게
    result = Image.fromarray(color.clip(0, 255).astype(np.uint8))
    result.save(OUT / f"{face}.png")

    # 거르면서 사라진 밝은 점만 모아 크림색으로 다시 얹는다. 아주 흐린 점은 버려서 지저분하지 않게 한다
    lost = np.asarray(source, float).max(axis=2) - np.asarray(clean, float).max(axis=2)
    glow = np.clip((lost - 45) / 130, 0, 1)[..., None]
    starry = np.asarray(result, float) + (np.array([255, 246, 222.0]) - np.asarray(result, float)) * glow * 0.9
    Image.fromarray(starry.clip(0, 255).astype(np.uint8)).save(OUT / f"{face}_stars.png")
    return face, spots(np.asarray(source.convert("L"), float)), spots(np.asarray(result.convert("L"), float))


if __name__ == "__main__":
    OUT.mkdir(exist_ok=True)
    with ThreadPoolExecutor() as pool:
        for face, before, after in pool.map(make, ["front", "back", "left", "right", "up", "down"]):
            print(f"{face}: 별 {before}개 -> {after}개")
