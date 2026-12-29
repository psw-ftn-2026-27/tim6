#!/usr/bin/env bash
set -e
set -o pipefail
HERE="$(cd "$(dirname "$0")" && pwd)"
source "$HERE/../common/lib.sh"

python3 "$HERE/render.py"
VERDICT=$(head -n1 verdict.txt)

if [ "$VERDICT" = critical ]; then
  set_commit_status "$HEAD_SHA" security-review failure "Potvrđen kritičan bezbednosni nalaz"
elif [ "$VERDICT" = unavailable ]; then
  set_commit_status "$HEAD_SHA" security-review success "Pregled nije završen; potrebna je ručna provera"
else
  set_commit_status "$HEAD_SHA" security-review success "Nema potvrđenog kritičnog nalaza"
fi

upsert_bot_comment '<!-- security-review -->' security-review.md
cat security-review.md >> "$GITHUB_STEP_SUMMARY"
