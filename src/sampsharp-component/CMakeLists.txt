cmake_minimum_required(VERSION 3.19)
project(sampsharp LANGUAGES CXX VERSION 1.0.0)

set(CMAKE_CXX_STANDARD 17)

# The SDK bundles a glm which declares a minimum older than 3.5, which CMake 4 no longer accepts.
set(CMAKE_POLICY_VERSION_MINIMUM 3.5)

# Hide warnings which can only be fixed in the SDK: deprecated CMake minimums, and (with CMake 3.25+) warnings in its headers
if(COMMAND cmake_diagnostic) # CMake 4.4+
    cmake_diagnostic(PUSH)
    cmake_diagnostic(SET CMD_DEPRECATED IGNORE)
else()
    set(CMAKE_WARN_DEPRECATED OFF)
endif()
if(CMAKE_VERSION VERSION_GREATER_EQUAL 3.25)
    set(SDK_SYSTEM SYSTEM)
endif()
add_subdirectory("../../external/sdk" "${CMAKE_BINARY_DIR}/external/sdk" ${SDK_SYSTEM})
if(COMMAND cmake_diagnostic)
    cmake_diagnostic(POP)
else()
    unset(CMAKE_WARN_DEPRECATED)
endif()

# NetworkBitStream. Pinned to the revision which the server release is built with, and linked against the same static
# MSVC runtime as the component.
set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")
add_subdirectory("../../external/network" "${CMAKE_BINARY_DIR}/external/network")
include_directories(SYSTEM "../../external/dotnet")
include_directories(SYSTEM "../../external/sdk/include")

# 32-bit is supported on Windows only: there is no 32-bit x86 .NET runtime for Linux.
if(NOT WIN32)
    set(NETHOST_RUNTIME linux-x64)
elseif(CMAKE_SIZEOF_VOID_P EQUAL 4)
    set(NETHOST_RUNTIME win-x86)
else()
    set(NETHOST_RUNTIME win-x64)
endif()
set(NETHOST_DIR "${CMAKE_CURRENT_SOURCE_DIR}/../../external/dotnet/${NETHOST_RUNTIME}")
link_directories("${NETHOST_DIR}")

# can be specified as arugment cmake -DCOMPONENTS_DIR="path/to/x64/server/components"
if(DEFINED COMPONENTS_DIR AND NOT COMPONENTS_DIR STREQUAL "")
    set(OUTDIR "${COMPONENTS_DIR}")
else()
    set(OUTDIR "${CMAKE_BINARY_DIR}/artifacts")
endif()

set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY "${OUTDIR}")
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY "${OUTDIR}")
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY "${OUTDIR}")

set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY_DEBUG "${OUTDIR}")
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY_DEBUG "${OUTDIR}")
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_DEBUG "${OUTDIR}")

set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY_RELEASE "${OUTDIR}")
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY_RELEASE "${OUTDIR}")
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELEASE "${OUTDIR}")

set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY_RELWITHDEBINFO "${OUTDIR}")
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY_RELWITHDEBINFO "${OUTDIR}")
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY_RELWITHDEBINFO "${OUTDIR}")

if(WIN32)
    set(LIBNETHOST "${NETHOST_DIR}/libnethost.lib")
else()
    set(LIBNETHOST "${NETHOST_DIR}/libnethost.a")
endif()

if(MSVC)
   set(CXX_STANDARD "/std:c++latest")
   set(CMAKE_CXX_FLAGS "${CMAKE_CXX_FLAGS} ${CXX_STANDARD} /Zc:preprocessor")
endif()

file(GLOB_RECURSE component_source_list CONFIGURE_DEPENDS "${CMAKE_CURRENT_SOURCE_DIR}/*.cpp" "${CMAKE_CURRENT_SOURCE_DIR}/*.hpp")

add_library(SampSharp SHARED ${component_source_list})

set_target_properties(SampSharp PROPERTIES OUTPUT_NAME "SampSharp" PREFIX "")
set_property(TARGET SampSharp PROPERTY MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")

target_compile_definitions(SampSharp PUBLIC
	WIN32_LEAN_AND_MEAN
	VC_EXTRALEAN
	NOGDI
    NETHOST_USE_AS_STATIC
)

if(WIN32)
target_link_libraries(SampSharp PRIVATE
    OMP-SDK
    OMP-Network
    $<$<CONFIG:Debug>:nethost>
    $<$<CONFIG:Release>:${LIBNETHOST}>
    $<$<CONFIG:RelWithDebInfo>:${LIBNETHOST}>
    $<$<CONFIG:MinSizeRel>:${LIBNETHOST}>
)
else()
    if(CMAKE_BUILD_TYPE STREQUAL "Debug")
        target_link_libraries(SampSharp PRIVATE OMP-SDK OMP-Network nethost)
    else()
        target_link_libraries(SampSharp PRIVATE OMP-SDK OMP-Network ${LIBNETHOST})
    endif() 
endif()

# Adds exports which let test/SampSharp.OpenMp.Core.AbiTests invoke event handlers without a server.
option(SAMPSHARP_ABI_TESTS "Include the test-only ABI exports" OFF)

if(SAMPSHARP_ABI_TESTS)
    target_compile_definitions(SampSharp PRIVATE SAMPSHARP_ABI_TESTS)
endif()
