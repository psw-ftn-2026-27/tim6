"""Gruba statistika provera u testovima modula Games (bez testova za priče).

Pokretanje iz korena repozitorijuma:
    python docs/analysis/marijagligoric/prebroj_provere.py

Samo čita fajlove. Oslanja se na raspored teksta (regex), pa su brojevi orijentacija za
pregled, a ne ocena kvaliteta: test koji proverava samo statusni kod nije nužno loš, jer
je to za odbijanje prijave i uloge pravilo projekta.
"""
import re
import sys
from pathlib import Path

sys.stdout.reconfigure(encoding="utf-8")
ROOT = Path("backend/Modules/Games/Games.Tests")

unit = integration = status_only = 0
without_assert, success_status_only = [], []
for path in sorted(ROOT.rglob("*Tests.cs")):
    if "Story" in path.name or "Stories" in path.parts:
        continue
    source = path.read_text(encoding="utf-8-sig")
    for part in re.split(r"\n    \[(?:Fact|Theory)\]", source)[1:]:
        match = re.search(r"public (?:async Task|void) (\w+)\(", part)
        if not match:
            continue
        body = part[match.end():]
        body = body[:body.find("\n    }")]
        if "Integration" in path.parts:
            integration += 1
        else:
            unit += 1
        asserts = [line for line in body.split("\n") if "Should()" in line]
        if not asserts:
            without_assert.append(match[1])
        elif all("StatusCode" in line for line in asserts):
            status_only += 1
            if re.search(r"HttpStatusCode\.(OK|NoContent|Created)", " ".join(asserts)):
                success_status_only.append(match[1])

print(f"Test metoda: {unit + integration} (jediničnih {unit}, integracionih {integration})")
print(f"Proveravaju samo statusni kod: {status_only}")
print(f"  od toga uspešan odgovor: {len(success_status_only)}", *success_status_only, sep="\n    ")
print(f"Bez ijedne provere: {len(without_assert)}", *without_assert, sep="\n    ")
