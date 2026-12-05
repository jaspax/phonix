#!/usr/bin/env python3
"""Generate the GitHub wiki pages from the manual in doc/src.

usage: mkwiki.py <repo-root> <out-dir>

doc/src is the source of truth: CI regenerates the wiki from it on every push
to master (see .github/workflows/ci.yml), overwriting any edits made on the
wiki itself.

Wiki pages are flat and named after their titles, so each chapter file maps to
a page name, links between chapters become page links, and mdBook
{{#include}}s are expanded (the wiki can't include files).
"""
import os, re, sys

root, out = sys.argv[1], sys.argv[2]
src = os.path.join(root, "doc", "src")

summary = open(os.path.join(src, "SUMMARY.md"), encoding="utf-8").read()
entries = re.findall(r"^(\s*)(?:- )?\[([^\]]+)\]\(([^)]+)\)", summary, re.M)

pages = {}  # chapter path -> wiki page name
for _, title, path in entries:
    pages[path] = "Home" if path == "index.md" else title.replace(" ", "-")

def expand_includes(text, chapter):
    def inc(m):
        p = os.path.normpath(os.path.join(src, os.path.dirname(chapter), m.group(1)))
        return open(p, encoding="utf-8").read().rstrip("\n")
    return re.sub(r"\{\{#include ([^}]+)\}\}", inc, text)

def fix_links(text, chapter):
    def link(m):
        label, target = m.group(1), m.group(2)
        if re.match(r"[a-z]+:", target) or target.startswith("#"):
            return m.group(0)
        path, _, anchor = target.partition("#")
        key = os.path.normpath(os.path.join(os.path.dirname(chapter), path))
        if key not in pages:
            sys.exit(f"{chapter}: unknown link target {target}")
        return f"[{label}]({pages[key]}{'#' + anchor if anchor else ''})"
    return re.sub(r"\[([^\]]+)\]\(([^)\s]+)\)", link, text)

os.makedirs(out, exist_ok=True)
for path, page in pages.items():
    text = open(os.path.join(src, path), encoding="utf-8").read()
    text = fix_links(expand_includes(text, path), path)
    open(os.path.join(out, page + ".md"), "w", encoding="utf-8").write(text)

# sidebar in the same order and nesting as SUMMARY.md
lines = []
for indent, title, path in entries:
    bullet = "  " * (len(indent) // 2) + "- " if path != "index.md" else "- "
    lines.append(f"{bullet}[{title}]({pages[path]})")
open(os.path.join(out, "_Sidebar.md"), "w", encoding="utf-8").write(
    "**[Phonix manual](Home)**\n\n" + "\n".join(lines[1:]) + "\n")
open(os.path.join(out, "_Footer.md"), "w", encoding="utf-8").write(
    "This wiki is generated from [`doc/src`](https://github.com/jaspax/phonix/tree/master/doc/src) "
    "in the Phonix repository, and edits made here are overwritten. To change the manual, "
    "edit the files there and open a pull request.\n")
print("\n".join(f"{p}.md" for p in pages.values()))
