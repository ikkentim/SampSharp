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

## Coverage

Every callback of every `[OpenMpEventHandler]` interface is invoked. A new callback needs one `ABI_EVENT` line in
`src/sampsharp-component/abi-tests/event-handlers.inl`; a new parameter type needs a value in `arguments.hpp` and the
matching description in `ExpectedValues.cs`.

Not covered: calls from C# to open.mp, whether open.mp raises the events, and the registration with the event
dispatchers. Entity arguments are fake addresses, so only the pointer is verified.
