using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents a marshaller entrypoint for marshalling <see cref="ObjectMaterialData" /> to its unmanaged counterpart.
/// </summary>
[CustomMarshaller(typeof(ObjectMaterialData), MarshalMode.ManagedToUnmanagedOut, typeof(NativeToManaged))]
public static class ObjectMaterialDataMarshaller
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public static class NativeToManaged
    {
        public static ObjectMaterialData? ConvertToManaged(BlittableStructRef<NativeObjMat> unmanaged)
        {
            if (!unmanaged.HasValue)
            {
                return null;
            }

            var native = unmanaged.GetValueOrDefault();

            return FromNative(native);
        }

        private static ObjectMaterialData FromNative(NativeObjMat native)
        {
            unsafe
            {
                return new ObjectMaterialData(native.Data.Model, native.Data.MaterialSize, native.Data.FontSize, native.Data.Alignment, native.Data.Bold, native.MaterialColour, native.BackgroundColour,
                    native.TextOrTXD.ToString(), native.FontOrTexture.ToString(), native.Type, native.Used);
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public readonly struct NativeObjMat
    {
        public readonly NativeObjMatUnion Data;
        public readonly Colour MaterialColour;
        public readonly Colour BackgroundColour;
        public readonly HybridString32 TextOrTXD;
        public readonly HybridString32 FontOrTexture;
        public readonly MaterialType Type;
        public readonly BlittableBoolean Used;
    }

    [StructLayout(LayoutKind.Explicit)]
    public readonly struct NativeObjMatUnion
    {
        [FieldOffset(0)] public readonly unsafe int Model;
        [FieldOffset(0)] public readonly unsafe byte MaterialSize;
        [FieldOffset(1)] public readonly unsafe byte FontSize;
        [FieldOffset(2)] public readonly unsafe byte Alignment;
        [FieldOffset(3)] public readonly unsafe BlittableBoolean Bold;
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}