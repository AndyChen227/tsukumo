"""Draws the illustrations of docs/platform, in English and in Chinese.

Run from anywhere:  python docs/assets/draw_platform.py
Uses the shapes from draw.py. Needs only the Python standard library.
"""
from draw import (BLUE, GREEN, INK, LINE, ORANGE, SOFT, STEEL, arrow, circle, label, line, path, pointer, rect, save, spirit, text, tick)

PURPLE, TEAL = "#8E5BD9", "#1C9AA0"


def bubble(x, y, w, h, words, size=18):
    """A speech bubble whose tail points down to the left. words is a list of lines."""
    b = path(f"M{x+16} {y} H{x+w-16} q16 0 16 16 V{y+h-16} q0 16 -16 16 H{x+44} l-26 20 l4 -20 H{x+16} q-16 0 -16 -16 V{y+16} q0 -16 16 -16 z", INK, 2.5, "#fff")
    first = y + h / 2 + size * 0.36 - (len(words) - 1) * size * 0.65
    return b + "".join(text(x + w / 2, f"{first + i * size * 1.3:.1f}", s, size) for i, s in enumerate(words))


def folder(x, y, color, s=1.0):
    b = path("M0 8 q0 -8 8 -8 h18 l8 9 h30 q8 0 8 8 v32 q0 8 -8 8 h-56 q-8 0 -8 -8 z", color, 2, color) + rect(4, 18, 64, 34, "#fff", 5)
    return f'<g transform="translate({x} {y}) scale({s})">{b}</g>'


def sheet(x, y, color, s=1.0):
    b = rect(0, 0, 50, 62, "#fff", 5, color, 3) + "".join(line(10, 15 + 11 * k, 10 + w, 15 + 11 * k, color, 3) for k, w in enumerate((30, 22, 30, 16)))
    return f'<g transform="translate({x} {y}) scale({s})">{b}</g>'


def cup(x, y, level=0.7, s=1.0):
    """A cup. (x, y) is the middle of its bottom."""
    h = 44 * level
    b = path("M22 -40 q20 0 18 14 q-2 14 -20 12", INK, 3) + path("M-24 -50 L-19 0 H19 L24 -50 z", INK, 3, "#fff")
    w = 19 + 5 * h / 50
    b += path(f"M{-w+3:.1f} {-h:.1f} L-16 -3 H16 L{w-3:.1f} {-h:.1f} z", "none", 0, "#8EC5FF")
    return f'<g transform="translate({x} {y}) scale({s})">{b}</g>'


def coaster_plate(x, y, light=GREEN):
    return rect(x - 46, y, 92, 14, "#46536E", 6) + circle(x + 34, y + 7, 3.5, light)


def mailbox(x, y, s=1.0):
    b = rect(-5, -30, 10, 30, STEEL, 0) + path("M-40 -30 V-62 a18 18 0 0 1 18 -18 H22 a18 18 0 0 1 18 18 V-30 z", INK, 3, "#DCE9FD")
    b += rect(-26, -62, 36, 6, INK, 3) + line(40, -56, 40, -88, ORANGE, 5) + rect(40, -90, 18, 13, ORANGE, 2)
    return f'<g transform="translate({x} {y}) scale({s})">{b}</g>'


def letter(x, y, s=1.0):
    b = rect(-26, -17, 52, 34, "#fff", 4, INK, 2.5) + path("M-26 -14 L0 6 L26 -14", INK, 2.5)
    return f'<g transform="translate({x} {y}) scale({s})">{b}</g>'


# ---------------------------------------------------------------- the pictures

def platform(lang):
    t = {"en": ["Three kinds of things can be added to her", ("A new look", "one folder with a model"), ("A new skill", "a few plain sentences"), ("Hardware", "sends short messages"),
                ["I look different now"], ["I can do your", "accounts now"], ["You finally drank", "some water"], "The core", "stays the same"],
         "zh": ["三样东西可以加到她身上", ("加形象", "一个放着模型的文件夹"), ("加功能", "一段大白话"), ("接硬件", "它会发来短消息"),
                ["我换了个样子"], ["我会记账了"], ["总算喝水了"], "核心", "一直不用改"]}[lang]
    b = ""
    for i, color in enumerate((ORANGE, BLUE, GREEN)):
        y = 24 + i * 104
        b += rect(28, y, 330, 88, "#fff", 14, color, 3)
        b += (folder(50, y + 16, color), sheet(62, y + 13, color), cup(88, y + 60, 0.7, 0.85) + coaster_plate(88, y + 61))[i]
        b += label(148, y + 40, *t[1 + i], "start")
        b += arrow(368, y + 44, 452, 168 + (i - 1) * 26, color)
        b += arrow(556, 168 + (i - 1) * 26, 640, y + 44, color)
        b += bubble(660, y + 4, 306, 66, t[4 + i], 18)
    b += spirit(504, 214, 1.5) + label(504, 254, t[7], t[8])
    save("platform", lang, 1000, 344, t[0], b)


def blocks(lang):
    t = {"en": ["Five building blocks, and which ones four skills use", ["Timer", "Notebook", "Speaking", "Asking", "Messages"],
                ["Medicine", "Daily accounts", "Learning words", "Smart coaster"], "The five blocks", "Skills made from them"],
         "zh": ["五块积木，以及四个功能分别用到哪几块", ["定时", "记事本", "说话和表情", "提问", "收消息"],
                ["吃药提醒", "每日记账", "背单词", "智能杯垫"], "五块积木", "用积木拼出来的功能"]}[lang]
    colors = (ORANGE, TEAL, BLUE, PURPLE, GREEN)
    def brick(x, y, i):
        c = colors[i]
        return "".join(rect(x + k, y - 7, 26, 12, c, 3) for k in (20, 57, 94)) + rect(x, y, 140, 42, c, 6) + text(x + 70, y + 27, t[1][i], 18, "#fff", bold=True)
    b = text(40, 44, t[3], 19, INK, "start", True)
    for i in range(5):
        b += brick(214 + i * 152, 24, i)
    b += line(40, 88, 960, 88, LINE, 2) + text(40, 118, t[4], 16, SOFT, "start")
    for r, used in enumerate(((0, 2, 3), (0, 1, 3), (1, 3), (2, 4))):
        y = 138 + r * 60
        b += text(40, y + 28, t[2][r], 19, INK, "start", True)
        for i in range(5):
            b += brick(214 + i * 152, y, i) if i in used else rect(214 + i * 152, y, 140, 42, "none", 6, LINE, 2, 'stroke-dasharray="6 6"')
    save("blocks", lang, 1000, 390, t[0], b)


def settings(lang):
    t = {"en": ["A sketch of the settings page", "Which AI should I use?", ["DeepSeek", "Qwen", "Claude", "GPT"], "Another one: fill in the address yourself", "Paste the key here",
                "Test connection", ["It works!", "Now we can talk"], "1", "2", "3"],
         "zh": ["设置页的示意图", "用哪一家的 AI？", ["DeepSeek", "通义千问", "Claude", "GPT"], "其他家：自己填地址", "把 key 粘贴在这里", "测试连接", ["连上了！", "可以聊天啦"], "1", "2", "3"]}[lang]
    b = rect(40, 26, 620, 300, "#fff", 14, LINE, 3)
    num = lambda x, y, n: circle(x, y, 15, BLUE) + text(x, y + 6, n, 17, "#fff", bold=True)
    b += num(74, 62, t[7]) + text(102, 69, t[1], 20, INK, "start", True)
    for i, name in enumerate(t[2]):
        x = 102 + i * 134
        b += rect(x, 86, 122, 44, "#DCE9FD" if i == 0 else "#fff", 10, BLUE if i == 0 else LINE, 3) + text(x + 61, 114, name, 18, INK, bold=i == 0)
    b += text(102, 158, t[3], 16, SOFT, "start")
    b += num(74, 194, t[8]) + text(102, 201, t[4], 20, INK, "start", True)
    b += rect(102, 216, 524, 36, "#F6F9FE", 8, LINE, 2) + "".join(circle(122 + k * 17, 234, 4.5, SOFT) for k in range(18))
    b += num(74, 290, t[9]) + rect(102, 268, 210, 44, GREEN, 10) + text(207, 296, t[5], 19, "#fff", bold=True) + pointer(290, 290)
    b += arrow(676, 290, 756, 290, GREEN) + spirit(826, 316, 1.5) + bubble(730, 72, 220, 86, t[6], 20) + tick(944, 78, 1.0)
    save("settings", lang, 1000, 350, t[0], b)


def coaster(lang):
    t = {"en": ["From a sip of water to a kind word", ("1. You drink", "and put the cup back"), ("2. The coaster notices", "the cup is lighter"), ("3. It sends a message", "“drank about 50 ml”"),
                ("4. She reacts", "and restarts her timer"), ["At last!"]],
         "zh": ["从喝一口水，到她夸你一句", ("1. 你喝了一口水", "把杯子放回去"), ("2. 杯垫发现", "杯子变轻了"), ("3. 发一条消息", "“喝了大约 50 毫升”"), ("4. 她有反应了", "提醒也重新计时"), ["总算喝了！"]]}[lang]
    b = "".join(rect(24 + i * 243, 24, 223, 190, "#fff", 12, LINE, 2) for i in range(4))
    b += coaster_plate(135, 182, STEEL) + cup(135, 136, 0.8, 1.15) + arrow(196, 122, 196, 168, BLUE, 5)
    b += coaster_plate(378, 182) + cup(378, 180, 0.5, 1.15) + line(440, 154, 462, 154, ORANGE, 3) + line(440, 128, 462, 128, ORANGE, 3) + arrow(451, 98, 451, 148, ORANGE, 4)
    b += letter(552, 84, 0.9) + path("M582 84 q36 0 46 34", BLUE, 4, "none", 'stroke-dasharray="8 7"') + mailbox(636, 200, 1.0)
    b += spirit(808, 200, 1.1) + bubble(812, 40, 118, 52, t[5], 18)
    for i in range(4):
        b += label(135 + i * 243, 244, *t[1 + i])
    save("coaster", lang, 1000, 288, t[0], b)


def workshop(lang):
    t = {"en": ["Two workshops: one for skills, one for hardware", "Skill workshop", "Hardware workshop", ["Pomodoro", "Words", "Accounts"], ["Coaster", "Pill box", "Yours?"],
                "Download, install with one click", "Follow the steps and build one"],
         "zh": ["两个工坊：一个放技能，一个放硬件", "技能工坊", "硬件工坊", ["番茄钟", "背单词", "记账"], ["智能杯垫", "药盒", "你的作品？"], "下载，点一下就装好", "照着步骤，自己做一个"]}[lang]
    b = ""
    for side, color in enumerate((BLUE, ORANGE)):
        x = 28 + side * 480
        b += rect(x, 24, 464, 236, "#fff", 14, color, 3) + path(f"M{x} 66 V38 a14 14 0 0 1 14 -14 H{x+450} a14 14 0 0 1 14 14 V66 z", "none", 0, color)
        b += text(x + 232, 53, t[1 + side], 21, "#fff", bold=True) + rect(x + 24, 176, 416, 9, STEEL, 3)
        for i, name in enumerate(t[3 + side]):
            b += text(x + 88 + i * 144, 210, name, 17, INK)
        b += text(x + 232, 244, t[5 + side], 16, SOFT)
    b += "".join(sheet(28 + 58 + i * 144, 98, BLUE, 1.2) for i in range(3))
    b += coaster_plate(596, 162) + cup(596, 160, 0.6, 1.1)
    b += rect(696, 118, 88, 58, "#fff", 6, INK, 3) + "".join(line(696 + k, 118, 696 + k, 176, INK, 2) for k in (29, 58)) + circle(711, 152, 7, ORANGE) + circle(740, 152, 7, ORANGE)
    b += rect(846, 104, 76, 72, "none", 8, SOFT, 3, 'stroke-dasharray="8 7"') + text(884, 152, "?", 32, SOFT, bold=True)
    save("workshop", lang, 1000, 284, t[0], b)


if __name__ == "__main__":
    for language in ("en", "zh"):
        for picture in (platform, blocks, settings, coaster, workshop):
            picture(language)
