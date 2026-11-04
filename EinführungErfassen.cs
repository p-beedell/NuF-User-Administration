using Microsoft.Data.SqlClient;
using System.Data;

namespace NuF_User_Administration {
	public partial class EinführungErfassen : Form {
		private readonly string _connectionString;

		// Constructor for the EinführungErfassen form, initializes the form with the provided connection string, user first name, last name, and device name
		public EinführungErfassen(string connectionString, string userFirstName, string userLastName, string device) {
			InitializeComponent();

			_connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
			tbFirstName.Text = userFirstName ?? throw new ArgumentNullException(nameof(userFirstName));
			tbLastName.Text = userLastName ?? throw new ArgumentNullException(nameof(userLastName));
			tbDevice.Text = device ?? throw new ArgumentNullException(nameof(device));
		}

		// Event handler for the "Trainer" text box text changed event, enables or disables the "Submit" button based on whether the trainer field is empty
		private void tbTrainer_TextChanged(object sender, EventArgs e) {
			if (string.IsNullOrWhiteSpace(tbTrainer.Text)) {
				bSubmit.Enabled = false;
			}
			else {
				bSubmit.Enabled = true;
			}
		}

		// Event handler for the "Submit" button click event, inserts the training record into the database
		private void bSubmit_Click(object sender, EventArgs e) {
			try {
				var sql = "INSERT INTO Geräteschulung (Vorname, Nachname, Gerätename, Schulungsdatum, Ausbilder) " +
					"VALUES (@Vorname, @Nachname, @GeräteName, @Schulungsdatum, @Ausbilder)";
				using var conn = new SqlConnection(_connectionString);
				conn.Open();
				using var cmd = new SqlCommand(sql, conn);
				cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 100) { Value = tbFirstName.Text.Trim() });
				cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 100) { Value = tbLastName.Text.Trim() });
				cmd.Parameters.Add(new SqlParameter("@GeräteName", SqlDbType.NVarChar, 100) { Value = tbDevice.Text.Trim() });
				cmd.Parameters.Add(new SqlParameter("@Schulungsdatum", SqlDbType.DateTime) { Value = dtTrainingDate.Value });
				cmd.Parameters.Add(new SqlParameter("@Ausbilder", SqlDbType.NVarChar, 100) { Value = tbTrainer.Text.Trim() });
				cmd.ExecuteNonQuery();

				Close();
			}
			catch (Exception ex) {
				MessageBox.Show($"Fehler beim Einfügen des Schulungsdatensatzes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}