using NuF_BenutzerAdmin;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace NuF.JobEntry.Wpf;

public partial class MainWindow : Window
{
    private readonly string _url;
    private readonly string _device;
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(300) };
    private RfidProximityReader? _reader;
    private string? _lastReaderStatus;
    private bool _busy;
    private bool _awaitingRemoval;

    public MainWindow()
    {
        InitializeComponent();
        _url = ConfigurationManager.AppSettings["HostUrl"] ?? "http://192.168.178.78:5080/api/parse";
        _device = ConfigurationManager.AppSettings["DeviceName"] ?? "3-D Drucker";
        DeviceTitle.Text = _device;
        _timer.Tick += Timer_Tick;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            _reader = new RfidProximityReader();
            _timer.Start();
            StatusText.Text = "Lege deinen Token auf das Lesegerät, um eine Sitzung zu starten …";
            TokenBox.Focus();
        }
        catch (Exception ex) { StatusText.Text = ex.Message; }
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _timer.Stop();
        _reader?.Dispose();
        _http.Dispose();
    }

    private async void TokenBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var token = TokenBox.Text.Trim();
        TokenBox.Clear();
        if (token.Length > 0) await HandleTokenAsync(token);
    }

    private async void Timer_Tick(object? sender, EventArgs e)
    {
        if (_busy || _reader is null) return;
        if (!_reader.TryReadUid(out var uid, out var status))
        {
            _awaitingRemoval = false;
            if (status is not null && status != _lastReaderStatus) StatusText.Text = status;
            _lastReaderStatus = status;
            return;
        }
        _lastReaderStatus = null;
        if (_awaitingRemoval || uid is null) return;
        _awaitingRemoval = true;
        _busy = true;
        _timer.Stop();
        try { await HandleTokenAsync(uid); }
        finally { _busy = false; _timer.Start(); }
    }

    private async Task HandleTokenAsync(string token)
    {
        _busy = true;
        TokenBox.IsEnabled = false;
        StatusText.Text = "Zugang wird geprüft …";
        try
        {
            var result = await PostAsync(new ApiRequest { Action = "Zugangsanfrage", Device = _device, TokenId = token });
            if (result.StatusCode != HttpStatusCode.OK)
            {
                StatusText.Text = ReadAction(result.Body) ?? result.Body;
                return;
            }
            var (firstName, lastName) = ReadName(result.Body);
            var dialog = new JobWindow(token, firstName, lastName, _device, _http, _url) { Owner = this };
            Hide();
            dialog.ShowDialog();
            Show();
            StatusText.Text = "Bitte entfernen Sie Ihren Token …";
        }
        catch (Exception ex) { StatusText.Text = $"Zugangsanfrage fehlgeschlagen: {ex.Message}"; }
        finally { TokenBox.IsEnabled = true; _busy = false; }
    }

    private async Task<ApiResult> PostAsync(ApiRequest request)
    {
        var json = JsonSerializer.Serialize(request, JsonSerializerOptions.Web);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await _http.PostAsync(_url, content);
        return new ApiResult(response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    private static string? ReadAction(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.TryGetProperty("Aktion", out var action) ? action.GetString() : null;
        }
        catch (JsonException) { return null; }
    }

    private static (string FirstName, string LastName) ReadName(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            var first = root.TryGetProperty("Vorname", out var f) ? f.GetString() : null;
            var last = root.TryGetProperty("Nachname", out var l) ? l.GetString() : null;
            return (first ?? string.Empty, last ?? string.Empty);
        }
        catch (JsonException) { return (string.Empty, string.Empty); }
    }

    private sealed class ApiRequest
    {
        [JsonPropertyName("Aktion")] public string? Action { get; set; }
        [JsonPropertyName("Gerät")] public string? Device { get; set; }
        [JsonPropertyName("TokenId")] public string? TokenId { get; set; }
    }

    internal sealed record ApiResult(HttpStatusCode StatusCode, string Body);
}