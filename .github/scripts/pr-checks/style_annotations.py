import json

try:
    findings = json.load(open("style-check.json", encoding="utf-8"))["findings"]
except Exception:
    print("provera izgleda nije izvršena"); raise SystemExit(0)

def esc(text):
    return text.replace("%", "%25").replace("\r", "%0D").replace("\n", "%0A")

def esc_property(text):
    return esc(text).replace(":", "%3A").replace(",", "%2C")

for f in findings[:10]:
    note = f" Napomena: {f['note']}." if f.get("note") else ""
    print(f"::notice file={esc_property(f['file'])},line={f['line']},title=Doslednost izgleda::"
          + esc(f"{f['noticed']}. Koristi {f['use']}.{note} Uputstvo: {f['guide']}"))
