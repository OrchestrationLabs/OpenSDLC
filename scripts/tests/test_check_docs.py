"""Each case breaks one rule on purpose and names the problem it must report.

Run python -m unittest discover -s scripts/tests from the repository root.
"""
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

import check_docs  # noqa: E402

GUIDE = "docs/guide.md"
INDEX = "docs/adr/README.md"
RECORD = "docs/adr/0001-one-app.md"
SECOND = "docs/adr/0001-other.md"
SHORT = "docs/adr/1-short.md"
ORPHAN = "docs/orphan.md"

CLEAN = {
    "README.md": "# Home\n\n[Guide](docs/guide.md#setup) [ADRs](docs/adr/README.md)\n",
    GUIDE: "# Guide\n\n## Setup\n\n[Home](../README.md)\n",
    INDEX: "- [0001 · One app](0001-one-app.md) — Proposed\n",
    RECORD: "# One app\n\n**ADR 0001 · Proposed** · [All](README.md)\n",
}
ROW_NEEDED = f"{RECORD}: {INDEX} needs one row with number 0001 and status Proposed"

CASES = [
    ("a clean tree", {}, []),
    ("a link to a missing file", {GUIDE: "## Setup\n\n[x](missing.md)"}, [f"{GUIDE}: no file at missing.md"]),
    ("a link in the wrong case", {GUIDE: "## Setup\n\n[x](../readme.md)"}, [f"{GUIDE}: no file at ../readme.md"]),
    ("a link in a code block", {GUIDE: "## Setup\n\n```\n[x](missing.md)\n```\n"}, []),
    (
        "an anchor with no heading",
        {GUIDE: "# Guide\n\n## Install\n"},
        ["README.md: no heading for docs/guide.md#setup"],
    ),
    ("a file nothing links to", {ORPHAN: "# Orphan\n"}, [f"{ORPHAN}: no other file links to it"]),
    (
        "a file that links only to itself",
        {ORPHAN: "[me](orphan.md)"},
        [f"{ORPHAN}: no other file links to it"],
    ),
    ("a record with no index row", {INDEX: "[One app](0001-one-app.md)"}, [ROW_NEEDED]),
    ("a row with another status", {INDEX: "- [0001 · One app](0001-one-app.md) — Accepted\n"}, [ROW_NEEDED]),
    ("a row with another number", {INDEX: "- [0002 · One app](0001-one-app.md) — Proposed\n"}, [ROW_NEEDED]),
    ("two rows for one record", {INDEX: CLEAN[INDEX] * 2}, [ROW_NEEDED]),
    (
        "a record with no header",
        {RECORD: "# One app\n\n[All](README.md)\n"},
        [f"{RECORD}: the header must read **ADR 0001 · Status**"],
    ),
    (
        "a record with a short number",
        {SHORT: "# Short\n", INDEX: CLEAN[INDEX] + "[Short](1-short.md)\n"},
        [f"{SHORT}: the name must start with four digits and a hyphen"],
    ),
    (
        "a number used twice",
        {
            SECOND: "# Other\n\n**ADR 0001 · Proposed**\n",
            INDEX: CLEAN[INDEX] + "- [0001 · Other](0001-other.md) — Proposed\n",
        },
        ["docs/adr: number 0001 is used by 2 records"],
    ),
]


def problems_in(tree):
    with tempfile.TemporaryDirectory() as folder:
        for name, text in tree.items():
            path = Path(folder, name)
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(text, encoding="utf-8")
        return check_docs.problems(check_docs.Docs(folder, list(tree)))


class CheckDocsTests(unittest.TestCase):
    def test_each_broken_rule_is_reported(self):
        for name, changes, expected in CASES:
            with self.subTest(name):
                self.assertEqual(expected, problems_in(CLEAN | changes))

    def test_a_repeated_heading_gets_a_numbered_anchor(self):
        self.assertEqual({"setup", "setup-1"}, check_docs.anchors("## Setup\n\n## Setup\n"))

    def test_a_heading_keeps_its_words_and_drops_its_marks(self):
        self.assertEqual("api-ui--snake_case", check_docs.slug_of("`API`, UI & [snake_case](x.md)"))


if __name__ == "__main__":
    unittest.main()
