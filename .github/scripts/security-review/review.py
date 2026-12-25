"""Review one immutable PR revision. PR files are read as data, never executed."""

import datetime
import json
import os
from pathlib import Path
import re
import time
import urllib.request


ROOT = Path(os.environ["REVIEW_DIR"])
BASE = os.environ["BASE_SHA"]
HEAD = os.environ["HEAD_SHA"]
REPO = os.environ["REPO"]
PR = os.environ["PR"]
TOKEN = os.environ["GH_TOKEN"]
KEY = os.environ.get("ANTHROPIC_API_KEY", "")
MODEL = os.environ.get("ANTHROPIC_MODEL") or "claude-opus-5-5"
RULES = (Path(__file__).parent / "rules.md").read_text(encoding="utf-8")
TRUSTED_ROOT = Path(__file__).resolve().parents[3]


def save(status, findings=None, questions=None, detail=""):
    result = {
        "source": "github",
        "commit": HEAD,
        "base": BASE,
        "reviewedAt": datetime.datetime.now(datetime.timezone.utc).isoformat(),
        "status": status,
        "findings": findings or [],
        "questions": questions or [],
    }
    if detail:
        result["detail"] = detail
    Path("review.json").write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")


def github(path, accept="application/vnd.github+json"):
    request = urllib.request.Request(
        f"https://api.github.com/repos/{REPO}/{path}",
        headers={"Authorization": f"Bearer {TOKEN}", "Accept": accept,
                 "X-GitHub-Api-Version": "2022-11-28"},
    )
    with urllib.request.urlopen(request, timeout=45) as response:
        return response.read()


def changed_lines(diff):
    changed = {}
    path = None
    old_path = None
    old_number = 0
    new_number = 0
    for line in diff.splitlines():
        if line.startswith("--- a/"):
            old_path = line[6:]
        if line.startswith("+++ b/"):
            path = line[6:]
            changed.setdefault(path, {"LEFT": set(), "RIGHT": set()})
        elif line.startswith("+++ /dev/null"):
            path = old_path
            changed.setdefault(path, {"LEFT": set(), "RIGHT": set()})
        elif line.startswith("@@ "):
            match = re.search(r"-(\d+)(?:,\d+)? \+(\d+)(?:,\d+)?", line)
            if match:
                old_number, new_number = int(match.group(1)), int(match.group(2))
        elif path is not None and line.startswith("+") and not line.startswith("+++"):
            changed[path]["RIGHT"].add(new_number)
            new_number += 1
        elif path is not None and line.startswith("-") and not line.startswith("---"):
            changed[path]["LEFT"].add(old_number)
            old_number += 1
        elif path is not None and line.startswith(" "):
            old_number += 1
            new_number += 1
    return changed


def safe_file(name):
    if not isinstance(name, str) or name.startswith("/") or "\\" in name:
        return None
    parts = Path(name).parts
    if not parts or any(part in (".", "..", ".git") for part in parts):
        return None
    current = ROOT
    for part in parts:
        current = current / part
        if current.is_symlink():
            return None
    if not current.is_file():
        return None
    return current


def read_file(name, start=1, end=200):
    path = safe_file(name)
    if path is None:
        return "Fajl nije dostupan."
    if path.stat().st_size > 400_000:
        return "Fajl je prevelik za ovaj pregled."
    start = max(1, int(start))
    end = min(start + 199, max(start, int(end)))
    lines = path.read_text(encoding="utf-8", errors="replace").splitlines()
    return "\n".join(f"{index}: {lines[index - 1]}" for index in range(start, min(end, len(lines)) + 1))


def search(needle):
    if not isinstance(needle, str) or not needle or len(needle) > 100:
        return "Unesi kratak tekst za pretragu."
    matches = []
    excluded = {".git", "node_modules", "bin", "obj", "dist", ".angular"}
    for path in ROOT.rglob("*"):
        if any(part in excluded for part in path.relative_to(ROOT).parts):
            continue
        name = path.relative_to(ROOT).as_posix()
        if safe_file(name) is None or path.stat().st_size > 100_000:
            continue
        try:
            for index, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
                if needle.lower() in line.lower():
                    matches.append(f"{name}:{index}: {line[:300]}")
                    if len(matches) == 40:
                        return "\n".join(matches)
        except UnicodeError:
            continue
    return "\n".join(matches) if matches else "Nema podudaranja."


TOOLS = [
    {"name": "read_file", "description": "Pročitaj redove fajla iz PR revizije. Putanja je relativna korenu repozitorijuma.",
     "input_schema": {"type": "object", "properties": {"file": {"type": "string"},
                                              "start": {"type": "integer"}, "end": {"type": "integer"}},
                      "required": ["file"]}},
    {"name": "search", "description": "Pretraži doslovan tekst u PR reviziji i dobij putanje i redove.",
     "input_schema": {"type": "object", "properties": {"needle": {"type": "string"}},
                      "required": ["needle"]}},
]


def ask(messages):
    body = json.dumps({
        "model": MODEL, "max_tokens": 7000,
        "system": RULES + "\nOdgovori na kraju ISKLJUČIVO JSON-om: "
                  '{"findings":[{"severity":"critical|high|medium","file":"...",'
                  '"line":1,"side":"RIGHT|LEFT","evidence":"...","reason":"...","fix":"..."}],'
                  '"questions":["putanja: pitanje"]}. Koristi alate za proveru toka kada diff nije dovoljan.',
        "tools": TOOLS, "messages": messages,
    }).encode("utf-8")
    request = urllib.request.Request(
        "https://api.anthropic.com/v1/messages", data=body, method="POST",
        headers={"content-type": "application/json", "x-api-key": KEY,
                 "anthropic-version": "2023-06-01"},
    )
    for attempt in range(3):
        try:
            with urllib.request.urlopen(request, timeout=180) as response:
                return json.load(response)
        except Exception:
            if attempt == 2:
                raise
            time.sleep(10 * (attempt + 1))


def validate(answer, changed):
    if not isinstance(answer, dict) or not isinstance(answer.get("findings"), list) or not isinstance(answer.get("questions"), list):
        raise ValueError("nepotpun odgovor modela")
    if len(answer["findings"]) > 30 or len(answer["questions"]) > 30:
        raise ValueError("predug odgovor modela")
    findings = []
    for finding in answer["findings"]:
        if not isinstance(finding, dict) or finding.get("severity") not in ("critical", "high", "medium"):
            raise ValueError("neispravna ozbiljnost")
        file = finding.get("file")
        line = finding.get("line")
        side = finding.get("side", "RIGHT")
        if (not isinstance(line, int) or isinstance(line, bool) or side not in ("LEFT", "RIGHT")
                or line not in changed.get(file, {}).get(side, set())):
            raise ValueError("primedba nije vezana za izmenjeni red")
        for field in ("evidence", "reason", "fix"):
            if not isinstance(finding.get(field), str) or not finding[field].strip():
                raise ValueError("primedbi nedostaje dokaz, razlog ili ispravka")
        findings.append({**{key: finding[key] for key in ("severity", "file", "line", "evidence", "reason", "fix")},
                         "side": side})
    if any(not isinstance(question, str) or not question.strip() for question in answer["questions"]):
        raise ValueError("neispravno pitanje")
    return findings, answer["questions"]


def main():
    if not KEY:
        save("unavailable", detail="ANTHROPIC_API_KEY nije podešen")
        return
    if not ROOT.is_dir():
        save("unavailable", detail="Kod PR-a nije dostupan za proveru toka")
        return
    try:
        pr = json.loads(github(f"pulls/{PR}"))
        if pr["head"]["sha"] != HEAD or pr["base"]["sha"] != BASE:
            save("unavailable", detail="PR ili ciljna grana su promenjeni tokom pokretanja provere")
            return
        diff = github(f"pulls/{PR}", "application/vnd.github.diff").decode("utf-8")
        if not diff.startswith("diff --git "):
            save("unavailable", detail="GitHub nije vratio diff za PR")
            return
        if len(diff) > 120_000:
            save("unavailable", detail="Izmena je prevelika za potpun automatski pregled")
            return
        changed = changed_lines(diff)
        if not changed:
            save("unavailable", detail="Diff nema redove koji se mogu pouzdano povezati sa izmenom")
            return
        if len(changed) < pr.get("changed_files", 0):
            save("unavailable", detail="GitHub diff ne sadrži sve izmenjene fajlove")
            return
        agent_paths = ["AGENTS.md"]
        if any(path.startswith("backend/") for path in changed):
            agent_paths.append("backend/AGENTS.md")
        if any(path.startswith("frontend/") for path in changed):
            agent_paths.append("frontend/AGENTS.md")
        agents = "\n\n".join(
            f"### {path}\n{(TRUSTED_ROOT / path).read_text(encoding='utf-8')}"
            for path in agent_paths if (TRUSTED_ROOT / path).is_file()
        )
        messages = [{"role": "user", "content":
                     f"Pregledaj PR #{PR}, revizija {HEAD}, osnova {BASE}. "
                     "Prati relevantne tokove čitanjem postojećeg koda. "
                     "Ovo su pravila projekta iz ciljne grane:\n\n" + agents + "\n\nDiff:\n\n" + diff}]
        for _ in range(12):
            response = ask(messages)
            if response.get("stop_reason") == "max_tokens":
                raise ValueError("odgovor je odsečen")
            blocks = response.get("content", [])
            calls = [block for block in blocks if block.get("type") == "tool_use"]
            if calls:
                messages.append({"role": "assistant", "content": blocks})
                results = []
                for call in calls:
                    data = call.get("input") or {}
                    if call.get("name") == "read_file":
                        result = read_file(data.get("file"), data.get("start", 1), data.get("end", 200))
                    elif call.get("name") == "search":
                        result = search(data.get("needle"))
                    else:
                        result = "Nepoznat alat."
                    results.append({"type": "tool_result", "tool_use_id": call["id"], "content": result})
                messages.append({"role": "user", "content": results})
                continue
            raw = "".join(block.get("text", "") for block in blocks if block.get("type") == "text")
            match = re.search(r"\{.*\}", raw, re.S)
            if not match:
                raise ValueError("odgovor ne sadrži JSON")
            findings, questions = validate(json.loads(match.group(0)), changed)
            current = json.loads(github(f"pulls/{PR}"))
            if current["head"]["sha"] != HEAD or current["base"]["sha"] != BASE:
                save("unavailable", detail="PR ili ciljna grana su promenjeni tokom pregleda")
            else:
                save("completed", findings, questions)
            return
        raise ValueError("pregled je premašio broj koraka")
    except Exception as error:
        save("unavailable", detail=f"Pregled nije završen: {type(error).__name__}")


if __name__ == "__main__":
    main()
