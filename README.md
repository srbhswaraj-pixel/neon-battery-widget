# Neon Battery Widget

A small Windows desktop battery widget with a transparent background, large cyan neon text, drag-to-move, and a resize handle. It stays off the taskbar and updates battery status every 30 seconds to avoid frequent polling.

The widget is not set to stay on top of other apps. Right-click it to exit. Drag the lower-right corner to resize it.

## Download

Download `NeonBatteryWidget-v1.0.1.exe` or `NeonBatteryWidget-Windows-x64-v1.0.1.zip` from the [Releases page](https://github.com/srbhswaraj-pixel/neon-battery-widget/releases/latest). The executable is self-contained and can be run directly. If using the ZIP, extract it first and run the EXE.

## Build the Windows installer

On Windows, install the .NET 10 SDK and Inno Setup 6, then run:

```powershell
dotnet publish NeonBatteryWidget.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:IncludeAllContentForSelfExtract=true -o publish
& "$env:ProgramFiles(x86)\Inno Setup 6\ISCC.exe" installer\NeonBatteryWidget.iss
```

The installable and uninstallable `dist\NeonBatteryWidget-Setup.exe` is created by Inno Setup. The GitHub Actions workflow performs the same build and publishes the installer as an artifact.

The installer currently targets 64-bit Windows. The app uses the built-in Windows battery status API and has no external runtime or package dependencies.
