#!/bin/bash
LATEST_BACKUP=$(ls -td ./backups/influxdb2/backup_* | head -n 1)
docker cp "${LATEST_BACKUP}" heattracker_influxdb2:/tmp/influx_backup && \
docker exec heattracker_influxdb2 influx restore /tmp/influx_backup --full && \
docker exec heattracker_influxdb2 rm -rf /tmp/influx_backup