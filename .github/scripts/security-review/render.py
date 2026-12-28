"""Render a review and its nonblocking/critical status for the PR."""

import json
import os
from pathlib import Path


def text(value):
    return str(value).replace("\r", " ").replace("\n", " ")[:1500]


try:
    report = json.loads(Path("review.json").read_text(encoding="utf-8"))
    if report.get("commit") != os.environ["HEAD_SHA"] or report.get("status") not in ("completed", "unavailable"):
        raise ValueError("nalaz ne pripada ovoj reviziji")
except Exception:
    report = {"status": "unavailable", "detail": "Nalaz nije dostupan", "findings": [], "questions": []}

findings = report.get("findings") or []
critical = [item for item in findings if item.get("severity") == "critical"]
verdict = "critical" if critical else (
    "unavailable" if report["status"] == "unavailable" else "ok"
)
Path("verdict.txt").write_text(verdict + "\n", encoding="utf-8")

lines = ["<!-- security-review -->", "## Bezbednosni pregled",
         f"Commit: `{os.environ['HEAD_SHA']}`", ""]
if verdict == "unavailable":
    lines.append("Pregled nije završen. Provera ne blokira spajanje; potreban je ručni pregled.")
    lines.append(text(report.get("detail", "Razlog nije dostupan.")))
elif verdict == "critical":
    lines.append("**Kritičan bezbednosni propust je potvrđen u izmeni. Spajanje je blokirano.**")
    if report["status"] == "unavailable":
        lines.append("Pregled nije završen; ostale izmene zahtevaju ručnu proveru.")
        lines.append(text(report.get("detail", "Razlog nije dostupan.")))
else:
    lines.append("U izmeni nema potvrđenog kritičnog nalaza. Provera ne blokira spajanje.")

if report["status"] == "completed" or critical:
    labels = {"critical": "kritično", "high": "visoko", "medium": "srednje"}
    if not findings:
        lines.extend(["", "U ovoj izmeni nije dokazan bezbednosni propust."])
    for item in findings:
        label = labels.get(item.get("severity"), "nepoznato")
        location = f"{text(item.get('file', '?'))}:{item.get('line', '?')} ({text(item.get('side', 'RIGHT'))})"
        lines.extend(["", f"### {label}: `{location}`",
                      f"Dokaz: {text(item.get('evidence', ''))}",
                      f"Zašto je problem: {text(item.get('reason', ''))}",
                      f"Ispravka: {text(item.get('fix', ''))}"])
    questions = report.get("questions") or []
    if questions:
        lines.extend(["", "### Pitanja za dodatnu proveru"])
        lines.extend(f"- {text(question)}" for question in questions)

Path("security-review.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
