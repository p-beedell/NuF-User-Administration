using System.Runtime.InteropServices;

namespace NuF_User_Administration
{
	/// <summary>
	/// Helper class to prevent the PC from entering sleep mode while the application is running.
	/// </summary>
	internal static class SleepPrevention
	{
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern uint SetThreadExecutionState(uint esFlags);

		// Execution state flags
		private const uint ES_CONTINUOUS = 0x80000000;
		private const uint ES_SYSTEM_REQUIRED = 0x00000001;
		private const uint ES_DISPLAY_REQUIRED = 0x00000002;

		/// <summary>
		/// Prevents the system and display from sleeping.
		/// Call this when your application starts processing important work.
		/// </summary>
		public static void PreventSleep()
		{
			if (SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED) == 0)
			{
				// Log the error if needed
				//Debug.WriteLine("Failed to prevent system sleep");
			}
		}

		/// <summary>
		/// Allows the system to return to normal sleep behavior.
		/// Call this when your processing is complete or the application is closing.
		/// </summary>
		public static void AllowSleep()
		{
			if (SetThreadExecutionState(ES_CONTINUOUS) == 0)
			{
				// Log the error if needed
				//Debug.WriteLine("Failed to restore normal sleep behavior");
			}
		}
	}
}
