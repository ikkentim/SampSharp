@echo off
REM Build script for SampSharp component on Windows: x64, or 32-bit with the argument "x86"

pushd "%~dp0"

REM Navigate to root (2 levels up from src/sampsharp-component)
cd /d "..\.."
set "ROOTDIR=%CD%"
set "SRCDIR=%ROOTDIR%\src\sampsharp-component"
set "BUILDDIR=%ROOTDIR%\build\cmake\component"
set "PLATFORM_ARG="
if /i "%~1"=="x86" (
    set "BUILDDIR=%ROOTDIR%\build\cmake\component-x86"
    set "PLATFORM_ARG=-A Win32"
)

popd

echo Building open.mp component...
echo Root: %ROOTDIR%
echo Build: %BUILDDIR%
echo.

if not exist "%BUILDDIR%" mkdir "%BUILDDIR%"

REM Configure, for x64 unless another platform was given
cmake -S "%SRCDIR%" -B "%BUILDDIR%" -T ClangCL %PLATFORM_ARG% -DCMAKE_POLICY_VERSION_MINIMUM=3.5
if errorlevel 1 exit /b 1

REM Build
cmake --build "%BUILDDIR%" --config RelWithDebInfo
if errorlevel 1 exit /b 1

echo.
echo Open.mp component build complete. Output: %BUILDDIR%\artifacts
exit /b 0
