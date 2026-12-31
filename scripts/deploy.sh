#!/usr/bin/env bash
set -euo pipefail

: "${DEPLOY_HOST:?}"
: "${DEPLOY_USER:?}"
: "${DEPLOY_SSH_KEY:?}"
: "${DEPLOY_KNOWN_HOSTS:?}"
: "${GHCR_TOKEN:?}"
: "${BACKEND_IMAGE:?}"
: "${FRONTEND_IMAGE:?}"
: "${SMOKE_EMAIL:?}"
: "${SMOKE_PASSWORD:?}"
: "${SMOKE_BLOG_ID:?}"
: "${SMOKE_BLOG_TITLE:?}"

ssh_dir=$(mktemp -d)
printf '%s\n' "$DEPLOY_SSH_KEY" > "$ssh_dir/key"
printf '%s\n' "$DEPLOY_KNOWN_HOSTS" > "$ssh_dir/known_hosts"
chmod 600 "$ssh_dir/key" "$ssh_dir/known_hosts"
ssh_options=(-i "$ssh_dir/key" -o IdentitiesOnly=yes -o StrictHostKeyChecking=yes -o "UserKnownHostsFile=$ssh_dir/known_hosts")
server="$DEPLOY_USER@$DEPLOY_HOST"
connected=false

remote() {
  ssh "${ssh_options[@]}" "$server" "bash /opt/explorer/deploy-remote.sh" "$@"
}

smoke() {
  if ! curl --fail --location --silent --show-error --max-time 20 --output /dev/null https://explorer6.app/; then
    echo 'Public page check failed.' >&2
    return 1
  fi

  if ! login_body=$(jq -nc --arg email "$SMOKE_EMAIL" --arg password "$SMOKE_PASSWORD" '{email:$email,password:$password}'); then
    echo 'Could not prepare login request.' >&2
    return 1
  fi
  if ! login_result=$(curl --fail --silent --show-error --max-time 20 \
    --header 'Content-Type: application/json' --data "$login_body" \
    https://explorer6.app/api/identity/login); then
    echo 'Test account login failed.' >&2
    return 1
  fi
  if ! token=$(jq -er '.accessToken | select(type == "string" and length > 0)' <<< "$login_result"); then
    echo 'Login did not return an access token.' >&2
    return 1
  fi
  if ! blog_result=$(curl --fail --silent --show-error --max-time 20 \
    --header "Authorization: Bearer $token" \
    "https://explorer6.app/api/social/blogs/$SMOKE_BLOG_ID"); then
    echo 'Existing blog request failed.' >&2
    return 1
  fi
  if ! jq -e --arg id "$SMOKE_BLOG_ID" --arg title "$SMOKE_BLOG_TITLE" \
    '.id == $id and .title == $title' <<< "$blog_result" >/dev/null; then
    echo 'Existing blog did not match the expected ID and title.' >&2
    return 1
  fi
  echo 'Public page, login and existing blog passed.'
}

on_exit() {
  result=$?
  trap - EXIT
  if (( result != 0 )); then
    if [[ "$connected" == true ]]; then
      marker_status=0
      remote replaced "$BACKEND_IMAGE" || marker_status=$?
      if (( marker_status == 0 )); then
        echo 'Deployment failed after replacement. Restoring previous images.' >&2
        if remote rollback && smoke; then
          echo 'Previous version restored and public check passed.' >&2
          remote finish || echo 'Could not clean deployment state after rollback.' >&2
        else
          echo 'Rollback or its public check failed.' >&2
        fi
      elif (( marker_status == 1 )); then
        remote abort || echo 'Could not clean deployment state before replacement.' >&2
      else
        echo 'Could not determine whether replacement started; deployment state was kept.' >&2
      fi
      remote status || true
    fi
  fi
  rm -rf -- "$ssh_dir"
  exit "$result"
}
trap on_exit EXIT

scp "${ssh_options[@]}" docker-compose.deploy.yml scripts/deploy-remote.sh "$server:/opt/explorer/"
connected=true
printf '%s\n' "$GHCR_TOKEN" | remote deploy "$BACKEND_IMAGE" "$FRONTEND_IMAGE" "$GITHUB_ACTOR"
smoke
remote finish || echo 'Deployment verified, but temporary state cleanup failed.' >&2
echo 'Deployment completed.'
