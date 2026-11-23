using System.Diagnostics;
using System.Runtime.InteropServices;

namespace NuF_User_Administration {
	internal sealed class RfidProximityReader : IDisposable {
		private const uint ScardSucceed = 0x00000000;
		private const uint ScardShareShared = 0x00000002;
		private const uint ScardProtocolT0 = 0x00000001;
		private const uint ScardProtocolT1 = 0x00000002;
		private const uint ScardLeNoDevice = 0x8010001D;
		private const uint ScardENoReadersAvailable = 0x8010002E;
		private const uint ScardStatePresent = 0x00000004;
		private IntPtr _context;
		private IntPtr _card;
		private string? _activeUid;
		private bool _disposed;

		/// <summary>
		/// Initializes a new instance of the <c>RfidProximityReader</c> class and establishes a PC/SC resource manager
		/// context.Use the builtin NFC reader in Windows 10/11, which may need to be replaced with an external reader
		/// </summary>
		/// <remarks>Uses the Windows built-in PC/SC NFC stack; depending on hardware support, an external reader may
		/// be required.</remarks>
		/// <exception cref="InvalidOperationException">Thrown when the PC/SC context cannot be established.</exception>
		public RfidProximityReader() {
			uint result = SCardEstablishContext(2, IntPtr.Zero, IntPtr.Zero, out _context);
			if (result != ScardSucceed) {
				throw new InvalidOperationException($"PC/SC-Kontext konnte nicht erstellt werden (0x{result:X8}).");
			}
		}

		public bool TryReadUid(out string? uid, out string? status) {
			uid = null;
			status = null;
			if (_disposed) {
				status = "RFID-Leser wurde geschlossen";
				return false;
			}
			if (_card != IntPtr.Zero) {
				if (IsCardPresent()) {
					uid = _activeUid;
					return true;
				}
				DisconnectCard();
			}
			uint result = ListReaders(out string[] readers);
			if (result == ScardENoReadersAvailable || readers.Length == 0) {
				status = "Kein RFID-Leser gefunden";
				return false;
			}
			if (result != ScardSucceed) {
				status = $"RFID-Leser konnte nicht gelesen werden (0x{result:X8})";
				return false;
			}
			foreach (string reader in readers) {
				result = SCardConnect(_context, reader, ScardShareShared, ScardProtocolT0 | ScardProtocolT1,
					out IntPtr card, out uint protocol);
				if (result != ScardSucceed) {
					continue;
				}
				string? cardUid = ReadCardUid(card, protocol);
				if (cardUid is null) {
					SCardDisconnect(card, 0);
					continue;
				}
				_card = card;
				_activeUid = cardUid;
				uid = cardUid;
				return true;
			}
			status = "Kein RFID-Chip erkannt";
			return false;
		}

		private bool IsCardPresent() {
			char[] readerNames = new char[256];
			uint readerNamesLength = (uint)readerNames.Length;
			byte[] atr = new byte[36];
			uint atrLength = (uint)atr.Length;

			uint result = SCardStatus(_card, readerNames, ref readerNamesLength, out uint state, out _, atr, ref atrLength);
			//Debug.WriteLine($"[RFID] SCardStatus result=0x{result:X8} state=0x{state:X8}");
			return result == ScardSucceed && (state & ScardStatePresent) != 0;
		}

		private static string? ReadCardUid(IntPtr card, uint protocol) {
			byte[] command = { 0xFF, 0xCA, 0x00, 0x00, 0x00 };
			byte[] response = new byte[258];
			uint responseLength = (uint)response.Length;
			var request = new ScardIoRequest {
				Protocol = protocol,
				PciLength = (uint)Marshal.SizeOf<ScardIoRequest>()
			};
			uint result = SCardTransmit(card, ref request, command, (uint)command.Length,
				IntPtr.Zero, response, ref responseLength);
			if (result == ScardSucceed && responseLength >= 3 &&
				response[responseLength - 2] == 0x90 && response[responseLength - 1] == 0x00) {
				return Convert.ToHexString(response, 0, (int)responseLength - 2);
			}
			return null;
		}

		private void DisconnectCard() {
			if (_card != IntPtr.Zero) {
				SCardDisconnect(_card, 0);
				_card = IntPtr.Zero;
			}
			_activeUid = null;
		}

		private uint ListReaders(out string[] readers) {
			readers = Array.Empty<string>();
			uint length = 0;
			uint result = SCardListReaders(_context, null, null, ref length);
			if (result != ScardSucceed) {
				return result;
			}
			byte[] buffer = new byte[length * 2];
			result = SCardListReaders(_context, null, buffer, ref length);
			if (result != ScardSucceed) {
				return result;
			}
			string value = System.Text.Encoding.Unicode.GetString(buffer);
			readers = value.Split('\0', StringSplitOptions.RemoveEmptyEntries);
			return ScardSucceed;
		}

		public void Dispose() {
			if (!_disposed) {
				DisconnectCard();
				if (_context != IntPtr.Zero) {
					SCardReleaseContext(_context);
					_context = IntPtr.Zero;
				}
				_disposed = true;
			}
			GC.SuppressFinalize(this);
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct ScardIoRequest {
			public uint Protocol;
			public uint PciLength;
		}

		[DllImport("winscard.dll", CharSet = CharSet.Unicode)]
		private static extern uint SCardEstablishContext(uint scope, IntPtr reserved1, IntPtr reserved2, out IntPtr context);

		[DllImport("winscard.dll", CharSet = CharSet.Unicode)]
		private static extern uint SCardListReaders(IntPtr context, string? groups, byte[]? readers, ref uint readersLength);

		[DllImport("winscard.dll", CharSet = CharSet.Unicode)]
		private static extern uint SCardConnect(IntPtr context, string reader, uint shareMode, uint preferredProtocols,
			out IntPtr card, out uint activeProtocol);

		[DllImport("winscard.dll")]
		private static extern uint SCardTransmit(IntPtr card, ref ScardIoRequest sendPci, byte[] sendBuffer,
			uint sendLength, IntPtr receivePci, byte[] receiveBuffer, ref uint receiveLength);

		[DllImport("winscard.dll")]
		private static extern uint SCardDisconnect(IntPtr card, uint disposition);

		[DllImport("winscard.dll", CharSet = CharSet.Unicode)]
		private static extern uint SCardStatus(IntPtr card, char[]? readerNames, ref uint readerNamesLength,
			out uint state, out uint protocol, byte[]? atr, ref uint atrLength);

		[DllImport("winscard.dll")]
		private static extern uint SCardReleaseContext(IntPtr context);
	}
}
