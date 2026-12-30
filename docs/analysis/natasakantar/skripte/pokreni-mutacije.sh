#!/usr/bin/env bash
# Pravi kopiju backend-a u privremenom folderu, ubacuje mutacije i pušta testove za svaku od njih.
# Integracioni testovi brišu ceo Neo4j graf, zato se koristi poseban kontejner na portu 7688 i posebna baza.
# Pokretanje iz korena repozitorijuma: bash docs/analysis/natasakantar/skripte/pokreni-mutacije.sh [MUTACIJA...]
# Bez argumenata pušta samo polazno stanje (NONE). Filter testova se menja promenljivom FILTER.
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
work=$(mktemp -d)
container=trip-mutation-neo4j
trap 'docker rm -fv $container >/dev/null 2>&1 || true; rm -rf "$work"' EXIT

git archive HEAD backend | tar -x -C "$work"
node "$here/mutacije.js" "$work/backend"
if [ -n "${SA_PREDLOZIMA:-}" ]; then
  node "$here/provera-duzine-naziva.js" "$work/backend"
  cp "$here/../predlozeni-testovi/PredlozeniJedinicniTestovi.cs" "$work/backend/Modules/Social/Social.Tests/Unit/Trips/"
  cp "$here/../predlozeni-testovi/PredlozeniIntegracioniTestovi.cs" "$work/backend/Modules/Social/Social.Tests/Integration/TripReading/"
fi

docker run -d --name $container -p 7688:7687 -e NEO4J_AUTH=neo4j/explorer-dev neo4j:5.26-community >/dev/null
export Neo4j__Uri=bolt://localhost:7688
export EXPLORER_TEST_DATABASE="Host=localhost;Port=5432;Database=trip-mutation;Username=postgres;Password=admin"
cd "$work/backend"
dotnet build Modules/Social/Social.Tests -v q -nologo
until docker exec $container cypher-shell -u neo4j -p explorer-dev 'RETURN 1' >/dev/null 2>&1; do sleep 1; done

for mutation in "${@:-NONE}"; do
  echo "== $mutation"
  MUT=$mutation dotnet test Modules/Social/Social.Tests --no-build -nologo \
    --filter "${FILTER:-FullyQualifiedName~Trip|FullyQualifiedName~Activit}" | grep -E '^ +Failed |^(Passed|Failed)!' || true
done
echo "Baza trip-mutation-social ostaje na lokalnom PostgreSQL-u; može se obrisati."
