#pragma once

// Version of the API between this component and the SampSharp.OpenMp.Core package. Keep in sync with
// StartupContext.SupportedApiVersion.
#define VERSION_API 4

// Minimum version of the open.mp server. The component is built against the SDK in external/sdk; an older server has a
// different vtable layout and lacks functions which the SDK declares. Raise this when updating the SDK submodule, and set
// external/network to the revision which that server release is built with.
#define OPENMP_MIN_VERSION_MAJOR 1
#define OPENMP_MIN_VERSION_MINOR 6
#define OPENMP_MIN_VERSION_PATCH 7

#define VERSION_MAJOR 1
#define VERSION_MINOR 0
#define VERSION_PATCH 0
#define VERSION_PRERELEASE 3