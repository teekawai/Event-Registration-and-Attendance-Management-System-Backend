#!/usr/bin/env bash
# Chạy trên VPS, trong thư mục repo đã checkout đúng commit (CD gọi qua SSH, xem .github/workflows/cd.yml).
#   ./deploy/deploy.sh <image-tag> <ghcr-user>   # token GHCR đọc từ stdin
# Pull image đã build sẵn trên GitHub Actions rồi chạy lại: migrate → db-init → api, fe, caddy.
set -euo pipefail

tag="${1:?Thiếu image tag (commit SHA)}"
ghcr_user="${2:?Thiếu user GHCR}"
compose=(docker compose -f compose.yaml -f compose.prod.yaml)

IFS= read -r ghcr_token
printf '%s\n' "$ghcr_token" | docker login ghcr.io -u "$ghcr_user" --password-stdin >/dev/null
unset ghcr_token
trap 'docker logout ghcr.io >/dev/null 2>&1 || true' EXIT

export IMAGE_TAG="$tag"
"${compose[@]}" pull --quiet migrate api fe
"${compose[@]}" up -d --no-build --remove-orphans
docker image prune -f >/dev/null

"${compose[@]}" ps
echo "Đã deploy $tag"
