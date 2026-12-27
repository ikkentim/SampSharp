# ABI tests

Verifies the boundary between the C# libraries and the open.mp component. The tests load the component into the test
process and need no server.

Build the component with the test exports into its own build directory, then run the tests (from the repository root):

```
cmake -S src/sampsharp-component -B build/cmake/component-abi -T ClangCL -DSAMPSHARP_ABI_TESTS=ON
cmake --build build/cmake/component-abi --config RelWithDebInfo
dotnet test test/SampSharp.OpenMp.Core.AbiTests
```

On Linux, omit `-T ClangCL` and `--config`, add `-DCMAKE_BUILD_TYPE=RelWithDebInfo`.

This is a proof of concept covering two callbacks. It does not test whether open.mp raises these events, nor the
registration with the event dispatchers.
