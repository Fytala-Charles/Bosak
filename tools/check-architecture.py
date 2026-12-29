"""Check the current architecture pages. Historical documents are intentionally excluded."""
from pathlib import Path
import re
import sys
from urllib.parse import unquote

root = Path(__file__).resolve().parents[1]
overview = root / "docs/ARCHITECTURE.md"
details = sorted((root / "docs/architecture").glob("*.md"))
errors = []
total = 0


def check_page(path):
    name = path.relative_to(root)
    text = path.read_text(encoding="utf-8-sig")
    ids = re.findall(r'<a id="([^"]+)"></a>', text)
    if len(set(ids)) != len(ids):
        errors.append(f"{name}: duplicate anchor")
    for href in re.findall(r'\]\(([^)]+)\)|<img [^>]*src="([^"]+)"', text):
        url = unquote(href[0] or href[1])
        if re.match(r'^(https?:|mailto:)', url):
            continue
        file, _, fragment = url.partition("#")
        dest = (path.parent / file).resolve() if file else path
        if not dest.exists() or root not in dest.parents:
            errors.append(f"{name}: invalid local link {url}")
        elif fragment and dest.suffix == ".md":
            body = dest.read_text(encoding="utf-8-sig")
            slugs = [re.sub(r'[^\w -]', '', h.lower()).replace(' ', '-')
                     for h in re.findall(r'^#+ (.+)$', body, re.M)]
            if f'id="{fragment}"' not in body and fragment not in slugs:
                errors.append(f"{name}: unresolved anchor {url}")
    diagrams = re.findall(r'^```mermaid\n(.*?)^```\s*$', text, re.M | re.S)
    if not diagrams or len(diagrams) != text.count("```mermaid"):
        errors.append(f"{name}: missing or incomplete Mermaid diagram")
    if len(diagrams) != len(re.findall(r'<a id="architecture-[^"]+"></a>\s+## [^\n]+\s+```mermaid\n', text)):
        errors.append(f"{name}: give each diagram a stable anchor and heading")
    if len(diagrams) != len(re.findall(r'^```\s*<p class="fytala-figure-caption">.+?</p>', text, re.M)):
        errors.append(f"{name}: caption every diagram")
    for chart in diagrams:
        if chart.startswith("flowchart") and any(f"classDef {c} " not in chart for c in
                                                 ("current", "platform", "external", "planned")):
            errors.append(f"{name}: incomplete Fytala palette")
    prose = re.sub(r'^```.*?^```', '', text, flags=re.M | re.S)
    if re.search(r'^#{1,6} .*(?:\b20\d\d[-/]\d\d|[a-zA-Z]+ 20\d\d\b|checkpoint|activity log)', prose, re.I | re.M):
        print(f"::warning file={name}::Review dated or activity headings for relocation to history")
    if len(prose.split()) > (1500 if path == overview else 1000):
        print(f"::warning file={name}::Consider splitting the page by architectural question")
    return len(diagrams)


index = overview.read_text(encoding="utf-8-sig")
if not details:
    errors.append("No subsystem guides found")
for page in [overview, *details]:
    total += check_page(page)
    if page != overview and f"](architecture/{page.name})" not in index:
        errors.append(f"Unlisted subsystem guide {page.name}")
if errors:
    sys.exit("\n".join(errors))
print(f"Architecture checks passed for {len(details)+1} pages and {total} diagrams")
