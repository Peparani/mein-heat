#!/bin/bash
set -e

influx bucket create --name 5min --org Gruppe3
influx bucket create --name 30min --org Gruppe3
influx bucket create --name 3h --org Gruppe3

influx task create --file /docker-entrypoint-initdb.d/tasks/5minTask.flux
influx task create --file /docker-entrypoint-initdb.d/tasks/30minTask.flux
influx task create --file /docker-entrypoint-initdb.d/tasks/3hTask.flux