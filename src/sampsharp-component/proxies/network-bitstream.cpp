#include <sdk.hpp>
#include <bitstream.hpp>
#include <Encoding/str_compress.hpp>
#include <cstring>
#include <string>
#include <vector>

#include "../proxy-api.hpp"

// NetworkBitStream is not part of the SDK. It comes from external/network, which is compiled into the component.

PROXY(NetworkBitStream, void, reset);
PROXY(NetworkBitStream, void, resetReadPointer);
PROXY(NetworkBitStream, void, resetWritePointer);
PROXY(NetworkBitStream, int, GetNumberOfBitsUsed);
PROXY(NetworkBitStream, int, GetReadOffset);
PROXY(NetworkBitStream, void, SetReadOffset, int);
PROXY(NetworkBitStream, void, SetWriteOffset, int);
PROXY(NetworkBitStream, int, GetNumberOfUnreadBits);
PROXY(NetworkBitStream, unsigned char*, GetData);
PROXY(NetworkBitStream, bool, ReadBits, unsigned char*, int, bool);
PROXY(NetworkBitStream, void, WriteBits, const unsigned char*, int, bool);

extern "C" SDK_EXPORT NetworkBitStream* __CDECL NetworkBitStream_create()
{
    return new NetworkBitStream();
}
ABI_SIGNATURE(NetworkBitStream_create)

extern "C" SDK_EXPORT void __CDECL NetworkBitStream_delete(NetworkBitStream* subject)
{
    delete subject;
}
ABI_SIGNATURE(NetworkBitStream_delete)

// Returns false, without writing anything, if the string is too long for its compressed form.
extern "C" SDK_EXPORT bool __CDECL NetworkBitStream_writeCompressedString(NetworkBitStream* subject, StringView value)
{
    if (!subject)
    {
        return false;
    }

    // The encoder expects a null terminated string.
    const std::string input(value.data(), value.length());

    // The length in bits is stored in 16 bits without a check, so decode the result to see whether it survived.
    NetworkBitStream encoded;
    stringCompressor->EncodeString(input.c_str(), static_cast<int>(input.length()) + 1, &encoded);

    std::vector<char> decoded(input.length() + 1);
    if (!stringCompressor->DecodeString(decoded.data(), static_cast<int>(decoded.size()), &encoded) ||
        std::strcmp(decoded.data(), input.c_str()) != 0)
    {
        return false;
    }

    encoded.resetReadPointer();
    subject->WriteBits(encoded.GetData(), encoded.GetNumberOfBitsUsed(), false);
    return true;
}
ABI_SIGNATURE(NetworkBitStream_writeCompressedString)

// Writes a null terminated string to the buffer, truncated to fit its size.
extern "C" SDK_EXPORT bool __CDECL NetworkBitStream_readCompressedString(NetworkBitStream* subject, char* buffer,
                                                                         int size)
{
    if (!subject || !buffer || size <= 0)
    {
        return false;
    }

    return stringCompressor->DecodeString(buffer, size, subject);
}
ABI_SIGNATURE(NetworkBitStream_readCompressedString)

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/network-bitstream.inl"
#endif
