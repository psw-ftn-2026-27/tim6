#!/bin/bash
# Applies one mutation at a time, runs the Exploration tests, restores the file.
# Run from the repository root with a clean working tree; set PGPASSWORD for the local
# PostgreSQL first. The CHECKPOINT call only works around a slow local database.
cd "$(git rev-parse --show-toplevel)/backend"
D=Modules/Exploration/Exploration.Domain
run() { # name file from to
  name=$1; file=$2; from=$3; to=$4
  python - "$file" "$from" "$to" <<'PY'
import sys
p,a,b=sys.argv[1:4]; s=open(p,encoding='utf-8',newline='').read()
if '\r\n' in s: a,b=a.replace('\n','\r\n'),b.replace('\n','\r\n')
assert s.count(a)==1,(p,a); open(p,'w',encoding='utf-8',newline='').write(s.replace(a,b))
PY
  psql -h localhost -U postgres -d postgres -c "CHECKPOINT;" >/dev/null
  out=$(dotnet test Modules/Exploration/Exploration.Tests 2>&1)
  if echo "$out" | grep -q "Timeout during reading"; then
    psql -h localhost -U postgres -d postgres -c "CHECKPOINT;" >/dev/null
    out=$(dotnet test Modules/Exploration/Exploration.Tests 2>&1)
  fi
  echo "=== $name"
  echo "$out" | grep -E "Passed!|Failed!|error CS" | head -3
  echo "$out" | grep -E "^\s+Failed " | sed 's/^ *//' | head -10
  git checkout -- "$file"
}
run M1-suggestion-boundary $D/QuestionnaireAnswers/QuestionnaireResults.cs "AnswerCount >= MinAnswerCountForTourSuggestion" "AnswerCount > MinAnswerCountForTourSuggestion"
run M2-null-price-with-bounds $D/LocationSearches/PriceRange.cs "        if (price is null)
        {
            return false;" "        if (price is null)
        {
            return true;"
run M3-radius-edge $D/LocationSearches/SearchRadius.cs "distanceInMeters <= Kilometers" "distanceInMeters < Kilometers"
run M4-area-tie-break $D/QuestionnaireAnswers/QuestionnaireResultsCalculator.cs "&& averageDistance < mostRequestedAverageDistance" "&& averageDistance > mostRequestedAverageDistance"
run M5-highlight-average $D/LocationSearches/DemandAnalyzer.cs "< HighlightedAverageResultCountBelow" "<= HighlightedAverageResultCountBelow"
run M6-delete-survey-with-tours $D/Questionnaires/Questionnaire.cs "if (hasToursCreated)" "if (false && hasToursCreated)"
git status --porcelain
echo DONE
