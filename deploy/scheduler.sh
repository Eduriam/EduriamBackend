#!/bin/sh
set -eu

run_job() {
    job="$1"
    interval="$2"
    last_slot=-1
    while true; do
        now=$(date +%s)
        slot=$((now / interval))
        if [ "$slot" != "$last_slot" ]; then
            last_slot=$slot
            if curl --fail --silent --show-error --connect-timeout 10 \
                --request POST "http://jobs:8080/api/jobs/$job/run"; then
                touch "/tmp/eduriam-$job-ready"
            else
                echo "$(date -u) $job failed" >&2
            fi
        fi
        sleep 5
    done
}

# Each job has a separate sequential loop and cannot overlap itself.
rm -f /tmp/eduriam-streaks-ready /tmp/eduriam-reminders-ready /tmp/eduriam-tournaments-ready
run_job streaks 60 &
run_job reminders 900 &
run_job tournaments 900 &
wait
