# Building the Windows installer

1. Install the .NET 10 SDK.
2. Install Inno Setup 6.
3. Open PowerShell in the solution directory.
4. Run:

```powershell
.\build-installer.ps1
```

The script publishes a self-contained `win-x64` application and creates:

```text
installer-output\NuF-User-Administration-Setup.exe
```

The installer includes the generated `.exe.config` file, including the configured SQL connection string and listener settings.
