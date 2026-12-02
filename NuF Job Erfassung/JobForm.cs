using System.Globalization;
using System.Net;

namespace NuF_Job_Erfassung;

internal sealed partial class JobForm : Form {
    private readonly BuzClient _client;
    private readonly string _tokenId;

    public JobForm(BuzClient client, string tokenId, string userName) {
        _client = client;
        _tokenId = tokenId;
        InitializeComponent();

        _lbUser.Text = $"Benutzer: {userName}";
        _grid.CellValueChanged += (_, _) => UpdateTotal();
        _grid.UserDeletedRow += (_, _) => UpdateTotal();
        _bSave.Click += async (_, _) => await SaveAsync();
        _bCancel.Click += async (_, _) => await CancelAsync();
        FormClosing += (_, e) => {
            if (DialogResult == DialogResult.None) {
                e.Cancel = true;
            }
        };
        UpdateTotal();
    }

    private void UpdateTotal() {
        decimal total = 0;
        foreach (DataGridViewRow row in _grid.Rows) {
            if (row.IsNewRow) {
                continue;
            }
            var minutes = ParseDecimal(row.Cells["Minutes"].Value);
            var rate = ParseDecimal(row.Cells["Rate"].Value);
            var rowCost = minutes * rate;
            row.Cells["Cost"].Value = rowCost.ToString("N2", CultureInfo.CurrentCulture);
            total += rowCost;
        }
        _lbTotal.Text = $"Gesamtkosten: {total.ToString("N2", CultureInfo.CurrentCulture)} €";
    }

    private static decimal ParseDecimal(object? value) {
        var text = value?.ToString();
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var result) ? result : 0m;
    }

    private async Task SaveAsync() {
        var jobs = new List<object>();
        foreach (DataGridViewRow row in _grid.Rows) {
            if (row.IsNewRow) {
                continue;
            }
            var description = row.Cells["Description"].Value?.ToString()?.Trim() ?? string.Empty;
            var minutes = ParseDecimal(row.Cells["Minutes"].Value);
            var rate = ParseDecimal(row.Cells["Rate"].Value);
            if (description.Length == 0 || minutes <= 0 || rate < 0) {
                MessageBox.Show("Bitte für jede Arbeit eine Beschreibung, eine positive Dauer und einen gültigen Preis eingeben.",
                    "Eingabe prüfen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            jobs.Add(new { description, minutes, rate, cost = minutes * rate });
        }

        _bSave.Enabled = false;
        _bCancel.Enabled = false;
        var saved = await _client.SaveJobsAsync(_tokenId, jobs);
        if (saved.StatusCode != HttpStatusCode.OK) {
            MessageBox.Show($"Die Arbeiten konnten nicht gespeichert werden:\n{saved.Message}",
                "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _bSave.Enabled = true;
            _bCancel.Enabled = true;
            return;
        }
        await _client.EndAccessAsync(_tokenId);
        DialogResult = DialogResult.OK;
        Close();
    }

    private async Task CancelAsync() {
        _bSave.Enabled = false;
        _bCancel.Enabled = false;
        await _client.EndAccessAsync(_tokenId);
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
