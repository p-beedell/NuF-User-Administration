using System.Configuration;
using System.Net;
using System.Text.Json;
using NuF_User_Administration;

namespace NuF_Job_Erfassung;

internal sealed partial class TokenForm : Form {
    private readonly BuzClient _client;
    private readonly bool _useInternalReader;
    private RfidProximityReader? _rfidReader;
    private System.Windows.Forms.Timer? _pollTimer;
    private string? _lastReaderStatus;
    private bool _busy;
    private bool _awaitingCardRemoval;

    public TokenForm() {
        InitializeComponent();
        _client = new BuzClient(
            ConfigurationManager.AppSettings["HostUrl"] ?? "http://192.168.178.78:5080/api/parse", // default is the NuF reception PC
            ConfigurationManager.AppSettings["DeviceName"] ?? "3-D Drucker");
        _useInternalReader = string.Equals(ConfigurationManager.AppSettings["TokenReaderMode"], "Internal", StringComparison.OrdinalIgnoreCase);

        _tbToken.KeyDown += TbToken_KeyDown;
        _tbToken.Visible = !_useInternalReader;

        Shown += (_, _) => {
            if (!_useInternalReader) {
                _tbToken.Focus();
            }
        };
        FormClosed += (_, _) => {
            _pollTimer?.Dispose();
            _rfidReader?.Dispose();
            _client.Dispose();
        };

        if (_useInternalReader) {
            try {
                _rfidReader = new RfidProximityReader();
            }
            catch (InvalidOperationException ex) {
                _lbStatus.Text = ex.Message;
                return;
            }
            _pollTimer = new System.Windows.Forms.Timer { Interval = 300 };
            _pollTimer.Tick += PollTimer_Tick;
            _pollTimer.Start();
        }
    }

    private async void TbToken_KeyDown(object? sender, KeyEventArgs e) {
        if (e.KeyCode != Keys.Enter) {
            return;
        }
        e.SuppressKeyPress = true;
        var tokenId = _tbToken.Text.Trim();
        _tbToken.Clear();
        if (tokenId.Length == 0) {
            return;
        }
        await HandleTokenAsync(tokenId);
    }

    private async void PollTimer_Tick(object? sender, EventArgs e) {
        if (_busy || _rfidReader is null) {
            return;
        }
        if (!_rfidReader.TryReadUid(out string? uid, out string? status)) {
            _awaitingCardRemoval = false;
            if (status is not null && status != _lastReaderStatus) {
                _lbStatus.Text = status;
            }
            _lastReaderStatus = status;
            return;
        }
        _lastReaderStatus = null;
        if (_awaitingCardRemoval || uid is null) {
            return;
        }
        _awaitingCardRemoval = true;
        _busy = true;
        try {
            _pollTimer?.Stop();
            await HandleTokenAsync(uid);
        }
        finally {
            _pollTimer?.Start();
            _busy = false;
        }
    }

    private async Task HandleTokenAsync(string tokenId) {
        _tbToken.Enabled = false;
        _lbStatus.Text = "Zugang wird geprüft...";
        var result = await _client.RequestAccessAsync(tokenId);
        _tbToken.Enabled = true;

        if (result.StatusCode == HttpStatusCode.OK) {
            var (firstName, lastName) = ReadName(result.Message);
            _lbStatus.Text = $"Zugang gestattet: {firstName} {lastName}";
            using var jobForm = new JobForm(_client, tokenId, $"{firstName} {lastName}".Trim());
            Hide();
            jobForm.ShowDialog(this);
            Show();
            if (!_useInternalReader) {
                _tbToken.Focus();
            }
            _lbStatus.Text = "Bitte entfernen Sie Ihren Token....";
        }
        else {
            _lbStatus.Text = $"Zugang verweigert ({(int)result.StatusCode})";
            if (!_useInternalReader) {
                _tbToken.Focus();
            }
        }
    }

    private static (string firstName, string lastName) ReadName(string body) {
        try {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            var first = root.TryGetProperty("Vorname", out var v) ? v.GetString() : null;
            var last = root.TryGetProperty("Nachname", out var n) ? n.GetString() : null;
            return (first ?? string.Empty, last ?? string.Empty);
        }
        catch (JsonException) {
            return (string.Empty, string.Empty);
        }
    }
}
