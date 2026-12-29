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

The project is part of `SampSharp.slnx`, so it is always built. `dotnet test SampSharp.slnx` skips these tests when
there is no component in `build/cmake/component-abi`; testing this project by itself fails instead. A component which was
built earlier is used as it is, so build it again after a change to the component.

## Coverage

Every callback of every `[OpenMpEventHandler]` interface is invoked. The proxy macros add the test exports themselves
(`src/sampsharp-component/abi-tests/events.hpp`), so a new callback needs nothing extra; a new parameter type needs a
value in `arguments.hpp` and the matching description in `ExpectedValues.cs`.

Not covered: calls from C# to open.mp, whether open.mp raises the events, and the registration with the event
dispatchers. Entity arguments are fake addresses, so only the pointer is verified.

## Signatures

`SignatureAbiTests` compares every P/Invoke declaration with the export it calls. The proxy macros describe their exports
automatically; a handwritten export needs an `ABI_SIGNATURE(name)` line.

It finds differences in width, int versus float and by value versus pointer. It does not find swapped parameters of the
same type, differences in signedness, or different field layouts in structs of equal size.

On Windows it also finds a small struct with constructors, such as `Colour`, as return type: MSVC returns it through a
hidden pointer, while C# expects it in a register. Add a `proxy_return` specialization in `proxy-api.hpp`, which returns a plain
struct instead; the component does not build without one.

## Bit streams

`NetworkBitStreamAbiTests` compares the C# readers and writers of `NetworkBitStream` with those of open.mp, using
`abi-tests/network-bitstream.inl`. A new encoding needs a line there and in the tests.

## Return values

Sizes do not show whether both sides use the same calling convention. `ReturnValueAbiTests` calls a test export for every
type which goes through `proxy_return`. A new specialization needs a line in `abi-tests/returns.cpp` and a test.
