using System.Configuration;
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
        _bSave.Click += async (_, _) => await SaveAsync();
        FormClosing += (_, e) => {
            if (DialogResult == DialogResult.None) {
                e.Cancel = true;
            }
        };
        PopulateActivities();
    }

    private void PopulateActivities() {
        var activities = ConfigurationManager.AppSettings["Aktivitäten"]?
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            ?? Array.Empty<string>();

        for (var index = 0; index < activities.Length; index++) {
            var activity = new RadioButton {
                AutoSize = true,
                Text = activities[index],
                Checked = index == 0,
                Margin = new Padding(3)
            };

            _activityPanel.Controls.Add(activity);
        }
    }

    private async Task SaveAsync() {
        _bSave.Enabled = false;
        var activity = _activityPanel.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked)?.Text ?? string.Empty;
        var duration = (int)nudEstimatedDuration.Value;
        var saved = await _client.SaveJobsAsync(_tokenId, activity, duration);
        if (saved.StatusCode != HttpStatusCode.OK) {
            MessageBox.Show($"Die Arbeiten konnten nicht gespeichert werden:\n{saved.Message}",
                "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _bSave.Enabled = true;
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }

}
