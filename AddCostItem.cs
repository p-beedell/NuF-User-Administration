using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace NuF_User_Administration {
	public partial class AddCostItem : Form {
		private readonly string _connectionString;
		private readonly string _firstName;
		private readonly string _lastName;
		private string _action = string.Empty;

		// Constructor for the AddCostItem form, which initializes the form and sets the connection string, first name, and last name.
		public AddCostItem(string connectionString, string firstName, string lastName) {
			InitializeComponent();

			_connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
			_firstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
			_lastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
		}

		//	Set the fields with specific values
		public void SetupFixedCostItem(string action, string description, string value) {
			_action = action ?? throw new ArgumentNullException(nameof(action));
			rtbDescription.Text = description ?? throw new ArgumentNullException(nameof(description));
			nudCost.Text = value ?? throw new ArgumentNullException(nameof(value));
		}

		// When the user clicks the bClose button, validate the input and update the database with the payment information.
		private void bClose_Click(object sender, EventArgs e) {
			if (string.IsNullOrWhiteSpace(rtbDescription.Text)) {
				MessageBox.Show("Bitte geben Sie eine Beschreibung und einen Wert ein.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			if (!decimal.TryParse(nudCost.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal value) || value <= 0) {
				MessageBox.Show("Bitte geben Sie einen gültigen positiven Geldbetrag ein.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			// Insert the new cost item into the database
			try {
				using var conn = new SqlConnection(_connectionString);
				conn.Open();
				using var transaction = conn.BeginTransaction();
				using (var cmdInsert = new SqlCommand("INSERT INTO Gerätenutzung (Vorname, Nachname, Gerätename, Endkosten, Notizen, Endzeit) " +
													"VALUES (@FirstName, @LastName, @DeviceName, @Endkosten, @Description, @Endzeit)", conn, transaction)) {
					cmdInsert.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdInsert.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					cmdInsert.Parameters.Add(new SqlParameter("@DeviceName", SqlDbType.NVarChar, 100) { Value = "Sonstiges" }); // "Sonstiges" is the device name for miscellaneous costs
					cmdInsert.Parameters.Add(new SqlParameter("@Endkosten", SqlDbType.Decimal, 10) { Value = value });
					cmdInsert.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 1000) { Value = rtbDescription.Text });
					cmdInsert.Parameters.Add(new SqlParameter("@Endzeit", SqlDbType.DateTime) { Value = DateTime.Now });
					cmdInsert.ExecuteNonQuery();
				}
				// If the action is buying credits, then adjust the user's credit level
				if (string.Equals(_action, "Kaufkreditpunkte", StringComparison.OrdinalIgnoreCase)) {
					using (var cmdUpdate = new SqlCommand("UPDATE Benutzer SET Kreditpunkte = @Kreditpunkte WHERE Vorname = @Vorname AND Nachname = @Nachname", conn, transaction)) {
						cmdUpdate.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 100) { Value = _firstName });
						cmdUpdate.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 100) { Value = _lastName });
						cmdUpdate.Parameters.Add(new SqlParameter("@Kreditpunkte", SqlDbType.Int, 10) { Value = 10 }); // default is 10 credits
						cmdUpdate.ExecuteNonQuery();
					}
				}
				// If the action is buying an Abo, then adjust the expiry date of the Abo for this user
				if (string.Equals(_action, "Kauf Abo (6 Monate)", StringComparison.OrdinalIgnoreCase)) {
					using (var cmdUpdate = new SqlCommand("UPDATE Benutzer SET AboEndDatum = @AboEndDatum WHERE Vorname = @Vorname AND Nachname = @Nachname", conn, transaction)) {
						cmdUpdate.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 100) { Value = _firstName });
						cmdUpdate.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 100) { Value = _lastName });
						cmdUpdate.Parameters.Add(new SqlParameter("@AboEndDatum", SqlDbType.DateTime) { Value = DateTime.Now.AddMonths(6) });
						cmdUpdate.ExecuteNonQuery();
					}
				}
				transaction.Commit();
				this.Close();
			}
			catch (Exception ex) {
				MessageBox.Show($"Fehler beim Aktualisieren der Kosten bzw. Kreditpunkte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}