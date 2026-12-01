using System.Configuration;
using System.Net;
using System.Text.Json;

namespace NuF_Job_Erfassung;

internal sealed class TokenForm : Form {
    private readonly TextBox _tbToken = new();
    private readonly Label _lbStatus = new();
    private readonly BuzClient _client;

    public TokenForm() {
        _client = new BuzClient(
            ConfigurationManager.AppSettings["ApiUrl"] ?? "http://192.168.178.84:5080/api/parse",
            ConfigurationManager.AppSettings["DeviceName"] ?? "3-D Drucker");

        Text = "Token-Anmeldung";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(420, 160);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        _lbStatus.Text = "Bitte Token auflegen...";
        _lbStatus.Font = new Font(Font.FontFamily, 12f);
        _lbStatus.SetBounds(20, 20, 380, 40);

        _tbToken.SetBounds(20, 70, 380, 30);
        _tbToken.KeyDown += TbToken_KeyDown;

        Controls.Add(_lbStatus);
        Controls.Add(_tbToken);
        Shown += (_, _) => _tbToken.Focus();
        FormClosed += (_, _) => _client.Dispose();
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
            _tbToken.Focus();
            _lbStatus.Text = "Bitte Token auflegen...";
        }
        else {
            _lbStatus.Text = $"Zugang verweigert ({(int)result.StatusCode})";
            _tbToken.Focus();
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
