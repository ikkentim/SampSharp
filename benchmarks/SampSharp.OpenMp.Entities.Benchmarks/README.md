# Entities benchmarks

[BenchmarkDotNet](https://benchmarkdotnet.org/) benchmarks of the entity manager and of event dispatching. They run without an open.mp server.

Run all benchmarks from the repository root:

```
dotnet run -c Release --project benchmarks/SampSharp.OpenMp.Entities.Benchmarks -- --filter "*"
```

Use `--filter "*QueryBenchmarks*"` for one class, `--job short` for a quicker but less accurate run, and `--job dry` to
only check that the benchmarks run. To compare a change, run the benchmarks before and after it on the same machine.
