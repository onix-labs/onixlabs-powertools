"""Writes Tools/Entities/html-entities.txt: every HTML5 named character reference, from Python's html.entities.

Each line is NAME;HEX[ HEX], the entity's name without its & and ;, and the code points it stands for. Only the names that end in a
semicolon are written; the legacy forms without one (such as &amp without ;) duplicate them.

Run with: python3 scripts/generate_html_entities.py
"""

import html.entities
import pathlib

entries = sorted((name[:-1], value) for name, value in html.entities.html5.items() if name.endswith(";"))
lines = [f"{name};{' '.join(f'{ord(c):X}' for c in value)}" for name, value in entries]
target = pathlib.Path(__file__).resolve().parent.parent / "OnixLabs.PowerTools" / "Tools" / "Entities" / "html-entities.txt"
target.write_text("\n".join(lines) + "\n", encoding="utf-8")
print(f"Wrote {len(lines)} entities to {target}")
