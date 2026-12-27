using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NuF.JobEntry.Wpf;

public partial class JobWindow : Window
{
    private readonly string _token;
    private readonly string _device;
    private readonly HttpClient _http;
    private readonly string _url;
    private bool _saving;

    public JobWindow(string token, string firstName, string lastName, string device, HttpClient http, string url)
    {
        InitializeComponent();
        _token = token;
        _device = device;
        _http = http;
        _url = url;
        UserText.Text = $"Benutzer: {firstName} {lastName}".Trim();
        DeviceText.Text = $"Gerät: {device}";
        var activities = ConfigurationManager.AppSettings["Aktivitäten"]?
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];
        ActivitiesPanel.ItemsSource = activities;
        if (activities.Length > 0)
        {
            ActivitiesPanel.Loaded += (_, _) =>
            {
                if (FindFirstRadioButton(ActivitiesPanel) is { } first) first.IsChecked = true;
            };
        }
        else
        {
            StatusText.Text = "In der Konfiguration sind keine Aktivitäten hinterlegt.";
            StatusText.Foreground = Brushes.Firebrick;
        }
    }

    private static RadioButton? FindFirstRadioButton(DependencyObject parent)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            var child = VisualTreeHelper.GetChild(parent, index);
            if (child is RadioButton radio) return radio;
            if (FindFirstRadioButton(child) is { } nested) return nested;
        }
        return null;
    }

    private void DurationSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (DurationText is not null) DurationText.Text = $"{(int)DurationSlider.Value} Minuten";
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (_saving) return;
        var activity = FindFirstRadioButton(ActivitiesPanel)?.Content?.ToString();
        if (string.IsNullOrWhiteSpace(activity))
        {
            MessageBox.Show("Bitte wählen Sie eine Aktivität aus.", "Aktivität erforderlich", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _saving = true;
        StatusText.Text = "Arbeit wird gespeichert …";
        try
        {
            var payload = JsonSerializer.Serialize(new JobRequest
            {
                Action = "Jobbuchung", TokenId = _token, Device = _device,
                Activity = activity, Minutes = (int)DurationSlider.Value
            }, JsonSerializerOptions.Web);
            using var content = new StringContent(payload, Encoding.UTF8, "application/json");
            using var response = await _http.PostAsync(_url, content);
            var body = await response.Content.ReadAsStringAsync();
            if (response.StatusCode != HttpStatusCode.OK)
            {
                StatusText.Text = ReadError(body);
                StatusText.Foreground = Brushes.Firebrick;
                _saving = false;
                return;
            }
            DialogResult = true;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Die Arbeit konnte nicht gespeichert werden: {ex.Message}";
            StatusText.Foreground = Brushes.Firebrick;
            _saving = false;
        }
    }

    private static string ReadError(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.TryGetProperty("error", out var error)) return error.GetString() ?? body;
            if (root.TryGetProperty("Aktion", out var action)) return action.GetString() ?? body;
        }
        catch (JsonException) { }
        return body;
    }

    private sealed class JobRequest
    {
        [JsonPropertyName("Aktion")] public string? Action { get; set; }
        [JsonPropertyName("TokenId")] public string? TokenId { get; set; }
        [JsonPropertyName("Gerät")] public string? Device { get; set; }
        [JsonPropertyName("Aktivität")] public string? Activity { get; set; }
        [JsonPropertyName("Minuten")] public int Minutes { get; set; }
    }
}
