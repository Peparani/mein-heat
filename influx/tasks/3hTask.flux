option orgName = "Gruppe3"
option originBucket = "30min"
option targetBucket = "3h"

option task = {
  name: "average_temperature_3h",
  every: 3h,
  offset: 0s
}

from(bucket: originBucket)
  |> range(start: -task.every)
  |> filter(fn: (r) => r._measurement == "mqtt_consumer")
  |> filter(fn: (r) => r._field == "value_0")
  |> aggregateWindow(every: 3h, fn: mean, createEmpty: false)
  |> to(
      bucket: targetBucket,
      org: orgName
  )