"""Draws the illustrations in this folder, in English and in Chinese.

Run from anywhere:  python docs/assets/draw.py
The progress picture counts the [x] and [ ] boxes in docs/plan.md, so run this
again after ticking a box there. Needs only the Python standard library.
"""
import math
import re
from pathlib import Path

HERE = Path(__file__).resolve().parent
PLAN = HERE.parent / "plan.md"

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
    """Return [[done, total], ...] for each stage heading in the plan."""
    stages = []
    for row in PLAN.read_text(encoding="utf-8").splitlines():
        if re.match(r"## .*Stage \d", row):
            stages.append([0, 0])
        elif stages and re.match(r"- \[[ x]\]", row):
            stages[-1][1] += 1
            stages[-1][0] += row[3] == "x"
    return stages


def progress(lang):
    names = {"en": ["Desktop", "Skills", "Just tell her", "When to speak", "Real things", "Release", "Workshops"],
             "zh": ["站上桌面", "技能系统", "对她说", "何时开口", "连接实物", "开源发布", "创意工坊"]}[lang]
    stages = read_progress()
    assert len(stages) == len(names), "the stages in plan.md changed: update the names in draw.py"
    here = next((i for i, (d, n) in enumerate(stages) if d < n), len(stages) - 1)
    done, total = map(sum, zip(*stages))
    step = 780 / (len(stages) - 1)
    b = rect(40, 138, 920, 34, "#46536E", 17) + line(64, 155, 936, 155, "#fff", 3, 'stroke-dasharray="16 14" opacity="0.55"')
    for i, (name, (d, n)) in enumerate(zip(names, stages)):
        x, ring = 110 + i * step, 2 * math.pi * 23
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
    b += spirit(110 + here * step, 116, 1.0)
    say = {"en": f"She is here: {done} of {total} steps done", "zh": f"她走到这里了：{total} 步完成了 {done} 步"}[lang]
    b += text(110 + here * step + 50, 80, say, 21, INK, "start", True)
    save("progress", lang, 1000, 264, say, b)


def stand(lang):
    t = {"en": ["Where she stands when the app starts", "Main screen", "Taskbar", "The window is invisible", "and a little larger than she is",
                "Her feet touch", "the top of the taskbar", "40 pixels"],
         "zh": ["程序启动时她站在哪里", "主屏幕", "任务栏", "窗口是看不见的", "比她本人大一圈", "她的脚踩在", "任务栏的上沿", "40 像素"]}[lang]
    b = rect(60, 28, 880, 250, "#DCE9FD", 12)
    b += path("M60 236 H940 V266 a12 12 0 0 1 -12 12 H72 a12 12 0 0 1 -12 -12 z", "none", 0, "#46536E")
    b += rect(60, 28, 880, 250, "none", 12, INK, 3)
    b += rect(104, 64, 300, 136, "#fff", 6, LINE, 2)
    b += "".join(line(124, 92 + 24 * k, 124 + w, 92 + 24 * k, "#DDE5F1", 8) for k, w in enumerate((220, 160, 240, 130)))
    b += text(84, 54, t[1], 16, SOFT, "start") + text(84, 263, t[2], 16, "#fff", "start")
    b += rect(748, 126, 104, 122, "none", 4, BLUE, 2.5, 'stroke-dasharray="8 6"')
    b += spirit(800, 236, 1.1) + line(760, 236, 840, 236, GREEN, 4)
    b += line(839, 196, 938, 196, ORANGE, 3) + line(839, 186, 839, 206, ORANGE, 3) + line(938, 186, 938, 206, ORANGE, 3)
    b += text(896, 180, t[7], 16, ORANGE, bold=True)
    b += label(700, 122, t[3], t[4], "end", BLUE) + line(708, 124, 744, 136, BLUE, 2)
    b += label(700, 200, t[5], t[6], "end", GREEN) + line(708, 212, 756, 233, GREEN, 2)
    save("stand", lang, 1000, 306, t[0], b)


def sampling(lang):
    t = {"en": ["Drawing bigger and averaging makes the edge smooth", "One sample per pixel", "hard steps",
                "Three times larger", "9 samples per pixel", "Averaged", "soft edge", "{k} of 9 are hair: {p}% solid"],
         "zh": ["画大再取平均，边缘就平滑了", "每个像素采样一次", "边缘是硬台阶", "放大三倍来画", "每个像素 9 个采样点",
                "取平均", "边缘变柔和", "9 个里有 {k} 个是头发：{p}% 的“实”"]}[lang]
    sky, hair, n, size, top = (0xDC, 0xE9, 0xFD), (0x46, 0x53, 0x6E), 5, 220, 34
    inside = lambda u, v: (u - 0.30) ** 2 + (v - 1.10) ** 2 < 0.82 ** 2   # u, v from 0 to 1
    fine = [[inside((x + 0.5) / (3 * n), (y + 0.5) / (3 * n)) for x in range(3 * n)] for y in range(3 * n)]
    count = [[sum(fine[3 * y + j][3 * x + i] for i in range(3) for j in range(3)) for x in range(n)] for y in range(n)]
    shade = lambda k: "#" + "".join(f"{round(a + (c - a) * k / 9):02X}" for a, c in zip(sky, hair))
    def grid(x0, cells, values):
        step = size / cells
        g = "".join(rect(f"{x0 + x * step:.1f}", f"{top + y * step:.1f}", f"{step:.1f}", f"{step:.1f}", shade(values(x, y)), 0, "#fff", 1)
                    for y in range(cells) for x in range(cells))
        return g + rect(x0, top, size, size, "none", 0, INK, 2)
    hx, hy = next((x, y) for y in range(n) for x in range(n) if count[y][x] == 4)
    mark = lambda x0: rect(x0 + hx * size / n, top + hy * size / n, size / n, size / n, "none", 0, ORANGE, 4)
    xs = (70, 390, 710)
    b = grid(xs[0], n, lambda x, y: 9 * fine[3 * y + 1][3 * x + 1])
    b += grid(xs[1], 3 * n, lambda x, y: 9 * fine[y][x]) + mark(xs[1])
    b += grid(xs[2], n, lambda x, y: count[y][x]) + mark(xs[2])
    b += line(340, top, 340, top + size, LINE, 2, 'stroke-dasharray="6 8"') + arrow(626, top + size / 2, 694, top + size / 2, BLUE)
    b += cross(xs[0] + 14, top + size + 30, 0.8) + tick(xs[2] + 14, top + size + 30, 0.8)
    for x0, i, pad in ((xs[0], 1, 34), (xs[1], 3, 0), (xs[2], 5, 34)):
        b += text(x0 + pad, top + size + 36, t[i], 19, INK, "start", True) + text(x0 + pad, top + size + 60, t[i + 1], 16, SOFT, "start")
    k = count[hy][hx]
    b += rect(xs[1], top + size + 82, 16, 16, "none", 0, ORANGE, 3)
    b += text(xs[1] + 26, top + size + 96, t[7].format(k=k, p=round(k / 9 * 100)), 16, ORANGE, "start", True)
    save("sampling", lang, 1000, 376, t[0], b)


def camera(lang):
    t = {"en": ["How the camera frames a character of any height", "Top", "head bone + 0.32 m", "Camera", "at half that height, view angle 20°",
                "Distance: about 3 × top"],
         "zh": ["不管角色多高，相机都这样取景", "顶端", "头部骨骼高度 + 0.32 米", "相机", "放在一半高度，视角 20°", "距离：大约是顶端高度的 3 倍"]}[lang]
    ground, feet, tall = 236, 340, 160
    eye, cam = ground - tall / 2, feet + 3 * tall
    b = line(210, ground, 940, ground, STEEL, 4)
    b += path(f"M{cam} {eye} L{feet} {ground - tall * 1.03:.1f} L{feet} {ground + tall * 0.03:.1f} z", BLUE, 2, "#DCE9FD", 'stroke-dasharray="8 6" fill-opacity="0.6"')
    b += spirit(feet, ground, tall / 78)
    b += rect(cam, eye - 14, 50, 28, INK, 5) + f'<polygon points="{cam + 2},{eye} {cam - 16},{eye - 12} {cam - 16},{eye + 12}" fill="{INK}"/>'
    b += line(250, ground, 250, ground - tall, GREEN, 3) + line(240, ground - tall, 260, ground - tall, GREEN, 3) + line(240, ground, 260, ground, GREEN, 3)
    b += label(234, ground - tall / 2 - 8, t[1], t[2], "end", GREEN)
    b += label(cam + 10, eye - 50, t[3], t[4], "middle", INK)
    b += line(feet, ground + 26, cam, ground + 26, ORANGE, 3) + line(feet, ground + 16, feet, ground + 36, ORANGE, 3) + line(cam, ground + 16, cam, ground + 36, ORANGE, 3)
    b += text((feet + cam) / 2, ground + 54, t[5], 17, ORANGE, bold=True)
    save("camera", lang, 1000, 306, t[0], b)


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
        for picture in (window, progress, stand, sampling, camera):
            picture(language)
    folder_icons()
