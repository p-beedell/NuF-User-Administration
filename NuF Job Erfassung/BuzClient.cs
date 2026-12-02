using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuF_Job_Erfassung;

internal sealed class ApiRequest {
    [JsonPropertyName("Aktion")]
    public string? Action { get; set; }

    [JsonPropertyName("Gerät")]
    public string? Device { get; set; }

    [JsonPropertyName("TokenId")]
    public string? TokenId { get; set; }

    [JsonPropertyName("Jobs")]
    public List<object>? Jobs { get; set; }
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

    public Task<ApiResult> RequestAccessAsync(string tokenId) =>
        SendAsync(new ApiRequest { Action = "Zugangsanfrage", Device = _device, TokenId = tokenId });

    public Task<ApiResult> EndAccessAsync(string tokenId) =>
        SendAsync(new ApiRequest { Action = "Zugangsbeendigung", Device = _device, TokenId = tokenId });

    public Task<ApiResult> SaveJobsAsync(string tokenId, IEnumerable<object> jobs) =>
        SendAsync(new ApiRequest { Action = "Jobbuchung", Device = _device, TokenId = tokenId, Jobs = jobs.ToList() });

    private async Task<ApiResult> SendAsync(ApiRequest request) {
        try {
            Debug.Print(request.ToString());
            var json = JsonSerializer.Serialize(request, JsonSerializerOptions.Web);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _http.PostAsync(_url, content).ConfigureAwait(true);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(true);
            Debug.Print(response.ToString());
            return new ApiResult(response.StatusCode, body);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) {
            return new ApiResult(HttpStatusCode.ServiceUnavailable, ex.Message);
        }
    }

    public void Dispose() => _http.Dispose();
}
