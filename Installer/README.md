# Building the Windows installer

1. Install the .NET 10 SDK.
2. Install Inno Setup 6.
3. Open PowerShell in the solution directory.
4. Run:

```powershell
.\build-installer.ps1
```

The script publishes a self-contained `win-x64` application to `publish\benutzeradmin-win-x64` and creates:

```text
installer-output\NuF_BenutzerAdmin-Setup.exe
```

The installer includes the generated `.exe.config` file, including the configured SQL connection string and listener settings. When updating an existing installation, Inno Setup may reuse its previous installation directory; choose a different directory during setup if needed.
