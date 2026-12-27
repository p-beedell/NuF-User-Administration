# BuZ WPF applications

This is a separate WPF solution; the original WinForms projects remain unchanged. It contains two executables:

- `NuF.UserAdministration.Wpf`: reception/user administration, device permissions and training, token management, payment, exports, RFID check-in/out, and the LAN access/job API.
- `NuF.JobEntry.Wpf`: the machine-side RFID access and work-entry kiosk.

## Build

Open `NuF.UserAdministration.Wpf.sln` in Visual Studio, or run:

```powershell
dotnet build .\NuF.UserAdministration.Wpf.sln
```

Configure the database connection and `ListenerPrefix` in `NuF.UserAdministration.Wpf\App.config`. Configure the API URL, machine name, and activities in `NuF.JobEntry.Wpf\App.config`. Both applications require Windows and the PC/SC RFID reader for token scanning. The administration app also requires SQL Server, the existing BuZ database schema/stored procedures, and the copied device image and Word template assets. Ensure the configured listener address is reachable from the kiosk and is permitted by Windows HTTP URL reservations/firewall rules.
