#!/usr/bin/env bash
set -euo pipefail

cd "${DEPLOY_DIRECTORY:-/opt/explorer}"
base=(docker compose -f docker-compose.yml -f docker-compose.deploy.local.yml)
compose=("${base[@]}" -f docker-compose.deploy.yml)
previous=.deploy-previous-images
new_images=.deploy-new-images
replacing=.deploy-replacing
rollback_backend=explorer-rollback-backend:previous
rollback_frontend=explorer-rollback-frontend:previous

run_compose() {
  BACKEND_IMAGE="$1" FRONTEND_IMAGE="$2" "${compose[@]}" "${@:3}"
}

running_image_id() {
  container=$("${base[@]}" ps -q "$1")
  if [[ -z "$container" ]]; then
    echo "Required container $1 is not running." >&2
    return 1
  fi
  docker inspect --format '{{.Image}}' "$container"
}

cleanup_images() {
  mapfile -t deployed < "$new_images"
  current_backend=$(running_image_id backend)
  current_frontend=$(running_image_id frontend)
  rollback_backend_id=$(docker image inspect --format '{{.Id}}' "$rollback_backend")
  rollback_frontend_id=$(docker image inspect --format '{{.Id}}' "$rollback_frontend")

  # Only tags from this application's two GHCR repositories are candidates.
  for repository in "${deployed[0]%:*}" "${deployed[1]%:*}"; do
    while IFS= read -r reference; do
      test -n "$reference" || continue
      image_id=$(docker image inspect --format '{{.Id}}' "$reference") || continue
      if [[ "$image_id" != "$current_backend" && "$image_id" != "$current_frontend" \
        && "$image_id" != "$rollback_backend_id" && "$image_id" != "$rollback_frontend_id" ]]; then
        docker image rm "$reference" || echo "Could not remove unused image $reference" >&2
      fi
    done < <(docker image ls --format '{{.Repository}}:{{.Tag}}' --filter "reference=$repository:*")
  done
}

case "${1:-}" in
  deploy)
    backend_image=${2:?Missing backend image}
    frontend_image=${3:?Missing frontend image}
    # A verified deployment may leave state behind if the cleanup SSH call failed.
    rm -f "$previous" "$new_images" "$replacing"
    test -f docker-compose.deploy.local.yml
    frontend_container=$("${base[@]}" ps -q frontend)
    test -n "$frontend_container"
    frontend_binding=$(docker inspect --format '{{range (index .HostConfig.PortBindings "8080/tcp")}}{{.HostIp}}:{{.HostPort}};{{end}}' "$frontend_container")
    if [[ "$frontend_binding" != '127.0.0.1:4200;' ]]; then
      echo "Frontend must be bound only to 127.0.0.1:4200; found: $frontend_binding" >&2
      exit 1
    fi
    old_backend_id=$(running_image_id backend)
    old_frontend_id=$(running_image_id frontend)
    docker image tag "$old_backend_id" "$rollback_backend"
    docker image tag "$old_frontend_id" "$rollback_frontend"
    printf '%s\n%s\n' "$rollback_backend" "$rollback_frontend" > "$previous.tmp"
    mv "$previous.tmp" "$previous"
    printf '%s\n%s\n' "$backend_image" "$frontend_image" > "$new_images.tmp"
    mv "$new_images.tmp" "$new_images"
    rm -f "$replacing"

    docker_config=$(mktemp -d)
    trap 'rm -rf -- "$docker_config"' EXIT
    IFS= read -r registry_token
    printf '%s' "$registry_token" | docker --config "$docker_config" login ghcr.io -u "${4:?Missing registry user}" --password-stdin >/dev/null
    unset registry_token
    DOCKER_CONFIG="$docker_config" run_compose "$backend_image" "$frontend_image" pull backend frontend
    touch "$replacing"
    run_compose "$backend_image" "$frontend_image" up -d --no-build --no-deps --wait --wait-timeout 180 backend frontend
    ;;
  rollback)
    test -f "$previous"
    mapfile -t old_images < "$previous"
    test "${#old_images[@]}" -eq 2
    run_compose "${old_images[0]}" "${old_images[1]}" up -d --no-build --no-deps --wait --wait-timeout 180 backend frontend
    ;;
  finish)
    test -f "$new_images"
    cleanup_images || echo 'Could not remove all unused application images.' >&2
    rm -f "$previous" "$new_images" "$replacing"
    ;;
  abort)
    if [[ -f "$new_images" ]]; then
      cleanup_images || echo 'Could not remove all unused application images.' >&2
    fi
    rm -f "$previous" "$new_images" "$replacing"
    ;;
  replaced)
    test -f "$replacing"
    test -f "$new_images"
    IFS= read -r recorded_image < "$new_images"
    test "$recorded_image" = "${2:?Missing backend image}"
    ;;
  status)
    "${base[@]}" ps backend frontend
    ;;
  *)
    echo "Usage: deploy-remote.sh {deploy|rollback|finish|abort|replaced|status}" >&2
    exit 2
    ;;
esac
