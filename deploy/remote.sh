#!/bin/sh
set -eu
action="$1"
environment="$2"
case "$environment" in
    stage) project=eduriam-stage; port=8081; aspnet=Staging ;;
    prod) project=eduriam-prod; port=8082; aspnet=Production ;;
    *) echo "Invalid environment" >&2; exit 1 ;;
esac
base="$HOME/eduriam/$environment"
mkdir -p "$base"

compose() {
    directory="$1"
    shift
    docker compose -p "$project" --env-file "$directory/version.env" -f "$directory/compose.yaml" "$@"
}

validate_config() {
    for config in database api jobs; do
        test -s "$base/secrets/$config.env" || { echo "Missing $base/secrets/$config.env" >&2; exit 1; }
        if grep -q REPLACE "$base/secrets/$config.env"; then
            echo "Complete $base/secrets/$config.env before deployment" >&2
            exit 1
        fi
    done
}

case "$action" in
    check)
        docker info --format '{{.Architecture}}'
        docker compose version
        ;;
    validate)
        validate_config
        ;;
    deploy)
        sha="$3"
        version="$4"
        operation="${5:-release}"
        candidate="$base/versions/$sha"
        validate_config
        # The scheduler runs as an unprivileged user in its container.
        chmod 644 "$candidate/scheduler.sh"
        docker image inspect "eduriam-api:$sha" "eduriam-jobs:$sha" >/dev/null
        docker network inspect "${project}_default" >/dev/null 2>&1 || docker network create "${project}_default" >/dev/null
        gateway=$(docker network inspect --format '{{(index .IPAM.Config 0).Gateway}}' "${project}_default")
        printf 'EDURIAM_SHA=%s\nEDURIAM_API_PORT=%s\nEDURIAM_ASPNET_ENVIRONMENT=%s\nEDURIAM_NETWORK=%s\nEDURIAM_PROXY_ADDRESS=%s\n' \
            "$sha" "$port" "$aspnet" "${project}_default" "$gateway" > "$candidate/version.env"
        # Serialize manual and automated operations for this environment.
        exec 9>"$base/deploy.lock"
        flock 9
        if [ "$environment" = prod ] && [ "$operation" = rollback ]; then
            test -f "$base/releases/$version" && test "$(cat "$base/releases/$version")" = "$sha" ||
                { echo "This release has not been successfully deployed before." >&2; exit 1; }
        fi
        if [ "$environment" = prod ] && [ "$operation" = release ]; then
            test -f "$HOME/eduriam/stage/deployed/$sha" ||
                { echo "This commit has not completed a staging deployment." >&2; exit 1; }
        fi
        printf '%s\n' "$sha" > "$base/attempted"
        compose "$candidate" stop scheduler
        if ! compose "$candidate" up -d --wait --wait-timeout 240 database api jobs; then
            echo "Deployment failed. Scheduler stopped; inspect logs and schema before retrying or rolling back." >&2
            exit 1
        fi
        compose "$candidate" up -d --wait --wait-timeout 150 scheduler
        printf '%s\n' "$sha" > "$base/current.new"
        mv "$base/current.new" "$base/current"
        printf '%s\n' "$version" > "$base/current-version.new"
        mv "$base/current-version.new" "$base/current-version"
        if [ "$environment" = prod ]; then
            mkdir -p "$base/releases"
            printf '%s\n' "$sha" > "$base/releases/$version"
        else
            mkdir -p "$base/deployed"
            touch "$base/deployed/$sha"
        fi
        rm -f "$base/attempted"
        echo "$project deployed $version ($sha)"
        ;;
    status)
        if [ -f "$base/attempted" ]; then
            echo "Last deployment failed or is incomplete: $(cat "$base/attempted")" >&2
            compose "$base/versions/$(cat "$base/attempted")" ps
            exit 1
        fi
        test -f "$base/current"
        cat "$base/current-version"
        cat "$base/current"
        compose "$base/versions/$(cat "$base/current")" ps
        ;;
    current)
        test ! -f "$base/attempted"
        test -f "$base/current"
        directory="$base/versions/$(cat "$base/current")"
        for service in database api jobs; do
            container=$(compose "$directory" ps -q "$service")
            test -n "$container" && test "$(docker inspect --format '{{.State.Health.Status}}' "$container")" = healthy ||
                { echo "$service is not healthy" >&2; exit 1; }
        done
        scheduler=$(compose "$directory" ps -q scheduler)
        test -n "$scheduler" && test "$(docker inspect --format '{{.State.Health.Status}}' "$scheduler")" = healthy
        cat "$base/current"
        ;;
    logs)
        if [ -f "$base/attempted" ]; then
            selected=$(cat "$base/attempted")
        else
            selected=$(cat "$base/current")
        fi
        compose "$base/versions/$selected" logs --tail 200
        ;;
    backup)
        exec 9>"$base/deploy.lock"
        flock 9
        mkdir -p "$base/backups"
        umask 077
        destination="$base/backups/$(date -u +%Y%m%dT%H%M%SZ).dump"
        compose "$base/versions/$(cat "$base/current")" exec -T database sh -c 'PGPASSWORD="$POSTGRES_PASSWORD" pg_dump -Fc -U "$POSTGRES_USER" "$POSTGRES_DB"' > "$destination.tmp" ||
            { rm -f "$destination.tmp"; exit 1; }
        mv "$destination.tmp" "$destination"
        echo "$destination"
        ;;
    *) echo "Invalid operation" >&2; exit 1 ;;
esac
