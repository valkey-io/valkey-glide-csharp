# Time

Guidelines for time values (durations and points in time) in the Valkey GLIDE C# client.

- In the public API, use `TimeSpan` for durations and `DateTimeOffset` for points in time.
  This provides a convenient interface for users.
- Convert `TimeSpan` and `DateTimeOffset` values with [`TimeUtils`](../sources/Valkey.Glide/Internals/TimeUtils.cs)
  as soon as the client receives them. This ensures [fail-fast validation](api.md) and consistent conversions.

## References

- [Choose between DateTime, DateOnly, DateTimeOffset, TimeSpan, TimeOnly, and TimeZoneInfo](https://learn.microsoft.com/en-gb/dotnet/standard/datetime/choosing-between-datetime#the-datetimeoffset-structure)
