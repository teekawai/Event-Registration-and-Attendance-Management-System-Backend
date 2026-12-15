#!/usr/bin/env bash
# Chạy trên VPS, trong thư mục repo đã checkout đúng commit (CD gọi qua SSH, xem .github/workflows/cd.yml).
#   ./deploy/deploy.sh <image-tag> <ghcr-user> <fe-image-tag>   # token GHCR đọc từ stdin
# <image-tag>: SHA commit backend (api, migrator); <fe-image-tag>: SHA commit FE. Quay lại bản cũ: chạy lại với 2 SHA cũ.
# Pull image đã build sẵn trên GitHub Actions rồi chạy lại: migrate → db-init → api, fe, caddy.
set -euo pipefail

tag="${1:?Thiếu image tag (commit SHA)}"
ghcr_user="${2:?Thiếu user GHCR}"
fe_tag="${3:?Thiếu image tag FE (commit SHA của repo FE)}"
compose=(docker compose -f compose.yaml -f compose.prod.yaml)

IFS= read -r ghcr_token
printf '%s\n' "$ghcr_token" | docker login ghcr.io -u "$ghcr_user" --password-stdin >/dev/null
unset ghcr_token
trap 'docker logout ghcr.io >/dev/null 2>&1 || true' EXIT

export IMAGE_TAG="$tag" FE_IMAGE_TAG="$fe_tag"
"${compose[@]}" pull --quiet migrate api fe
"${compose[@]}" up -d --no-build --remove-orphans
docker image prune -f >/dev/null

"${compose[@]}" ps
echo "Đã deploy API $tag, FE $fe_tag"
