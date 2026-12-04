using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace NuF_User_Administration;

// Pushes the active master token list to every access point that has an ESP32 address
internal sealed class MasterTokenPusher {
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(5) };
    private readonly string _connectionString;

    public MasterTokenPusher(string connectionString) {
        _connectionString = connectionString;
    }

    // Returns one status line per device
    public async Task<List<string>> PushAsync() {
        var tokens = new List<string>();
        var devices = new List<(string Name, string Address)>();

        using (var conn = new SqlConnection(_connectionString)) {
            await conn.OpenAsync();
            using (var cmd = new SqlCommand("SELECT TokenId FROM MasterToken WHERE Aktiv = 1 ORDER BY TokenId", conn))
            using (var reader = await cmd.ExecuteReaderAsync()) {
                while (await reader.ReadAsync()) {
                    tokens.Add(reader.GetString(0));
                }
            }
            using (var cmd = new SqlCommand("SELECT Gerätename, ESP32Adresse FROM Geräte WHERE ESP32Adresse IS NOT NULL AND ESP32Adresse <> ''", conn))
            using (var reader = await cmd.ExecuteReaderAsync()) {
                while (await reader.ReadAsync()) {
                    devices.Add((reader.GetString(0), reader.GetString(1)));
                }
            }
        }

        var results = new List<string>();
        var payload = JsonSerializer.Serialize(new { tokens }, JsonSerializerOptions.Web);
        foreach (var (name, address) in devices) {
            try {
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                using var response = await Http.PostAsync($"http://{address}/api/MasterTokens", content);
                results.Add($"{name}: {(int)response.StatusCode} {response.ReasonPhrase}");
            }
            catch (Exception ex) {
                results.Add($"{name}: {ex.Message}");
            }
        }
        return results;
    }
}
