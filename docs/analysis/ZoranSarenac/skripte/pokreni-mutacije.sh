#!/usr/bin/env bash
# Pokrece testove modula Payment uz svaki kvar iz mutacije.py, nad privremenom kopijom
# i u privremenom PostgreSQL kontejneru. Repozitorijum i lokalne baze ostaju netaknuti.
#
#   bash pokreni-mutacije.sh                 postojeci testovi
#   bash pokreni-mutacije.sh --sa-predlogom  postojeci i predlozeni testovi
#
# Potrebni su git, python, .NET SDK i pokrenut Docker. PORT i RADNIKA se zadaju po potrebi.
set -euo pipefail
export PYTHONUTF8=1

COMMIT=276218d1a3db498575cd7e34e1fac78ffb8f7d68   # analizirano stanje koda
PORT=${PORT:-55432}
RADNIKA=${RADNIKA:-6}
MUTACIJE="A1 B1 B2 B3 B4 B5 B6 B7 C1 C2 C3 C4 C5 C6 C7 K1 K2 K3 K4 K5 K6 K7 K8 K9 K10 K11 K12 K13 K14 K15"

SKRIPTE=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
REPO=$(git -C "$SKRIPTE" rev-parse --show-toplevel)
KOPIJA=$(mktemp -d)
KONTEJNER=psw-mutacije-$PORT
trap 'docker rm -f "$KONTEJNER" >/dev/null 2>&1 || true; rm -rf "$KOPIJA"' EXIT

git -C "$REPO" archive "$COMMIT" backend | tar -x -C "$KOPIJA"
if [ "${1:-}" = "--sa-predlogom" ]; then
  python "$SKRIPTE/mutacije.py" "$KOPIJA" "$SKRIPTE/../predlozeni-testovi"
else
  python "$SKRIPTE/mutacije.py" "$KOPIJA"
fi

docker run -d --name "$KONTEJNER" -e POSTGRES_PASSWORD=admin -p "127.0.0.1:$PORT:5432" postgres:17-alpine >/dev/null
export PROJEKAT="$KOPIJA/backend/Modules/Payment/Payment.Tests/Payment.Tests.csproj" KOPIJA PORT
dotnet build "$PROJEKAT" -clp:ErrorsOnly
for _ in $(seq 60); do docker exec "$KONTEJNER" pg_isready -h 127.0.0.1 -U postgres >/dev/null 2>&1 && break; sleep 1; done

testiraj() {   # $1 = kvar, $2 = Unit ili Integration
  export EXPLORER_TEST_DATABASE="Host=localhost;Port=$PORT;Database=mut-$1;Username=postgres;Password=admin;Maximum Pool Size=12"
  MUT=$1 dotnet test "$PROJEKAT" --no-build --filter "FullyQualifiedName~.$2." > "$KOPIJA/$1.$2.txt" 2>&1 || true
}
export -f testiraj

printf '%s\n' BEZ $MUTACIJE | xargs -P"$RADNIKA" -I{} bash -c 'testiraj {} Unit'
# Integracioni testovi su potrebni samo za kvarove koje jedinicni nisu otkrili.
PREOSTALI=$(for m in BEZ $MUTACIJE; do if grep -q '^Passed!' "$KOPIJA/$m.Unit.txt"; then echo "$m"; fi; done)
printf '%s\n' $PREOSTALI | xargs -P"$RADNIKA" -I{} bash -c 'testiraj {} Integration'

for m in BEZ $MUTACIJE; do
  if grep -q '^  Failed ' "$KOPIJA/$m".*.txt; then
    echo "$m OTKRIVEN: $(grep -h '^  Failed ' "$KOPIJA/$m".*.txt | sed 's/.*Tests\.//; s/ \[.*//' | head -1)"
  elif [ "$(cat "$KOPIJA/$m".*.txt | grep -c '^Passed!')" = 2 ]; then
    echo "$m PREZIVEO"
  else
    echo "$m GRESKA: testovi se nisu izvrsili"
  fi
done
