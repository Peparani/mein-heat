option orgName = "Gruppe3"
option originBucket = "5min"
option targetBucket = "30min"

option task = {
  name: "average_temperature_30min",
  every: 30m,
  offset: 0s
}

from(bucket: originBucket)
  |> range(start: -task.every)
  |> filter(fn: (r) => r._measurement == "mqtt_consumer")
  |> filter(fn: (r) => r._field == "value_0")
  |> aggregateWindow(every: 30m, fn: mean, createEmpty: false)
  |> to(
      bucket: targetBucket,
      org: orgName
  )