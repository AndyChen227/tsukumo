"""Draws the illustrations in this folder, in English and in Chinese.

Run from anywhere:  python docs/assets/draw.py
The progress picture counts the [x] and [ ] boxes in docs/roadmap.md, so run this
again after ticking a box there. Needs only the Python standard library.
"""
import math
import re
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROADMAP = HERE.parent / "roadmap.md"

INK, SOFT, LINE, PANEL = "#1F2A44", "#5B6780", "#C9D3E3", "#F6F9FE"
BLUE, GREEN, ORANGE, RED, STEEL = "#2F80ED", "#27AE60", "#F2994A", "#E5484D", "#AEB9CB"
FONT = "'Segoe UI',Roboto,'Helvetica Neue',Arial,'PingFang SC','Microsoft YaHei','Noto Sans CJK SC',sans-serif"


# ---------------------------------------------------------------- basic shapes

def text(x, y, s, size=18, color=INK, anchor="middle", bold=False):
    weight = ' font-weight="700"' if bold else ""
    return f'<text x="{x}" y="{y}" font-size="{size}" fill="{color}" text-anchor="{anchor}"{weight}>{s}</text>'


def label(x, y, title, note, anchor="middle", color=INK):
    return text(x, y, title, 19, color, anchor, True) + text(x, y + 23, note, 16, SOFT, anchor)


def rect(x, y, w, h, fill, r=6, stroke="none", sw=2, extra=""):
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}" {extra}/>'


def circle(x, y, r, fill="none", stroke="none", sw=2, extra=""):
    return f'<circle cx="{x}" cy="{y}" r="{r}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}" {extra}/>'


def line(x1, y1, x2, y2, color=SOFT, sw=2, extra=""):
    return f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{color}" stroke-width="{sw}" stroke-linecap="round" {extra}/>'


def path(d, color=INK, sw=3, fill="none", extra=""):
    return f'<path d="{d}" fill="{fill}" stroke="{color}" stroke-width="{sw}" stroke-linecap="round" stroke-linejoin="round" {extra}/>'


def tick(x, y, s=1.0, color=GREEN):
    return circle(x, y, 13 * s, color) + path(f"M{x-6*s} {y} l{4.5*s} {5*s} l{8*s} {-9*s}", "#fff", 3 * s)


def cross(x, y, s=1.0, color=RED):
    return circle(x, y, 13 * s, color) + path(f"M{x-5*s} {y-5*s} l{10*s} {10*s} M{x+5*s} {y-5*s} l{-10*s} {10*s}", "#fff", 3 * s)


def arrow(x1, y1, x2, y2, color, sw=6):
    a = math.atan2(y2 - y1, x2 - x1)
    h = sw * 2.4
    bx, by = x2 - h * math.cos(a), y2 - h * math.sin(a)
    px, py = h * 0.7 * math.sin(a), -h * 0.7 * math.cos(a)
    head = f'<polygon points="{x2:.1f},{y2:.1f} {bx+px:.1f},{by+py:.1f} {bx-px:.1f},{by-py:.1f}" fill="{color}"/>'
    return line(x1, y1, f"{bx:.1f}", f"{by:.1f}", color, sw) + head


def save(name, lang, w, h, title, body, panel=True):
    bg = rect(1, 1, w - 2, h - 2, PANEL, 18, LINE, 2) if panel else ""
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}" role="img" '
           f'font-family="{FONT}"><title>{title}</title>{bg}{body}</svg>\n')
    out = HERE / (f"{name}.{lang}.svg" if lang else f"{name}.svg")
    out.write_text(svg, encoding="utf-8", newline="\n")
    print("wrote", out.name)


def spirit(x, y, s=1.0):
    """The little spirit. (x, y) is where it touches the ground."""
    b = path("M-34 0 V-44 a34 34 0 0 1 68 0 V0 q-8.5 -11 -17 0 q-8.5 -11 -17 0 q-8.5 -11 -17 0 q-8.5 -11 -17 0 z", INK, 3, "#fff")
    b += circle(-12, -44, 4.5, INK) + circle(12, -44, 4.5, INK) + path("M-5 -34 q5 5 10 0", INK, 2.5)
    b += circle(-21, -35, 5, "#F9C6CF") + circle(21, -35, 5, "#F9C6CF")
    return f'<g transform="translate({x} {y}) scale({s})">{b}</g>'


def pointer(x, y):
    return path(f"M{x} {y} v26 l7 -6 l5 11 l6 -3 l-5 -10 h9 z", "#fff", 2, INK)


# ---------------------------------------------------------------- the pictures

def hero(lang):
    t = {"en": ["A small spirit standing on a computer desktop", "Hmph. Still working?", "It is not like I was waiting."],
         "zh": ["站在电脑桌面上的小精灵", "哼，还在忙啊？", "我可没有在等你。"]}[lang]
    b = rect(150, 20, 700, 330, INK, 18) + rect(164, 34, 672, 302, "#DCE9FD", 8)
    b += rect(204, 66, 330, 210, "#fff", 8, LINE, 2) + rect(204, 66, 330, 28, LINE, 8) + "".join(circle(222 + 18 * i, 80, 5, c) for i, c in enumerate((RED, ORANGE, GREEN)))
    b += "".join(line(228, 122 + 26 * i, 228 + w, 122 + 26 * i, "#DDE5F1", 9) for i, w in enumerate((250, 200, 270, 160, 230)))
    b += rect(164, 306, 672, 30, "#46536E", 0) + "".join(rect(420 + 30 * i, 312, 18, 18, c, 4) for i, c in enumerate((BLUE, GREEN, ORANGE, STEEL)))
    b += spirit(730, 306, 1.55)
    b += rect(556, 74, 262, 76, "#fff", 16, INK, 2.5) + f'<path d="M716 149 l10 18 l14 -18" fill="#fff" stroke="{INK}" stroke-width="2.5"/>' + rect(714, 144, 28, 5, "#fff", 0)
    b += text(687, 106, t[1], 17, INK, bold=True) + text(687, 132, t[2], 16, SOFT)
    save("hero", lang, 1000, 370, t[0], b)


def window(lang):
    t = {"en": ["From an ordinary window to a character on the desktop", "1. Ordinary window", "2. No frame", "3. See-through", "4. Clicks pass through", "beside the body"],
         "zh": ["从普通窗口到桌面上的角色", "1. 普通窗口", "2. 去掉边框", "3. 背景透明", "4. 点击穿透", "点身体以外的地方"]}[lang]
    b = ""
    for i in range(4):
        x = 24 + i * 243
        b += rect(x, 30, 223, 210, "#DCE9FD", 10) + rect(x + 14, 48, 130, 120, "#fff", 6, LINE, 2)
        b += "".join(line(x + 28, 72 + 22 * k, x + 28 + w, 72 + 22 * k, "#DDE5F1", 7) for k, w in enumerate((95, 70, 100, 60)))
        if i < 2:
            b += rect(x + 78, 84, 124, 136, "#46536E", 0 if i else 6)
        if i == 0:
            b += rect(x + 78, 84, 124, 24, STEEL, 6) + path(f"M{x+184} 91 l9 9 m0 -9 l-9 9", INK, 2)
        b += spirit(x + 140, 218, 1.1)
        if i == 3:
            b += pointer(x + 52, 112) + circle(x + 52, 112, 14, "none", GREEN, 3)
        b += text(x + 111, 270, t[i + 1], 19, INK, bold=True)
    b += text(24 + 3 * 243 + 111, 294, t[5], 16, SOFT)
    save("window", lang, 1000, 312, t[0], b)


def read_progress():
    """Return [[done, total], ...] for each stage heading in the roadmap."""
    stages = []
    for row in ROADMAP.read_text(encoding="utf-8").splitlines():
        if re.match(r"## .*Stage \d", row):
            stages.append([0, 0])
        elif stages and re.match(r"- \[[ x]\]", row):
            stages[-1][1] += 1
            stages[-1][0] += row[3] == "x"
    return stages


def progress(lang):
    names = {"en": ["On the desktop", "Everyday help", "When to speak", "Real things", "Release"],
             "zh": ["站上桌面", "日常帮手", "何时开口", "连接实物", "开源发布"]}[lang]
    stages = read_progress()
    assert len(stages) == len(names), "roadmap stages changed: update the names in draw.py"
    here = next((i for i, (d, n) in enumerate(stages) if d < n), len(stages) - 1)
    done, total = map(sum, zip(*stages))
    b = rect(40, 138, 920, 34, "#46536E", 17) + line(64, 155, 936, 155, "#fff", 3, 'stroke-dasharray="16 14" opacity="0.55"')
    for i, (name, (d, n)) in enumerate(zip(names, stages)):
        x, ring = 110 + i * 195, 2 * math.pi * 23
        finished = d == n
        b += circle(x, 155, 31, PANEL) + circle(x, 155, 23, GREEN if finished else "#fff", GREEN if finished else LINE, 7)
        if finished:
            b += path(f"M{x-10} 155 l7 8 l14 -16", "#fff", 5)
        else:
            if d:
                b += circle(x, 155, 23, "none", ORANGE, 7, f'stroke-dasharray="{ring*d/n:.1f} {ring:.1f}" transform="rotate(-90 {x} 155)"')
            b += text(x, 162, i + 1, 20, INK if i == here else SOFT, bold=True)
        b += text(x, 214, name, 18, INK if i <= here else SOFT, bold=True)
        b += text(x, 240, f"{d} / {n}", 16, GREEN if finished else (ORANGE if d else SOFT), bold=bool(d))
    b += spirit(110 + here * 195, 116, 1.0)
    say = {"en": f"She is here: {done} of {total} steps done", "zh": f"她走到这里了：{total} 步完成了 {done} 步"}[lang]
    b += text(110 + here * 195 + 50, 80, say, 21, INK, "start", True)
    save("progress", lang, 1000, 264, say, b)


def folder_icons():
    def card(name, title, color, inner):
        b = path("M30 52 q0 -14 14 -14 h52 l16 18 h84 q14 0 14 14 v84 q0 14 -14 14 h-152 q-14 0 -14 -14 z", color, 0, color)
        b += rect(30, 70, 180, 98, "#fff", 14, color, 5) + inner
        save(name, "", 240, 190, title, b, panel=False)
    card("folder-docs", "docs", BLUE, rect(62, 88, 52, 62, "#DCE9FD", 5) + rect(126, 88, 52, 62, "#DCE9FD", 5) + "".join(line(x, y, x + 32, y, BLUE, 4) for x in (72, 136) for y in (103, 118, 133)))
    card("folder-unity", "unity", GREEN, path("M90 98 l-22 21 l22 21 M150 98 l22 21 l-22 21 M130 92 l-20 54", GREEN, 8))
    card("folder-characters", "characters", ORANGE, spirit(120, 160, 0.95))


if __name__ == "__main__":
    for language in ("en", "zh"):
        for picture in (hero, window, progress):
            picture(language)
    folder_icons()
