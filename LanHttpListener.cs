using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NuF_User_Administration;

// Represents an API request with action, device, token ID properties and (optionally) activity and minutes properties
internal sealed class ApiRequest {
    [JsonPropertyName("Aktion")]
    public string? Action { get; set; }

    [JsonPropertyName("Gerät")]
    public string? Device { get; set; }

    [JsonPropertyName("TokenId")]
    public string? TokenId { get; set; }

    [JsonPropertyName("Aktivität")]
    public string? Activity { get; set; }

    [JsonPropertyName("Minuten")]
    public decimal Minutes { get; set; }
}

// Represents an API response with a status code and a body
internal sealed record ApiResponse(
    HttpStatusCode StatusCode,
    object Body);

// LanHttpListener class that listens for HTTP requests on a specified prefix and handles them using a provided request handler
internal sealed class LanHttpListener : IDisposable {
    private const int MaxRequestBytes = 1024 * 1024;
    private static readonly TimeSpan RequestReadTimeout = TimeSpan.FromSeconds(10);
    private readonly HttpListener _listener = new();
    private readonly CancellationTokenSource _stop = new();
    private Task? _listenTask;

    private readonly Func<ApiRequest, Task<ApiResponse>> _requestHandler;

    // Constructor for the LanHttpListener class, initializes the listener with a request handler and an optional prefix
    public LanHttpListener(Func<ApiRequest, Task<ApiResponse>> requestHandler, string prefix = "http://127.0.0.1:5080/") { // default prefix for local testing
        _requestHandler = requestHandler ?? throw new ArgumentNullException(nameof(requestHandler)); // Validate the requestHandler parameter
        if (!Uri.TryCreate(prefix, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttp || !prefix.EndsWith('/')) {
            throw new ArgumentException("The listener prefix must be an HTTP URL ending with '/'.", nameof(prefix));
        }
        _listener.Prefixes.Add(prefix);
    }

    // Start the listener and begin processing incoming requests
    public void Start() {
        if (_listenTask is not null) {
            throw new InvalidOperationException("The listener has already been started.");
        }
        _listener.Start();
        _listenTask = ListenAsync();
        _listenTask.ContinueWith(t => System.Diagnostics.Debug.WriteLine($"LanHttpListener stopped unexpectedly: {t.Exception}"), TaskContinuationOptions.OnlyOnFaulted);
    }

    // Stop the listener and wait for the listening task to complete
    private async Task ListenAsync() {
        try {
            while (!_stop.IsCancellationRequested) {
                HttpListenerContext context;
                try {
                    context = await _listener.GetContextAsync().ConfigureAwait(false);
                }
                catch (HttpListenerException) when (_stop.IsCancellationRequested) {
                    break;
                }
                catch (ObjectDisposedException) when (_stop.IsCancellationRequested) {
                    break;
                }
                _ = HandleRequestAsync(context);
            }
        }
        catch (Exception) when (_stop.IsCancellationRequested) {
            // Shutdown is expected to interrupt GetContextAsync.
        }
    }

    // Handle an incoming HTTP request
    private async Task HandleRequestAsync(HttpListenerContext context) {
        try {
            if (context.Request.HttpMethod != "POST" || context.Request.Url?.AbsolutePath != "/api/parse") {
                await WriteJsonAsync(context.Response, HttpStatusCode.NotFound,
                    new { error = "Use POST /api/parse." });
                return;
            }
            if (context.Request.ContentType?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) != true) {
                await WriteJsonAsync(context.Response, HttpStatusCode.UnsupportedMediaType,
                    new { error = "Content-Type must be application/json." });
                return;
            }
            if (context.Request.ContentLength64 < 0 || context.Request.ContentLength64 > MaxRequestBytes) {
                await WriteJsonAsync(context.Response, HttpStatusCode.RequestEntityTooLarge,
                    new { error = "Request body must be between 0 and 1048576 bytes." });
                return;
            }
            using var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
            using var requestTimeout = new CancellationTokenSource(RequestReadTimeout);
            var json = await reader
                .ReadToEndAsync(requestTimeout.Token)
                .ConfigureAwait(false);
            if (Encoding.UTF8.GetByteCount(json) > MaxRequestBytes) {
                await WriteJsonAsync(context.Response, HttpStatusCode.RequestEntityTooLarge,
                    new { error = "Request body exceeds the 1 MiB limit." });
                return;
            }
            var request = JsonSerializer.Deserialize<ApiRequest>(json);
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var result = await _requestHandler(request!).ConfigureAwait(false);
            System.Diagnostics.Debug.WriteLine($"API {request!.Action} for {request.Device} finished in {stopwatch.ElapsedMilliseconds} ms with {(int)result.StatusCode}");
            await WriteJsonAsync(
                context.Response,
                result.StatusCode,
                result.Body);
        }
        catch (JsonException) {
            await WriteJsonAsync(context.Response, HttpStatusCode.BadRequest,
                new { error = "The request body is not valid JSON." });
        }
        catch (OperationCanceledException) {
            await WriteJsonAsync(context.Response, HttpStatusCode.RequestTimeout,
                new { error = "The request body was not completed within 10 seconds." });
        }
        catch (Exception ex) {
            System.Diagnostics.Debug.WriteLine($"LanHttpListener request failed: {ex}");
            await WriteJsonAsync(context.Response, HttpStatusCode.InternalServerError,
                new { error = "The request could not be processed." });
        }
        finally {
            context.Response.Close();
        }
    }

    // Helper method to write a JSON response
    private static async Task WriteJsonAsync(HttpListenerResponse response, HttpStatusCode statusCode, object value) {
        var payload = JsonSerializer.SerializeToUtf8Bytes(value);
        response.StatusCode = (int)statusCode;
        response.ContentType = "application/json; charset=utf-8";
        response.ContentLength64 = payload.Length;
        await response.OutputStream.WriteAsync(payload).ConfigureAwait(false);
    }

    // Dispose method to clean up resources
    public void Dispose() {
        if (_stop.IsCancellationRequested) {
            return;
        }
        _stop.Cancel();
        _listener.Close();
        _listenTask?.GetAwaiter().GetResult();
        _stop.Dispose();
    }
}
