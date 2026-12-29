// Test-only exports which use open.mp's own bit stream functions, included at the end of proxies/network-bitstream.cpp.

// Writes a value in every encoding. NetworkBitStreamAbiTests writes and reads the same values.
extern "C" SDK_EXPORT void __CDECL AbiTest_NetworkBitStreamWrite(NetworkBitStream* stream)
{
    GTAQuat rotation;
    rotation.q.w = -0.5f;
    rotation.q.x = 0.5f;
    rotation.q.y = -0.5f;
    rotation.q.z = 0.5f;

    stream->writeBIT(true);
    stream->writeUINT8(200);
    stream->writeINT16(-1234);
    stream->writeUINT32(0xDEADBEEF);
    stream->writeBIT(false);
    stream->writeFLOAT(1.5f);
    stream->writeVEC3(Vector3(1.0f, -2.0f, 3.0f));
    stream->writeDynStr8("hello");
    stream->writeDynStr16("open");
    stream->writeDynStr32("world");
    stream->WriteCompressedStr("A compressed string");
    stream->writeCompressedVEC3(Vector3(3.0f, -4.0f, 12.0f));
    stream->writeGTAQuat(rotation);
}

// Reads a quaternion which is stored as four numbers.
extern "C" SDK_EXPORT bool __CDECL AbiTest_NetworkBitStreamReadQuat(NetworkBitStream* stream, float* wxyz)
{
    GTAQuat rotation;
    const bool result = stream->readGTAQuat(rotation);

    wxyz[0] = rotation.q.w;
    wxyz[1] = rotation.q.x;
    wxyz[2] = rotation.q.y;
    wxyz[3] = rotation.q.z;

    return result;
}
