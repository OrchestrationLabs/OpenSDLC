"""Check the Markdown files of the repository.

Run python scripts/check_docs.py from any directory. It reports relative links
with no file, anchors with no heading, files that no other file links to and
ADR records that disagree with the ADR index. It exits 1 on any problem.
"""
from collections import Counter
import posixpath
import re
import subprocess
import sys
from pathlib import Path
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parents[1]
ENTRY_POINTS = {"README.md"}
ADR_FOLDER = "docs/adr"
ADR_INDEX = "docs/adr/README.md"

HEADING = re.compile(r"^#{1,6}\s+(.*?)\s*$")
LINK = re.compile(r'\]\(([^)\s]+)\)|(?:src|srcset|href)="([^"\s]+)')
EXTERNAL = re.compile(r"[a-z][a-z0-9+.-]*:", re.IGNORECASE)
ADR_FILE = re.compile(r"docs/adr/(\d{4})-[a-z0-9-]+\.md$")
ADR_HEADER = re.compile(r"\*\*ADR (\d{4}) · (\w+)\*\*")
ADR_ROW = re.compile(r"^- \[(\d{4}) · [^\]]*\]\(([^)#]+)\) — (\w+)", re.MULTILINE)


class Docs:
    """The files of one repository, named by their path from its root."""

    def __init__(self, root, files):
        self.root = Path(root)
        self.files = set(files)
        self.folders = {"."} | {folder for file in files for folder in folders_of(file)}
        self.markdown = sorted(file for file in files if file.endswith(".md"))
        self._anchors = {}

    def read(self, file):
        return (self.root / file).read_text(encoding="utf-8")

    def exists(self, path):
        return path in self.files or path in self.folders

    def anchors(self, file):
        if file not in self._anchors:
            self._anchors[file] = anchors(self.read(file))
        return self._anchors[file]


def folders_of(file):
    """Return every folder above a file, nearest first."""
    folder = posixpath.dirname(file)
    while folder:
        yield folder
        folder = posixpath.dirname(folder)


def resolve(source, path):
    """Return the repository path that a link in the source file points to."""
    return posixpath.normpath(posixpath.join(posixpath.dirname(source), path)) if path else source


def prose_lines(text):
    """Yield the lines outside fenced code blocks."""
    fenced = False
    for line in text.splitlines():
        if line.lstrip().startswith("```"):
            fenced = not fenced
        elif not fenced:
            yield line


def slug_of(heading):
    """Return the anchor GitHub gives a heading, before numbering duplicates."""
    text = re.sub(r"\[([^\]]*)\]\([^)]*\)", r"\1", heading)
    text = re.sub(r"[`*]", "", text).strip().lower()
    return re.sub(r"[^\w\- ]", "", text).replace(" ", "-")


def anchors(text):
    """Return the heading anchors of a Markdown text."""
    found, seen = set(), Counter()
    for line in prose_lines(text):
        match = HEADING.match(line)
        if match:
            slug = slug_of(match.group(1))
            found.add(f"{slug}-{seen[slug]}" if seen[slug] else slug)
            seen[slug] += 1
    return found


def targets(text):
    """Return the relative link targets in the prose of a Markdown text."""
    prose = "\n".join(prose_lines(text))
    found = [link or attribute for link, attribute in LINK.findall(prose)]
    return [unquote(target) for target in found if not EXTERNAL.match(target)]


def link_problems(docs):
    """Report links with no file and anchors with no heading."""
    problems = []
    for source in docs.markdown:
        for target in targets(docs.read(source)):
            path, _, fragment = target.partition("#")
            destination = resolve(source, path)
            if not docs.exists(destination):
                problems.append(f"{source}: no file at {target}")
            elif fragment and destination.endswith(".md") and fragment not in docs.anchors(destination):
                problems.append(f"{source}: no heading for {target}")
    return problems


def unlinked_problems(docs):
    """Report Markdown files that no other file links to."""
    linked = set()
    for source in docs.markdown:
        others = {resolve(source, target.partition("#")[0]) for target in targets(docs.read(source))}
        linked |= others - {source}
    return [
        f"{file}: no other file links to it"
        for file in docs.markdown
        if file not in linked and file not in ENTRY_POINTS
    ]


def record_problems(docs, record, rows):
    """Report one ADR record whose name, header or index row is wrong."""
    name = ADR_FILE.match(record)
    if not name:
        return [f"{record}: the name must start with four digits and a hyphen"]
    number = name.group(1)
    header = ADR_HEADER.search(docs.read(record))
    if not header or header.group(1) != number:
        return [f"{record}: the header must read **ADR {number} · Status**"]
    file = posixpath.basename(record)
    if [row for row in rows if row[1] == file] != [(number, file, header.group(2))]:
        return [f"{record}: {ADR_INDEX} needs one row with number {number} and status {header.group(2)}"]
    return []


def adr_problems(docs):
    """Report ADR records that disagree with the index and numbers used twice."""
    records = [file for file in docs.markdown if file.startswith(f"{ADR_FOLDER}/") and file != ADR_INDEX]
    if not records:
        return []
    rows = ADR_ROW.findall(docs.read(ADR_INDEX)) if ADR_INDEX in docs.files else []
    problems = [problem for record in records for problem in record_problems(docs, record, rows)]
    numbers = Counter(match.group(1) for match in map(ADR_FILE.match, records) if match)
    return problems + [
        f"{ADR_FOLDER}: number {number} is used by {count} records"
        for number, count in sorted(numbers.items())
        if count > 1
    ]


def problems(docs):
    return link_problems(docs) + unlinked_problems(docs) + adr_problems(docs)


def repository_files(root):
    """Return the files git tracks or would add, as paths from the root."""
    listed = subprocess.run(
        ["git", "ls-files", "-z", "--cached", "--others", "--exclude-standard"],
        cwd=root, check=True, capture_output=True,
    ).stdout.decode("utf-8")
    return [file for file in listed.split("\0") if file and (Path(root) / file).is_file()]


def main():
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    docs = Docs(ROOT, repository_files(ROOT))
    found = problems(docs)
    print("\n".join(found) or f"{len(docs.markdown)} Markdown files checked, no problems")
    return 1 if found else 0


if __name__ == "__main__":
    sys.exit(main())
