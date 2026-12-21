#!/usr/bin/env bash

set -euo pipefail

for command in docker curl jq; do
  if ! command -v "$command" >/dev/null 2>&1; then
    echo "Required command is missing: $command" >&2
    exit 1
  fi
done

if ! docker compose version >/dev/null 2>&1; then
  echo "Docker Compose is required." >&2
  exit 1
fi

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
compose_file="$repository_root/docker-compose.yml"
temporary_directory="$(mktemp -d)"
environment_file="$temporary_directory/smoke.env"
project_name="explorer_smoke_${GITHUB_RUN_ID:-local}_${RANDOM}"

cleanup() {
  status=$?
  trap - EXIT INT TERM
  docker compose --project-name "$project_name" --env-file "$environment_file" \
    --file "$compose_file" down --volumes --remove-orphans --rmi local >/dev/null 2>&1 || true
  rm -rf "$temporary_directory"
  exit "$status"
}
trap cleanup EXIT INT TERM

required_variables=(
  POSTGRES_DB
  POSTGRES_USER
  POSTGRES_PASSWORD
  POSTGRES_PORT
  BACKEND_PORT
  FRONTEND_PORT
  MAILPIT_SMTP_PORT
  MAILPIT_UI_PORT
  NEO4J_PASSWORD
  JWT_KEY
)

write_environment() {
  omitted_variable="${1:-}"
  : >"$2"

  [[ "$omitted_variable" == "POSTGRES_DB" ]] || echo "POSTGRES_DB=explorer_smoke" >>"$2"
  [[ "$omitted_variable" == "POSTGRES_USER" ]] || echo "POSTGRES_USER=explorer" >>"$2"
  [[ "$omitted_variable" == "POSTGRES_PASSWORD" ]] || echo "POSTGRES_PASSWORD=smoke-database-password" >>"$2"
  [[ "$omitted_variable" == "POSTGRES_PORT" ]] || echo "POSTGRES_PORT=0" >>"$2"
  [[ "$omitted_variable" == "BACKEND_PORT" ]] || echo "BACKEND_PORT=0" >>"$2"
  [[ "$omitted_variable" == "FRONTEND_PORT" ]] || echo "FRONTEND_PORT=0" >>"$2"
  [[ "$omitted_variable" == "MAILPIT_SMTP_PORT" ]] || echo "MAILPIT_SMTP_PORT=0" >>"$2"
  [[ "$omitted_variable" == "MAILPIT_UI_PORT" ]] || echo "MAILPIT_UI_PORT=0" >>"$2"
  [[ "$omitted_variable" == "NEO4J_PASSWORD" ]] || echo "NEO4J_PASSWORD=smoke-graph-password" >>"$2"
  [[ "$omitted_variable" == "JWT_KEY" ]] || echo "JWT_KEY=smoke-only-jwt-key-that-is-longer-than-32-characters" >>"$2"
}

assert_configuration_fails() {
  env_file="$1"
  expected="$2"

  if output=$(env \
    -u POSTGRES_DB -u POSTGRES_USER -u POSTGRES_PASSWORD -u POSTGRES_PORT \
    -u BACKEND_PORT -u FRONTEND_PORT -u MAILPIT_SMTP_PORT -u MAILPIT_UI_PORT -u NEO4J_PASSWORD -u JWT_KEY \
    docker compose --project-name "$project_name" --env-file "$env_file" \
      --file "$compose_file" config 2>&1); then
    echo "Configuration unexpectedly succeeded without $expected." >&2
    exit 1
  fi

  if [[ "$output" != *"$expected"* || "$output" != *".env.example"* ]]; then
    echo "Configuration error did not identify $expected and .env.example." >&2
    printf '%s\n' "$output" >&2
    exit 1
  fi

  if [[ "$output" == *"smoke-database-password"* || "$output" == *"smoke-only-jwt-key"* \
    || "$output" == *"smoke-graph-password"* ]]; then
    echo "Configuration error exposed a secret value." >&2
    exit 1
  fi
}

assert_missing_environment_fails() {
  if output=$(cd "$temporary_directory" && env \
    -u POSTGRES_DB -u POSTGRES_USER -u POSTGRES_PASSWORD -u POSTGRES_PORT \
    -u BACKEND_PORT -u FRONTEND_PORT -u MAILPIT_SMTP_PORT -u MAILPIT_UI_PORT -u NEO4J_PASSWORD -u JWT_KEY \
    docker compose --project-name "$project_name" --project-directory "$temporary_directory" \
      --file "$compose_file" config 2>&1); then
    echo "Configuration unexpectedly succeeded without .env." >&2
    exit 1
  fi

  identified_variable=false
  for variable in "${required_variables[@]}"; do
    if [[ "$output" == *"$variable"* ]]; then
      identified_variable=true
      break
    fi
  done

  if [[ "$identified_variable" != true || "$output" != *".env.example"* ]]; then
    echo "Missing .env error did not identify a required variable and .env.example." >&2
    printf '%s\n' "$output" >&2
    exit 1
  fi
}

assert_missing_environment_fails

for variable in "${required_variables[@]}"; do
  incomplete_environment="$temporary_directory/missing-$variable.env"
  write_environment "$variable" "$incomplete_environment"
  assert_configuration_fails "$incomplete_environment" "$variable"
done

write_environment "" "$environment_file"

docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" config >/dev/null
docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" up --build --detach --wait --wait-timeout 240

backend_image="$(docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" images --quiet backend)"
frontend_image="$(docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" images --quiet frontend)"

docker run --rm --entrypoint sh "$backend_image" -c \
  'test -z "$(dotnet --list-sdks)" && test ! -d /src'
docker run --rm --entrypoint sh "$frontend_image" -c \
  'test -z "$(command -v node)" && test -z "$(command -v npm)" && test ! -d /app && test -f /usr/share/nginx/html/index.html'

docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" exec --no-TTY backend sh -c \
  'test "$Email__SmtpHost" = "mailpit" && test "$Email__SmtpPort" = "1025"'

mailpit_ui_port="$(docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" port mailpit 8025 | tail -n 1 | sed 's/.*://')"
curl --fail --silent --show-error "http://127.0.0.1:$mailpit_ui_port/readyz" >/dev/null

mailpit_smtp_port="$(docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" port mailpit 1025 | tail -n 1 | sed 's/.*://')"
exec 3<>"/dev/tcp/127.0.0.1/$mailpit_smtp_port"
IFS= read -r smtp_greeting <&3
printf 'QUIT\r\n' >&3
exec 3>&-
if [[ "$smtp_greeting" != 220* ]]; then
  echo "Mailpit SMTP did not return a 220 greeting." >&2
  exit 1
fi
echo "Mailpit readiness and SMTP checks passed."

frontend_port="$(docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" port frontend 8080 | tail -n 1 | sed 's/.*://')"
frontend_url="http://127.0.0.1:$frontend_port"

login() {
  curl --fail --silent --show-error \
    --header 'Content-Type: application/json' \
    --data '{"email":"explorer1@explorer.dev","password":"Password1!"}' \
    "$frontend_url/api/identity/login" | jq --exit-status --raw-output '.accessToken'
}

token="$(login)"
echo "Demo login passed."

docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" exec --no-TTY backend sh -c \
  'printf "docker-smoke-image-volume" > /app/images/docker-smoke-volume-check'
echo "Image volume write passed."

published_blogs="$(curl --fail --silent --show-error \
  --header "Authorization: Bearer $token" \
  "$frontend_url/api/social/blogs/published?page=1&pageSize=20")"

seed_count="$(jq '[.items[] | select(.title == "Šta je Explorer")] | length' <<<"$published_blogs")"
if [[ "$seed_count" -ne 1 ]]; then
  echo "Expected the demo blog exactly once, found $seed_count." >&2
  exit 1
fi

created_title="Docker smoke $project_name"
create_body="$(jq --null-input --arg title "$created_title" \
  '{title: $title, description: "Persistence smoke test.", images: ["https://example.com/docker-smoke.jpg"]}')"
created_blog="$(curl --fail --silent --show-error \
  --request POST \
  --header 'Content-Type: application/json' \
  --header "Authorization: Bearer $token" \
  --data "$create_body" \
  "$frontend_url/api/social/blogs")"
jq --exit-status --arg title "$created_title" '.title == $title' <<<"$created_blog" >/dev/null

docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" stop
docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" start --wait --wait-timeout 240

frontend_port="$(docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" port frontend 8080 | tail -n 1 | sed 's/.*://')"
frontend_url="http://127.0.0.1:$frontend_port"

token="$(login)"
docker compose --project-name "$project_name" --env-file "$environment_file" \
  --file "$compose_file" exec --no-TTY backend sh -c \
  'test "$(cat /app/images/docker-smoke-volume-check)" = "docker-smoke-image-volume"'
echo "Image volume persistence check passed."
published_blogs="$(curl --fail --silent --show-error \
  --header "Authorization: Bearer $token" \
  "$frontend_url/api/social/blogs/published?page=1&pageSize=20")"
seed_count="$(jq '[.items[] | select(.title == "Šta je Explorer")] | length' <<<"$published_blogs")"

own_blogs="$(curl --fail --silent --show-error \
  --header "Authorization: Bearer $token" \
  "$frontend_url/api/social/blogs/mine")"
created_count="$(jq --arg title "$created_title" '[.[] | select(.title == $title)] | length' <<<"$own_blogs")"

if [[ "$seed_count" -ne 1 || "$created_count" -ne 1 ]]; then
  echo "Data did not persist or demo data was duplicated after restart." >&2
  exit 1
fi

echo "Docker smoke test passed."
