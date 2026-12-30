#!/usr/bin/env bash
set -euo pipefail

repo=$(cd "$(dirname "$0")/../.." && pwd)
test_root=$(mktemp -d)
trap 'rm -rf -- "$test_root"' EXIT
mkdir -p "$test_root/bin" "$test_root/server"
touch "$test_root/server/docker-compose.yml" "$test_root/server/docker-compose.deploy.local.yml"

cat > "$test_root/bin/scp" <<'EOF'
#!/usr/bin/env bash
echo scp >> "$EVENTS"
EOF

cat > "$test_root/bin/ssh" <<'EOF'
#!/usr/bin/env bash
while [[ "$1" != 'bash /opt/explorer/deploy-remote.sh' ]]; do shift; done
shift
echo "remote:$1" >> "$EVENTS"
if [[ "$1" == finish && "$SCENARIO" == cleanup_failure ]]; then
  exit 1
fi
bash "$REPO/scripts/deploy-remote.sh" "$@"
EOF

cat > "$test_root/bin/docker" <<'EOF'
#!/usr/bin/env bash
if [[ "$1" == --config ]]; then exit 0; fi
if [[ "$1" == inspect ]]; then
  case "$3" in
    *PortBindings*) echo '127.0.0.1:4200;' ;;
    *)
      if [[ "$4" == frontend-container ]]; then echo "$(cat "$STATE")-frontend-id"
      else echo "$(cat "$STATE")-backend-id"; fi ;;
  esac
  exit 0
fi
if [[ "$1" == image ]]; then
  case "$2" in
    tag|rm) exit 0 ;;
    inspect) echo old-id; exit 0 ;;
    ls) exit 0 ;;
  esac
fi
if [[ "$1" == compose ]]; then
  shift
  while [[ "$1" == -f ]]; do shift 2; done
  case "$1" in
    ps)
      if [[ "${2:-}" == -q ]]; then
        if [[ "$SCENARIO" != stopped_backend || "$3" != backend ]]; then echo "$3-container"; fi
      else echo 'backend and frontend running'; fi ;;
    pull)
      echo pull >> "$EVENTS"
      [[ "$SCENARIO" != pull_failure ]] || exit 1 ;;
    up)
      if [[ "$BACKEND_IMAGE" == explorer-rollback-backend:previous ]]; then
        echo rollback >> "$EVENTS"
        [[ "$SCENARIO" != rollback_failure ]] || exit 1
        echo old > "$STATE"
      else
        echo replace >> "$EVENTS"
        echo new > "$STATE"
      fi ;;
  esac
  exit 0
fi
exit 1
EOF

cat > "$test_root/bin/curl" <<'EOF'
#!/usr/bin/env bash
url=${!#}
case "$url" in
  */api/identity/login) echo '{"accessToken":"test-token"}' ;;
  */api/social/blogs/*)
    if [[ "$SCENARIO" == smoke_failure || "$SCENARIO" == rollback_failure ]] \
      && [[ "$(cat "$STATE")" == new ]]; then exit 22; fi
    echo '{"id":"blog-id","title":"Existing blog"}' ;;
esac
EOF

cat > "$test_root/bin/jq" <<'EOF'
#!/usr/bin/env bash
case "$1" in
  -nc) echo '{"email":"test@example.invalid","password":"test"}' ;;
  -er) echo test-token ;;
  -e) cat >/dev/null ;;
esac
EOF
chmod +x "$test_root/bin/"*

export PATH="$test_root/bin:$PATH" REPO="$repo" DEPLOY_DIRECTORY="$test_root/server"
export EVENTS="$test_root/events" STATE="$test_root/state"
export DEPLOY_HOST=test.invalid DEPLOY_USER=test DEPLOY_SSH_KEY=test DEPLOY_KNOWN_HOSTS=test
export GHCR_TOKEN=test BACKEND_IMAGE=ghcr.io/test/backend:new FRONTEND_IMAGE=ghcr.io/test/frontend:new
export SMOKE_EMAIL=test@example.invalid SMOKE_PASSWORD=test SMOKE_BLOG_ID=blog-id
export SMOKE_BLOG_TITLE='Existing blog' GITHUB_ACTOR=test

run_case() {
  export SCENARIO=$1
  : > "$EVENTS"
  echo old > "$STATE"
  if bash "$repo/scripts/deploy.sh" > "$test_root/output" 2>&1; then result=0; else result=$?; fi
}

run_case pull_failure
[[ "$result" -ne 0 && "$(cat "$STATE")" == old ]]
grep -q '^pull$' "$EVENTS"
! grep -q '^replace$\|^rollback$' "$EVENTS"
grep -q '^remote:abort$' "$EVENTS"
grep -q '^remote:status$' "$EVENTS"

run_case stopped_backend
[[ "$result" -ne 0 && "$(cat "$STATE")" == old ]]
! grep -q '^pull$\|^replace$\|^rollback$' "$EVENTS"

run_case smoke_failure
[[ "$result" -ne 0 && "$(cat "$STATE")" == old ]]
grep -q '^rollback$' "$EVENTS"
grep -q '^remote:finish$' "$EVENTS"
grep -q '^remote:status$' "$EVENTS"
[[ ! -e "$DEPLOY_DIRECTORY/.deploy-replacing" ]]

run_case rollback_failure
[[ "$result" -ne 0 && "$(cat "$STATE")" == new ]]
grep -q '^rollback$' "$EVENTS"
! grep -q '^remote:finish$' "$EVENTS"
grep -q '^remote:status$' "$EVENTS"

run_case cleanup_failure
[[ "$result" -eq 0 && "$(cat "$STATE")" == new ]]
grep -q 'temporary state cleanup failed' "$test_root/output"
! grep -q '^rollback$' "$EVENTS"
[[ -e "$DEPLOY_DIRECTORY/.deploy-replacing" ]]

export SCENARIO=pull_failure
: > "$EVENTS"
if bash "$repo/scripts/deploy.sh" > "$test_root/output" 2>&1; then result=0; else result=$?; fi
[[ "$result" -ne 0 && "$(cat "$STATE")" == new ]]
! grep -q '^rollback$' "$EVENTS"
[[ ! -e "$DEPLOY_DIRECTORY/.deploy-replacing" ]]

echo 'Deployment script scenarios passed.'
