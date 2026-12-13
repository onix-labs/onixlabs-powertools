"""Writes wwwroot/data/unicode-names.txt: every named Unicode code point, from Python's unicodedata.

Each line is HEX;CATEGORY;NAME. Names made by a rule rather than listed (CJK ideographs, Hangul syllables and the like) are written
once per range as @START-END;CATEGORY;PREFIX, and the Unicode lookup tool completes them. Lines starting with # are comments.

Run with: python3 scripts/generate_unicode_names.py
"""

import pathlib
import unicodedata

RULE_PREFIXES = ("CJK UNIFIED IDEOGRAPH-", "CJK COMPATIBILITY IDEOGRAPH-", "TANGUT IDEOGRAPH-", "KHITAN SMALL SCRIPT CHARACTER-",
                 "NUSHU CHARACTER-", "EGYPTIAN HIEROGLYPH-")
HANGUL = "HANGUL SYLLABLE "

lines = [f"# Unicode {unicodedata.unidata_version} character names, written by scripts/generate_unicode_names.py from Python's unicodedata."]
ranges = []

for code_point in range(0x110000):
    if 0xD800 <= code_point <= 0xDFFF:
        continue

    character = chr(code_point)
    name = unicodedata.name(character, None)

    if name is None:
        continue

    category = unicodedata.category(character)
    prefix = HANGUL if name.startswith(HANGUL) else next((p for p in RULE_PREFIXES if name.startswith(p) and name == p + f"{code_point:04X}"), None)

    if prefix is None:
        lines.append(f"{code_point:X};{category};{name}")
    elif ranges and ranges[-1][2] == prefix and ranges[-1][3] == category and ranges[-1][1] == code_point - 1:
        ranges[-1][1] = code_point
    else:
        ranges.append([code_point, code_point, prefix, category])

lines.extend(f"@{start:X}-{end:X};{category};{prefix}" for start, end, prefix, category in ranges)
target = pathlib.Path(__file__).resolve().parent.parent / "OnixLabs.PowerTools" / "wwwroot" / "data" / "unicode-names.txt"
target.write_text("\n".join(lines) + "\n", encoding="utf-8")
print(f"Wrote {len(lines) - 1} names and {len(ranges)} ranges to {target}")
