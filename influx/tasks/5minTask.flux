option orgName = "Gruppe3"
option originBucket = "heattracker"
option targetBucket = "5min"

option task = {
  name: "average_temperature_5min",
  every: 5m,
  offset: 0s
}

from(bucket: originBucket)
  |> range(start: -task.every)
  |> filter(fn: (r) => r._measurement == "mqtt_consumer")
  |> filter(fn: (r) => r._field == "value_0")
  |> aggregateWindow(every: 5m, fn: mean, createEmpty: false)
  |> to(
      bucket: targetBucket,
      org: orgName
  )