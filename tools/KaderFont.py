"""Kader Yolları yazı tipini üretir.

Harfler aşağıda '#' ve '.' ile elle çizilidir. Bir harfi değiştirmek için çizimini düzeltip aracı yeniden çalıştır:
    python tools/KaderFont.py ui/assets/fonts/KaderYollari.ttf
Köşegen basamaklar kesilerek yumuşatılır, düz kenarlar piksel gibi keskin kalır. Ek paket gerekmez.
"""
import struct
import sys

EM = 1000            # Bir satırın ölçüsü. Eski yazı tipiyle aynı, ekranlardaki yerleşim değişmez.
UNIT = 100           # Bir çizim karesinin boyu.
NARROW = 92          # Karenin eni. Satırlar eski yazı tipi kadar yer tutsun diye biraz dar.
SPACE = 400
ASCENT, DESCENT = 920, 280
TOP = 7              # Büyük harfin satır sayısı. Üstündeki satırlar işaretler, altındakiler kuyruklar içindir.

# Büyük harfler, rakamlar ve uzun küçük harfler 7 satırdır. 5 satırlık çizimler taban çizgisine oturur.
# 7 satırdan uzun çizimlerin fazlası taban çizgisinin altına iner.
GLYPHS = {
 'A': ".###. #...# #...# ##### #...# #...# #...#", 'B': "####. #...# #...# ####. #...# #...# ####.",
 'C': ".###. #...# #.... #.... #.... #...# .###.", 'D': "####. #...# #...# #...# #...# #...# ####.",
 'E': "##### #.... #.... ####. #.... #.... #####", 'F': "##### #.... #.... ####. #.... #.... #....",
 'G': ".###. #...# #.... #.### #...# #...# .###.", 'H': "#...# #...# #...# ##### #...# #...# #...#",
 'I': "### .#. .#. .#. .#. .#. ###", 'J': "..### ...#. ...#. ...#. ...#. #..#. .##..",
 'K': "#...# #..#. #.#.. ##... #.#.. #..#. #...#", 'L': "#.... #.... #.... #.... #.... #.... #####",
 'M': "#...# ##.## #.#.# #.#.# #...# #...# #...#", 'N': "#...# ##..# ##..# #.#.# #..## #..## #...#",
 'O': ".###. #...# #...# #...# #...# #...# .###.", 'P': "####. #...# #...# ####. #.... #.... #....",
 'Q': ".###. #...# #...# #...# #.#.# #..#. .##.#", 'R': "####. #...# #...# ####. #.#.. #..#. #...#",
 'S': ".###. #...# #.... .###. ....# #...# .###.", 'T': "##### ..#.. ..#.. ..#.. ..#.. ..#.. ..#..",
 'U': "#...# #...# #...# #...# #...# #...# .###.", 'V': "#...# #...# #...# #...# #...# .#.#. ..#..",
 'W': "#...# #...# #...# #.#.# #.#.# ##.## #...#", 'X': "#...# #...# .#.#. ..#.. .#.#. #...# #...#",
 'Y': "#...# #...# .#.#. ..#.. ..#.. ..#.. ..#..", 'Z': "##### ....# ...#. ..#.. .#... #.... #####",
 'a': ".###. ....# .#### #...# .####", 'b': "#.... #.... ####. #...# #...# #...# ####.",
 'c': ".###. #...# #.... #...# .###.", 'd': "....# ....# .#### #...# #...# #...# .####",
 'e': ".###. #...# ##### #.... .###.", 'f': "..## .#.. #### .#.. .#.. .#.. .#..",
 'g': "..... ..... .#### #...# #...# #...# .#### ....# .###.", 'h': "#.... #.... ####. #...# #...# #...# #...#",
 'ı': "# # # # #", 'j': "..# ... ..# ..# ..# ..# ..# #.# .#.",
 'k': "#... #... #..# #.#. ##.. #.#. #..#", 'l': "#. #. #. #. #. #. .#",
 'm': "####. #.#.# #.#.# #.#.# #.#.#", 'n': "####. #...# #...# #...# #...#",
 'o': ".###. #...# #...# #...# .###.", 'p': "..... ..... ####. #...# #...# #...# ####. #.... #....",
 'q': "..... ..... .#### #...# #...# #...# .#### ....# ....#", 'r': "#.## ##.. #... #... #...",
 's': ".#### #.... .###. ....# ####.", 't': ".#.. .#.. #### .#.. .#.. .#.. ..##",
 'u': "#...# #...# #...# #...# .####", 'v': "#...# #...# #...# .#.#. ..#..",
 'w': "#...# #.#.# #.#.# #.#.# .#.#.", 'x': "#...# .#.#. ..#.. .#.#. #...#",
 'y': "..... ..... #...# #...# #...# #...# .#### ....# .###.", 'z': "##### ...#. ..#.. .#... #####",
 '0': ".###. #...# #...# #...# #...# #...# .###.", '1': ".#. ##. .#. .#. .#. .#. ###",
 '2': ".###. #...# ....# ...#. ..#.. .#... #####", '3': ".###. #...# ....# ..##. ....# #...# .###.",
 '4': "...#. ..##. .#.#. #..#. ##### ...#. ...#.", '5': "##### #.... ####. ....# ....# #...# .###.",
 '6': "..##. .#... #.... ####. #...# #...# .###.", '7': "##### ....# ...#. ..#.. ..#.. ..#.. ..#..",
 '8': ".###. #...# #...# .###. #...# #...# .###.", '9': ".###. #...# #...# .#### ....# ...#. .##..",
 '!': "# # # # # . #", '?': ".###. #...# ....# ...#. ..#.. ..... ..#..", '.': "#", ',': ". . . . . . # # .",
 ':': "# . . . #", ';': "..# ... ... ... ..# ..#", '…': "#.#.#", '·': "# . . .", '•': "## ## . .",
 '-': "### ... ... ...", '−': "..... ..... ##### ..... ..... .....", '–': "##### ..... ..... .....", '—': "####### ....... ....... .......",
 '+': "..#.. ..#.. ##### ..#.. ..#.. .....", '×': "#...# .#.#. ..#.. .#.#. #...# .....", '=': "##### ..... ##### ..... .....",
 '/': "....# ....# ...#. ..#.. .#... #.... #....", '\\': "#.... #.... .#... ..#.. ...#. ....# ....#",
 '|': "# # # # # # # # #", '_': "..... ..... ..... ..... ..... ..... ..... #####",
 '(': ".# #. #. #. #. #. .#", ')': "#. .# .# .# .# .# #.", '[': "## #. #. #. #. #. ##", ']': "## .# .# .# .# .# ##",
 '{': ".## .#. .#. #.. .#. .#. .##", '}': "##. .#. .#. ..# .#. .#. ##.",
 '<': "...# ..#. .#.. #... .#.. ..#. ...#", '>': "#... .#.. ..#. ...# ..#. .#.. #...",
 '‹': "..# .#. #.. .#. ..# ...", '›': "#.. .#. ..# .#. #.. ...",
 '«': "..#..# .#..#. #..#.. .#..#. ..#..# ......", '»': "#..#.. .#..#. ..#..# .#..#. #..#.. ......",
 '→': "....#.. .....#. ####### .....#. ....#.. .......",
 '‘': ".# #. #. .. .. .. ..", '’': ".# .# #. .. .. .. ..", '“': ".#.#. #.#.. #.#.. ..... ..... ..... .....", '”': ".#.# .#.# #.#. .... .... .... ....",
 "'": "# # . . . . .", '"': "#.# #.# ... ... ... ... ...",
 '%': "##..# ##..# ...#. ..#.. .#... #..## #..##", '#': ".#.#. .#.#. ##### .#.#. ##### .#.#. .#.#.",
 '&': ".##.. #..#. #.#.. .#... #.#.# #..#. .##.#", '*': "#.#.# .###. #.#.# ..... ..... ..... .....",
 '$': "..#.. .#### #.#.. .###. ..#.# ####. ..#..", '@': ".###. #...# #.### #.#.# #.### #.... .###.",
 '^': "..#.. .#.#. #...# ..... ..... ..... .....",
}
# İşaretli harfler: (taban harf, üst işaret, alt işaret). Üst işaret harfin üstünde bir boşluk bırakır.
DOTS, DOT, BREVE, HAT = ["#.#"], ["#"], ["#...#", ".###."], [".#.", "#.#"]
CEDILLA = [".#", "#."]
MARKED = {
 'Ö': ('O', DOTS, None), 'Ü': ('U', DOTS, None), 'İ': ('I', DOT, None), 'Ğ': ('G', BREVE, None), 'Â': ('A', HAT, None),
 'Ç': ('C', None, CEDILLA), 'Ş': ('S', None, CEDILLA), 'ç': ('c', None, CEDILLA), 'ş': ('s', None, CEDILLA),
 'ö': ('o', DOTS, None), 'ü': ('u', DOTS, None), 'i': ('ı', DOT, None), 'ğ': ('g', BREVE, None),
 'â': ('a', HAT, None), 'î': ('ı', HAT, None), 'û': ('u', HAT, None), 'ê': ('e', HAT, None),
}


def cells(char):
    """Harfin dolu kareleri: (sütun, taban çizgisinden yükseklik)."""
    base, above, below = MARKED.get(char, (char, None, None))
    rows = GLYPHS[base].split()
    rows_top = min(TOP, len(rows))
    filled = {(x, rows_top - 1 - y) for y, row in enumerate(rows) for x, dot in enumerate(row) if dot == '#'}
    width = max(len(row) for row in rows)
    if above:
        ceiling = max(y for _, y in filled) + 2
        mark = len(above[0])
        shift = 0 if mark <= width else -(-(mark - width) // 2)
        filled = {(x + shift, y) for x, y in filled}
        width = max(width, mark)
        start = (width - mark) // 2
        filled |= {(start + x, ceiling + len(above) - 1 - y) for y, row in enumerate(above) for x, dot in enumerate(row) if dot == '#'}
    if below:
        filled |= {(1 + x, -1 - y) for y, row in enumerate(below) for x, dot in enumerate(row) if dot == '#'}
    return filled, width


def outlines(filled, cut):
    """Dolu karelerin dış çizgileri. Çapraz komşular birleşir, basamak köşeleri 'cut' kadar kesilir."""
    edges = {}
    for x, y in filled:
        for a, b, near in (((x, y), (x, y + 1), (x - 1, y)), ((x, y + 1), (x + 1, y + 1), (x, y + 1)),
                           ((x + 1, y + 1), (x + 1, y), (x + 1, y)), ((x + 1, y), (x, y), (x, y - 1))):
            if near not in filled:
                edges.setdefault(a, []).append(b)
    loops = []
    while edges:
        start = here = next(iter(edges))
        points, direction = [], None
        while True:
            options = edges[here]
            if len(options) > 1 and direction:
                # Çapraz değen karelerde öteki kareye geçen dönüşü seç: çizgi kopmaz.
                left = (-direction[1], direction[0])
                options.sort(key=lambda p: (p[0] - here[0], p[1] - here[1]) != left)
            there = options.pop(0)
            if not options:
                del edges[here]
            step = (there[0] - here[0], there[1] - here[1])
            if step != direction:
                points.append(here)
            direction, here = step, there
            if here == start:
                break
        if len(points) > 1:
            (ax, ay), (bx, by), (cx, cy) = points[-1], points[0], points[1]
            if (bx - ax) * (cy - by) == (by - ay) * (cx - bx):
                points.pop(0)
        loops.append(points)
    result = []
    for points in loops:
        n = len(points)
        turns = []
        for i in range(n):
            (ax, ay), (bx, by), (cx, cy) = points[i - 1], points[i], points[(i + 1) % n]
            turns.append((bx - ax) * (cy - by) - (by - ay) * (cx - bx) > 0)
        size = lambda i, j: abs(points[i % n][0] - points[j % n][0]) + abs(points[i % n][1] - points[j % n][1])
        shape = []
        for i in range(n):
            x, y = points[i]
            back, ahead = size(i - 1, i), size(i, i + 1)
            stair = (back == 1 and turns[i - 1] != turns[i]) or (ahead == 1 and turns[(i + 1) % n] != turns[i])
            if not stair or cut == 0:
                shape.append((x, y))
                continue
            (ax, ay), (cx, cy) = points[i - 1], points[(i + 1) % n]
            shape.append((x + (ax - x) / back * cut, y + (ay - y) / back * cut))
            shape.append((x + (cx - x) / ahead * cut, y + (cy - y) / ahead * cut))
        clean = [p for i, p in enumerate(shape) if p != shape[i - 1]]
        result.append(clean)
    return result


def glyph(char, cut):
    filled, width = cells(char)
    shapes = [[(round((x + .5) * NARROW), round(y * UNIT)) for x, y in loop] for loop in outlines(filled, cut)]
    return shapes, (width + 1) * NARROW


def pack_glyph(shapes):
    if not shapes:
        return b''
    points = [p for s in shapes for p in s]
    xs, ys = [p[0] for p in points], [p[1] for p in points]
    data = struct.pack('>hhhhh', len(shapes), min(xs), min(ys), max(xs), max(ys))
    end = -1
    for s in shapes:
        end += len(s)
        data += struct.pack('>H', end)
    data += struct.pack('>H', 0) + bytes([1] * len(points))
    for axis in (xs, ys):
        last = 0
        for value in axis:
            data += struct.pack('>h', value - last)
            last = value
    return data + b'\0' * (-len(data) % 4)


def build(path, name, cut):
    chars = sorted(set(GLYPHS) | set(MARKED))
    shapes = [([[(100, 0), (100, 700), (500, 700), (500, 0)]], 600), ([], SPACE)] + [glyph(c, cut) for c in chars]
    codes = {0x20: 1, 0xA0: 1, **{ord(c): i + 2 for i, c in enumerate(chars)}}
    glyf, loca = b'', [0]
    for s, _ in shapes:
        glyf += pack_glyph(s)
        loca.append(len(glyf))
    flat = [p for s, _ in shapes for loop in s for p in loop]
    box = (min(p[0] for p in flat), min(p[1] for p in flat), max(p[0] for p in flat), max(p[1] for p in flat))
    count = len(shapes)
    segments, run = [], None
    for code in sorted(codes):
        if run and code == run[1] + 1 and codes[code] - code == run[2]:
            run[1] = code
        else:
            run = [code, code, codes[code] - code]
            segments.append(run)
    segments.append([0xFFFF, 0xFFFF, 1])
    n = len(segments)
    power = 1
    while power * 2 <= n:
        power *= 2
    sub = struct.pack('>HHHH', n * 2, power * 2, power.bit_length() - 1, (n - power) * 2)
    sub += b''.join(struct.pack('>H', s[1]) for s in segments) + b'\0\0' + b''.join(struct.pack('>H', s[0]) for s in segments)
    sub += b''.join(struct.pack('>H', s[2] & 0xFFFF) for s in segments) + b'\0\0' * n
    sub = struct.pack('>HHH', 4, len(sub) + 6, 0) + sub
    cmap = struct.pack('>HHHHI', 0, 1, 3, 1, 12) + sub
    names, texts = b'', b''
    for key, text in ((0, 'Kader Yolları'), (1, name), (2, 'Regular'), (3, name + ' 1.0'), (4, name), (5, 'Version 1.0'), (6, name.replace(' ', ''))):
        raw = text.encode('utf-16-be')
        names += struct.pack('>HHHHHH', 3, 1, 0x409, key, len(raw), len(texts))
        texts += raw
    widths = [w for _, w in shapes]
    lefts = [min((p[0] for loop in s for p in loop), default=0) for s, _ in shapes]
    tables = {
        'OS/2': struct.pack('>HhHHHhhhhhhhhhhh10sIIII4sHHHhhhHHII', 3, sum(widths) // count, 400, 5, 0, 650, 600, 0, 75, 650, 600, 0, 350, 50, 300, 0,
                            bytes(10), 1, 0, 0, 0, b'KDYL', 0x40, 0x20, 0xFFFF, ASCENT, -DESCENT, 0, ASCENT, DESCENT, 1, 0)
                + struct.pack('>hhHHH', 500, 700, 0, 0x20, 1),
        'cmap': cmap, 'glyf': glyf,
        'head': struct.pack('>IIIIHHqqhhhhHHhhh', 0x10000, 0x10000, 0, 0x5F0F3CF5, 0x000B, EM, 0, 0, *box, 0, 8, 2, 1, 0),
        'hhea': struct.pack('>IhhhHhhhhhhhhhhhH', 0x10000, ASCENT, -DESCENT, 0, max(widths), min(lefts), 0, box[2], 1, 0, 0, 0, 0, 0, 0, 0, count),
        'hmtx': b''.join(struct.pack('>Hh', w, l) for w, l in zip(widths, lefts)),
        'loca': b''.join(struct.pack('>I', x) for x in loca),
        'maxp': struct.pack('>IHHHHHHHHHHHHHH', 0x10000, count, max(sum(map(len, s)) for s, _ in shapes), max(len(s) for s, _ in shapes), 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0),
        'name': struct.pack('>HHH', 0, 7, 6 + 12 * 7) + names + texts,
        'post': struct.pack('>IIhhIIIII', 0x30000, 0, -150, 50, 0, 0, 0, 0, 0),
    }
    checksum = lambda b: sum(struct.unpack(f'>{len(b) // 4}I', b)) & 0xFFFFFFFF
    header = struct.pack('>IHHHH', 0x10000, len(tables), 128, 3, len(tables) * 16 - 128)
    offset, body, directory, head = 12 + 16 * len(tables), b'', b'', 0
    for tag in sorted(tables):
        data = tables[tag]
        padded = data + b'\0' * (-len(data) % 4)
        if tag == 'head':
            head = offset + len(body)
        directory += tag.encode() + struct.pack('>III', checksum(padded), offset + len(body), len(data))
        body += padded
    font = bytearray(header + directory + body)
    font[head + 8:head + 12] = struct.pack('>I', (0xB1B0AFBA - checksum(bytes(font))) & 0xFFFFFFFF)
    with open(path, 'wb') as file:
        file.write(font)
    return count


if __name__ == '__main__':
    target = sys.argv[1]
    title = sys.argv[2] if len(sys.argv) > 2 else 'Kader Yollari'
    softness = float(sys.argv[3]) if len(sys.argv) > 3 else .5
    print(build(target, title, softness), 'harf yazıldı:', target)
