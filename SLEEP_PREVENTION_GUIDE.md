## Sleep Prevention Implementation

This document explains how the PC sleep prevention feature works in the NuF User Administration application.

### Overview
The application now prevents the Windows system from entering sleep mode while it's running. This is accomplished using the Windows API's `SetThreadExecutionState` function through P/Invoke.

### How It Works

#### SleepPrevention.cs
A helper class that wraps the Windows API calls:

**PreventSleep()** - Called when the application starts
- Tells Windows that the system and display are required
- Flags used:
  - `ES_CONTINUOUS`: Prevents this call from being ignored
  - `ES_SYSTEM_REQUIRED`: System cannot sleep
  - `ES_DISPLAY_REQUIRED`: Display cannot turn off

**AllowSleep()** - Called when the application closes
- Restores normal sleep behavior
- Only uses `ES_CONTINUOUS` flag to reset the state

#### MainForm.cs Integration
- **MainForm_Load**: Calls `SleepPrevention.PreventSleep()` when the form loads
- **MainForm_FormClosing**: Calls `SleepPrevention.AllowSleep()` when the form is closing

### Customization Options

#### Option 1: Prevent Sleep But Allow Display Off
If you want the system to stay awake but allow the display to turn off:
```csharp
SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED)
```

#### Option 2: Allow Display Off But Keep System Awake
If you want to prevent sleep but allow screen saver and display to turn off:
```csharp
SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED)
```

#### Option 3: Make It Conditional
Add a toggle to enable/disable sleep prevention based on user preference:
```csharp
private bool _preventSleep = true; // Set based on application settings

private void MainForm_Load(object? sender, EventArgs e) {
	if (_preventSleep) {
		SleepPrevention.PreventSleep();
	}
}
```

### Testing
To verify the feature is working:
1. Run the application
2. Leave it idle for 10+ minutes (or your configured sleep timeout)
3. With the application running, the system will not sleep
4. Close the application and wait - the system can sleep normally again

### Notes
- This is a thread-level setting; only affects this application
- Works on Windows XP and later
- No additional dependencies required
- The call is safe even if it fails (returns 0 on failure)
