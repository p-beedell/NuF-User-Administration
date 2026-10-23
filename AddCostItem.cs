using Microsoft.Data.SqlClient;
using System.Globalization;

namespace NuF_User_Administration {
	public partial class AddCostItem : Form {
		private readonly string _connectionString;
		private readonly string _firstName;
		private readonly string _lastName;

		public AddCostItem(string connectionString, string firstName, string lastName) {
			InitializeComponent();

			_connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
			_firstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
			_lastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
		}

		// When the user clicks the bClose button, validate the input and update the database with the payment information.
		private void bClose_Click(object sender, EventArgs e) {
			if (string.IsNullOrWhiteSpace(rtbDescription.Text)){
				MessageBox.Show("Bitte geben Sie eine Beschreibung und einen Wert ein.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			if (!decimal.TryParse(nudCost.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal value)) {
				MessageBox.Show("Bitte geben Sie einen gültigen positiven Geldbetrag ein.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			// Insert the new cost item into the database
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using (var cmdUpdate = new SqlCommand("INSERT INTO Gerätenutzung (Vorname, Nachname, Gerätename, Endkosten, Notizen, Endzeit) " +
												"VALUES (@FirstName, @LastName, @DeviceName, @Endkosten, @Description, @Endzeit)", conn)) {
				cmdUpdate.Parameters.AddWithValue("@FirstName", _firstName);
				cmdUpdate.Parameters.AddWithValue("@LastName", _lastName);
				cmdUpdate.Parameters.AddWithValue("@DeviceName", "Sonstiges"); // "Sonstiges" is the device name for miscellaneous costs
				cmdUpdate.Parameters.AddWithValue("@Endkosten", value);
				cmdUpdate.Parameters.AddWithValue("@Description", rtbDescription.Text);
				cmdUpdate.Parameters.AddWithValue("@Endzeit", DateTime.Now);
				int rowsAffected = cmdUpdate.ExecuteNonQuery();
			}
			this.Close();
		}
	}
}
