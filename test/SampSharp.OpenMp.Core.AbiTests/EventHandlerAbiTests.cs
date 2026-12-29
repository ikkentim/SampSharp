using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.AbiTests;

/// <summary>
/// Invokes every callback of every event handler through the native proxy and verifies what arrives in C#, and what the
/// component receives back.
/// </summary>
public class EventHandlerAbiTests
{
    private static readonly Type[] _handlers = typeof(IPlayer).Assembly.GetTypes()
        .Where(t => t.IsInterface && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEventHandler<>)))
        // IPoolEventHandler<T> is generic; any entity type will do.
        .Select(t => t.IsGenericTypeDefinition ? t.MakeGenericType(typeof(IPlayer)) : t)
        .OrderBy(t => t.Name)
        .ToArray();

    public static TheoryData<string, string, bool> Callbacks
    {
        get
        {
            var data = new TheoryData<string, string, bool>();

            foreach (var handler in _handlers)
            {
                foreach (var method in handler.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                {
                    data.Add(handler.Name, method.Name, true);
                    data.Add(handler.Name, method.Name, false);
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Callbacks))]
    public void Callback_should_cross_the_boundary_intact(string handlerName, string methodName, bool flag)
    {
        var handlerType = _handlers.Single(t => t.Name == handlerName);
        var method = handlerType.GetMethod(methodName)!;

        // The answer is the opposite of the flag, which is the value of bool arguments.
        object?[]? received = null;
        var calls = 0;

        Action<MethodInfo, object?[]> record = (called, args) =>
        {
            called.Name.ShouldBe(methodName);
            received = args;
            calls++;
        };

        var returned = (int)typeof(EventHandlerAbiTests)
            .GetMethod(nameof(Invoke), BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(handlerType)
            .Invoke(null, [ExportName(handlerType), CallbackName(method), record, !flag, flag])!;

        calls.ShouldBe(1);

        var parameters = method.GetParameters();
        var actual = parameters.Select((p, i) => $"{p.Name}={ExpectedValues.Describe(received![i])}");
        var expected = parameters.Select((p, i) => $"{p.Name}={ExpectedValues.Expected(p.ParameterType, i, flag)}");

        actual.ShouldBe(expected);
        returned.ShouldBe(method.ReturnType == typeof(bool) && !flag ? 1 : 0);
    }

    private static string ExportName(Type handlerType)
    {
        return $"AbiTest_{handlerType.Name.Split('`')[0][1..]}Impl_invoke";
    }

    private static string CallbackName(MethodInfo method)
    {
        return $"{char.ToLowerInvariant(method.Name[0])}{method.Name[1..]}";
    }

    private static int Invoke<T>(string export, string callback, Action<MethodInfo, object?[]> record, bool answer, bool flag)
        where T : class, IEventHandler<T>
    {
        var library = NativeLibrary.Load("SampSharp", typeof(EventHandlerAbiTests).Assembly, null);

        NativeLibrary.TryGetExport(library, export, out var function)
            .ShouldBeTrue($"Export {export} is missing.");

        var handler = CreateHandler<T>(record, answer);

        var reference = T.Marshaller.Marshal(handler);
        var native = reference.Create();

        var name = Marshal.StringToCoTaskMemUTF8(callback);

        try
        {
            int result;
            unsafe
            {
                result = ((delegate* unmanaged[Cdecl]<nint, nint, int, int>)function)(native, name, flag ? 1 : 0);
            }

            result.ShouldNotBe(-1, $"The proxy behind {export} has no PROXY_EVENT for {callback}.");
            return result;
        }
        finally
        {
            Marshal.FreeCoTaskMem(name);
            reference.Free();
        }
    }

    private static T CreateHandler<T>(Action<MethodInfo, object?[]> record, bool answer) where T : class
    {
        if (new NetworkRecordingHandler(record, answer) is T network)
        {
            return network;
        }

        var handler = DispatchProxy.Create<T, RecordingHandler>();
        var recorder = (RecordingHandler)(object)handler;
        recorder.Record = record;
        recorder.Answer = answer;
        return handler;
    }

    // A DispatchProxy cannot pass on a ref struct, such as the bit stream of the network handlers. Its handle is recorded.
    private sealed class NetworkRecordingHandler(Action<MethodInfo, object?[]> record, bool answer)
        : INetworkInEventHandler, INetworkOutEventHandler, ISingleNetworkInEventHandler, ISingleNetworkOutEventHandler
    {
        public bool OnReceivePacket(IPlayer peer, int id, NetworkBitStream bs)
        {
            return Record(typeof(INetworkInEventHandler), [peer, id, bs.Handle]);
        }

        public bool OnReceiveRPC(IPlayer peer, int id, NetworkBitStream bs)
        {
            return Record(typeof(INetworkInEventHandler), [peer, id, bs.Handle]);
        }

        public bool OnSendPacket(IPlayer peer, int id, NetworkBitStream bs)
        {
            return Record(typeof(INetworkOutEventHandler), [peer, id, bs.Handle]);
        }

        public bool OnSendRPC(IPlayer peer, int id, NetworkBitStream bs)
        {
            return Record(typeof(INetworkOutEventHandler), [peer, id, bs.Handle]);
        }

        public bool OnReceive(IPlayer peer, NetworkBitStream bs)
        {
            return Record(typeof(ISingleNetworkInEventHandler), [peer, bs.Handle]);
        }

        public bool OnSend(IPlayer peer, NetworkBitStream bs)
        {
            return Record(typeof(ISingleNetworkOutEventHandler), [peer, bs.Handle]);
        }

        private bool Record(Type handler, object?[] args, [CallerMemberName] string method = "")
        {
            record(handler.GetMethod(method)!, args);
            return answer;
        }
    }

    public class RecordingHandler : DispatchProxy
    {
        public Action<MethodInfo, object?[]> Record { get; set; } = null!;

        public bool Answer { get; set; }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            Record(targetMethod!, args!);
            return targetMethod!.ReturnType == typeof(bool) ? Answer : null;
        }
    }
}
