#!/bin/bash
influx bucket create --name 5min --org Gruppe3
influx bucket create --name 3h --org Gruppe3

influx task create --file ./tasks/5minTask.flux
influx task create --file ./tasks/3hTask.flux