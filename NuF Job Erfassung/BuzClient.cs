using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuF_Job_Erfassung;

internal sealed class AccessRequest {
    [JsonPropertyName("Aktion")]
    public string? Action { get; set; }

    [JsonPropertyName("Gerät")]
    public string? Device { get; set; }

    [JsonPropertyName("TokenId")]
    public string? TokenId { get; set; }
}

internal sealed class JobBookingRequest {
    [JsonPropertyName("Aktion")]
    public string? Action { get; set; }

    [JsonPropertyName("TokenId")]
    public string? TokenId { get; set; }

    [JsonPropertyName("Gerät")]
    public string? Device { get; set; }

    [JsonPropertyName("Activity")]
    public string? Activity { get; set; }

    [JsonPropertyName("Duration")]
    public int? Duration { get; set; }
}

    internal sealed record ApiResult(HttpStatusCode StatusCode, string Message);

internal sealed class BuzClient : IDisposable {
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };
    private readonly string _url;
    private readonly string _device;

    public BuzClient(string url, string device) {
        _url = url;
        _device = device;
    }

    public async Task<ApiResult> RequestAccessAsync(string tokenId) {
        AccessRequest accessRequest = new AccessRequest { Action = "Zugangsanfrage", Device = _device, TokenId = tokenId };
        try {
            var json = JsonSerializer.Serialize(accessRequest, JsonSerializerOptions.Web);
            Debug.Print(json);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _http.PostAsync(_url, content).ConfigureAwait(true);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(true);
            Debug.Print(body);
            return new ApiResult(response.StatusCode, body);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) {
            return new ApiResult(HttpStatusCode.ServiceUnavailable, ex.Message);
        }
    }

    public async Task<ApiResult> SaveJobsAsync(string tokenId, string activity, int duration) {
        JobBookingRequest jobBooking = new JobBookingRequest { Action = "Jobbuchung", Device = _device, TokenId = tokenId, Activity = activity, Duration = duration };
        try {
            var json = JsonSerializer.Serialize(jobBooking, JsonSerializerOptions.Web);
            Debug.Print(json);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _http.PostAsync(_url, content).ConfigureAwait(true);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(true);
            Debug.Print(body);
            return new ApiResult(response.StatusCode, body);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) {
            return new ApiResult(HttpStatusCode.ServiceUnavailable, ex.Message);
        }
    }


    public void Dispose() => _http.Dispose();
}
