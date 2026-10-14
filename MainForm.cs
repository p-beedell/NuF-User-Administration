using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Net.Mail;

namespace NuF_User_Administration {
	public partial class mainForm : Form {

		// Default connection string using LocalDB
		private readonly string _connectionString = "Data Source=PUDDLESPOWER\\SQLEXPRESS;User ID=Admin;Password=Admin;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Command Timeout=30";

		// Variable to hold the current user's first and last name for tracking purposes
		private string _firstName = string.Empty; // Initialize firstName to an empty string
		private string _lastName = string.Empty; // Initialize lastName to an empty string	


		// ToolTip for device picture boxes
		private readonly ToolTip _deviceToolTip = new ToolTip();

		#region Setting thing up for the form and controls
		// Constructor for the form, initializes components and sets up the Load event handler
		public mainForm() {
			InitializeComponent();

			this.Load += Form1_Load; // Load table list after initialization
		}

		// Load event handler for the form, loads tables and initializes controls
		private void Form1_Load(object sender, EventArgs e) {
			try {

				// Fill the ComboBox with existing user names for auto-complete
				FillListOfExistingUserFirstNames();
				FillListOfExistingUserLastNames();
				FillListOfMembershipTypes(); // Fill the ListBox with membership types	

				LoadImagesForDevices(); // Load images for devices

				// Call this when initializing/loading picture boxes (e.g., in LoadImagesForDevices)
				foreach (PictureBox pbDevice in gbGeräte.Controls.OfType<PictureBox>()) {
					// avoid double-subscription
					pbDevice.Click -= PictureBox_Click;
					pbDevice.Click += PictureBox_Click;
					pbDevice.Cursor = Cursors.Hand;
				}

			}
			catch (Exception ex) {
				MessageBox.Show($"Error loading tables: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Load images for all the devices in the GroupBox, make the white background transparent
		private void LoadImagesForDevices() {
			foreach (PictureBox pbDevice in gbGeräte.Controls.OfType<PictureBox>()) {
				var deviceName = pbDevice.Tag?.ToString();
				if (!string.IsNullOrEmpty(deviceName)) {
					try {
						var imagePath = Path.Combine($"DeviceImages\\{deviceName}.png");
						Bitmap bmp = new Bitmap(imagePath);
						bmp.MakeTransparent(Color.White);
						pbDevice.Image = bmp;

						// Add the tooltip text
						_deviceToolTip.SetToolTip(pbDevice, deviceName);
					}
					catch (Exception ex) {
						MessageBox.Show($"Error loading image for device '{deviceName}': {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
		}

		// Fill the ListBox with membership types from the database
		private void FillListOfMembershipTypes() {
			using var conn = new SqlConnection(_connectionString);
			var sql = "SELECT Mitgliedschaftstyp FROM Mitgliedschaftstypen ORDER BY Rheinfolge";
			using var cmd = new SqlCommand(sql, conn);
			conn.Open();
			using var rdr = cmd.ExecuteReader();
			while (rdr.Read()) {
				var membershipType = rdr.GetString(0);
				lbMembership.Items.Add(membershipType);
			}
		}

		// Fill the ComboBoxes with existing user first names for auto-complete
		private void FillListOfExistingUserFirstNames() {
			var acFirstName = new AutoCompleteStringCollection();
			using var conn = new SqlConnection(_connectionString);
			var sql = "SELECT DISTINCT Vorname FROM Benutzer ORDER BY Vorname";
			using var cmd = new SqlCommand(sql, conn);
			conn.Open();
			using var rdr = cmd.ExecuteReader();
			while (rdr.Read()) {
				var firstName = rdr.GetString(0);
				acFirstName.Add(firstName);
				cbFirstName.Items.Add(firstName); // optional: keep items for dropdown
			}
			cbFirstName.DropDownStyle = ComboBoxStyle.DropDown;
			cbFirstName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			cbFirstName.AutoCompleteSource = AutoCompleteSource.CustomSource;
			cbFirstName.AutoCompleteCustomSource = acFirstName;
		}

		// Fill the ComboBoxes with existing user last names for auto-complete
		private void FillListOfExistingUserLastNames() {
			var acLastName = new AutoCompleteStringCollection();
			using var conn = new SqlConnection(_connectionString);
			var sql = "SELECT DISTINCT Nachname FROM Benutzer ORDER BY Nachname";
			using var cmd = new SqlCommand(sql, conn);
			conn.Open();
			using var rdr = cmd.ExecuteReader();
			while (rdr.Read()) {
				var lastName = rdr.GetString(0);
				acLastName.Add(lastName);
				cbLastName.Items.Add(lastName); // optional: keep items for dropdown
			}
			cbLastName.DropDownStyle = ComboBoxStyle.DropDown;
			cbLastName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			cbLastName.AutoCompleteSource = AutoCompleteSource.CustomSource;
			cbLastName.AutoCompleteCustomSource = acLastName;
		}

		#endregion

		#region User Management Logic
		// Event handler for the Submit button click event
		private void bSubmit_Click(object sender, EventArgs e) {
			if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName)) {
				MessageBox.Show("Bitte geben Sie den vollständigen Namen dieses Benutzers an.", "Eingabe erforderlich", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			try {
				if (UserExists()) { // Check if the user exists in the database
					UpdateExistingUser(); // Update existing user details
					MessageBox.Show($"Benutzer '{_firstName} {_lastName}' wurde aktualisiert.", "Bestehender Benutzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else { // User does not exist, create a new user?
					if (MessageBox.Show($"Benutzer '{_firstName} {_lastName}' existiert nicht. Möchten Sie einen neuen Benutzer erstellen?", "Neuer Benutzer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
						CreateNewUser(); // Create new user and get the assigned UserId
						GetUserDetails(); // Load the newly created user's details into the form
						MessageBox.Show($"Benutzer '{_firstName} {_lastName}' erfolgreicherstellt.", "Neuer Benutzer", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
			}
			catch (Exception ex) {
				MessageBox.Show($"Fehler beim Erstellen oder Aktualisieren des Benutzers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Clear all form fields to their default state
		private void ClearFormFields() {
			tbEmail.Text = string.Empty;
			tbTelefon.Text = string.Empty;
			dtJoinDate.Value = DateTime.Now;
			lbMembership.SelectedIndex = 0;
			tbNotes.Text = string.Empty;
			cbNewsletter.Checked = false;
			tbPLZ.Text = string.Empty;
			SetVisualDevicePermissions("Clear"); // Update device permissions to reflect no user selected
		}

		// returns true if the user exists, otherwise returns false
		private bool UserExists() {
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using var cmd = new SqlCommand("SELECT COUNT(*) FROM Benutzer WHERE Vorname = @FirstName AND Nachname = @LastName", conn);
			cmd.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 256) { Value = _firstName });
			cmd.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 256) { Value = _lastName });
			var userCount = cmd.ExecuteScalar();
			if (userCount == null || userCount == DBNull.Value || Convert.ToInt32(userCount) == 0) {
				return false;
			}
			return true;
		}

		// Get user details and populate the form fields
		private void GetUserDetails() {
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using var cmd = new SqlCommand("SELECT Vorname, Nachname, Email, Telefon, Startdatum, Mitgliedschaftstyp, Notizen " +
				"FROM Benutzer WHERE Vorname = @Vorname AND Nachname = @Nachname", conn);
			cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 256) { Value = _firstName });
			cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 256) { Value = _lastName });
			var userDetails = cmd.ExecuteReader();
			// update the form with user details
			if (userDetails.Read()) {
				tbEmail.Text = userDetails["Email"].ToString();
				tbTelefon.Text = userDetails["Telefon"].ToString();
				dtJoinDate.Value = Convert.ToDateTime(userDetails["Startdatum"]);
				lbMembership.SelectedItem = userDetails["Mitgliedschaftstyp"].ToString();
				tbNotes.Text = userDetails["Notizen"].ToString();
			}
			else {
				MessageBox.Show($"Benutzer '{_firstName} {_lastName}' nicht gefunden.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
				ClearFormFields(); // Clear form fields if user not found
			}

			SetVisualDevicePermissions("Update"); // update the device permission graphics
		}

		// Create a new user - this will be assigned a UserId by the database
		private void CreateNewUser() {
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using var cmd = new SqlCommand("INSERT INTO Benutzer (Vorname, Nachname, Email, Telefon, Startdatum, Mitgliedschaftstyp, Notizen) " +
				"VALUES (@Vorname, @Nachname, @Email, @Telefon, @Startdatum, @Mitgliedschaftstyp, @Notizen)", conn);

			// Use SqlCommand to insert a new user
			cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 256) { Value = _firstName });
			cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 256) { Value = _lastName });
			cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbEmail.Text) ? "k.A." : tbEmail.Text.Trim() });
			cmd.Parameters.Add(new SqlParameter("@Telefon", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbTelefon.Text) ? "k.A." : tbTelefon.Text.Trim() });
			cmd.Parameters.Add(new SqlParameter("@Startdatum", SqlDbType.DateTime) { Value = dtJoinDate.Value });
			lbMembership.SelectedIndex = lbMembership.SelectedIndex >= 0 ? lbMembership.SelectedIndex : 0; // Ensure a valid selection
			cmd.Parameters.Add(new SqlParameter("@Mitgliedschaftstyp", SqlDbType.NVarChar, 256) { Value = lbMembership.SelectedItem.ToString() });
			cmd.Parameters.Add(new SqlParameter("@Notizen", SqlDbType.NVarChar, 1000) { Value = tbNotes.Text.Trim() });
			cmd.ExecuteNonQuery();

			FillListOfExistingUserFirstNames(); // update the dropdown lists
		}

		// Update an existing user's details in the database
		private void UpdateExistingUser() {
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using var cmd = new SqlCommand("UPDATE Benutzer SET Vorname = @Vorname, Nachname = @Nachname, Email = @Email, Telefon = @Telefon, " +
				"Startdatum = @Startdatum, Mitgliedschaftstyp = @Mitgliedschaftstyp, Notizen = @Notizen WHERE Vorname = @Vorname AND Nachname = @Nachname", conn);
			cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 256) { Value = _firstName });
			cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 256) { Value = _lastName });
			cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbEmail.Text) ? "k.A." : tbEmail.Text.Trim() });
			cmd.Parameters.Add(new SqlParameter("@Telefon", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbTelefon.Text) ? "k.A." : tbTelefon.Text.Trim() });
			cmd.Parameters.Add(new SqlParameter("@Startdatum", SqlDbType.DateTime) { Value = dtJoinDate.Value });
			lbMembership.SelectedIndex = lbMembership.SelectedIndex >= 0 ? lbMembership.SelectedIndex : 0; // Ensure a valid selection
			cmd.Parameters.Add(new SqlParameter("@Mitgliedschaftstyp", SqlDbType.NVarChar, 256) { Value = lbMembership.SelectedItem.ToString() });
			cmd.Parameters.Add(new SqlParameter("@Notizen", SqlDbType.NVarChar, 1000) { Value = tbNotes.Text.Trim() });
			var rowsAffected = cmd.ExecuteNonQuery();
			if (rowsAffected == 0) {
				throw new Exception("Aktualisierung fehlgeschlagen. BenutzerId nicht gefunden.");
			}
		}

		// Event handler for when the selected value in the first name ComboBox changes
		private void cbFirstName_SelectedValueChanged(object sender, EventArgs e) {
			if (!string.IsNullOrWhiteSpace(cbFirstName.Text) && !string.IsNullOrWhiteSpace(cbLastName.Text)) {
				_firstName = cbFirstName.Text.Trim();
				_lastName = cbLastName.Text.Trim();
				if (UserExists()) {
					GetUserDetails();
				}
				else {
					ClearFormFields(); // Clear form fields if user not found	
				}
			}
		}

		// When the last name ComboBox value changes, check if both first and last names are filled, then check if the user exists and load details
		private void cbLastName_SelectedValueChanged(object sender, EventArgs e) {
			if (!string.IsNullOrWhiteSpace(cbFirstName.Text) && !string.IsNullOrWhiteSpace(cbLastName.Text)) {
				_firstName = cbFirstName.Text.Trim();
				_lastName = cbLastName.Text.Trim();
				if (UserExists()) {
					GetUserDetails();
				}
				else {
					ClearFormFields(); // Clear form fields if user not found	
				}
			}
		}

		// Update the visual representation of device permissions based on the user's access rights
		private void SetVisualDevicePermissions(string action) {
			foreach (PictureBox pbDevice in gbGeräte.Controls.OfType<PictureBox>()) {
				var deviceName = pbDevice.Tag?.ToString();
				if (!string.IsNullOrEmpty(deviceName)) {
					if (action == "Clear") {
						pbDevice.BackColor = Color.White;
					}
					else {  // action == "Update"
						if (IsTheUserAllowedToUseTheDevice(deviceName)) {
							pbDevice.BackColor = Color.Green;
						}
						else {
							pbDevice.BackColor = Color.Red;
						}
					}
				}
			}
		}

		// Check if the user is allowed to use the device by calling the stored procedure IstBenutzerAufDemGerätZugelassen
		private bool IsTheUserAllowedToUseTheDevice(string deviceName) {
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using var cmd = new SqlCommand("EXEC IstBenutzerAufDemGerätZugelassen @Vorname, @Nachname, @Gerätename", conn);
			cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 256) { Value = _firstName });
			cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 256) { Value = _lastName });
			cmd.Parameters.Add(new SqlParameter("@Gerätename", SqlDbType.NVarChar, 256) { Value = deviceName });
			var result = cmd.ExecuteScalar();
			if (result != null && result != DBNull.Value) {
				return (bool)((int)result > 0);
			}
			return false;
		}


		// Offer to add the user to the device's allowed list
		private void PictureBox_Click(object sender, EventArgs e) {
			var pb = sender as PictureBox;
			if (pb == null) return;
			var deviceName = pb.Tag?.ToString(); // the device name is stored in the Tag property of the PictureBox
			if (string.IsNullOrEmpty(deviceName)) return;

			// check if a user is currently selected
			if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName)) return;
			// check if the user is already allowed to use the device
			if (IsTheUserAllowedToUseTheDevice(deviceName)) return;

			AddUserToPermittedUsers(deviceName);
		}

		// Should we add the user to the device's allowed list?
		private void AddUserToPermittedUsers(string deviceName) {
			if (MessageBox.Show("Möchten Sie dieses Einrichtung zur Liste der für den Benutzer zulässigen Einrichtungen hinzufügen?", deviceName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
				using (var dlg = new EinführungErfassen(_connectionString, _firstName, _lastName, deviceName)) {
					dlg.ShowDialog(this); // modal, this is owner
				}
				SetVisualDevicePermissions("Update");
			}
		}

		#endregion

		#region debug - emulate events
		// Open the DataDirect form to view and manage database tables
		private void bDataDirect_Click(object sender, EventArgs e) {
			using (var dlg = new DataDirect(_connectionString)) {
				dlg.ShowDialog(this); // modal, this is owner
			}
		}

		// A registered user arrives and is assigned a token for access to the facilities. This should be logged in the database.
		private void bAssignToken_Click(object sender, EventArgs e) {
			if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName)) return; // no user selected

			// Update the user record in the database with his tokenId
			int TokenId = 123; // this should be read from the token given to the user, for now we just use a dummy value

			// Update the user record in the database with the tokenId
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using (var cmd = new SqlCommand("EXECUTE HallenNutzungStarten @FirstName, @LastName, @TokenId;", conn)) {
				cmd.Parameters.AddWithValue("@FirstName", _firstName);
				cmd.Parameters.AddWithValue("@LastName", _lastName);
				cmd.Parameters.AddWithValue("@TokenId", TokenId);
				cmd.ExecuteNonQuery();
			}

			// Start a hall use session for this user and log the start time in the database
			using (var cmd = new SqlCommand("EXECUTE GeräteNutzungStarten @FirstName, @LastName, @Device", conn)) {
				cmd.Parameters.AddWithValue("@FirstName", _firstName);
				cmd.Parameters.AddWithValue("@LastName", _lastName);
				cmd.Parameters.AddWithValue("@Device", "Räumlichkeit");
				cmd.ExecuteNonQuery();
			}

			// Update the list of users that been assigned tokens
			lbUsersWithTokens.Items.Add($"{_firstName} {_lastName}");
		}

		// The user has placed his token on one of the restricted devices.
		// The system should check if the user is allowed to use this device and log the access attempt in the database.
		private void bRequestAccess_Click(object sender, EventArgs e) {

		}

		// The user has removed his token from the device. The system should log this event in the database and calculate
		// the relevant costs for the user based on the duration of use and the device's cost per hour.
		private void bReleaseAccess_Click(object sender, EventArgs e) {

		}

		// the user has returned his token to the reception desk. The system should log this event in the database and
		// calculate all the relevant costs for this user
		private void bReleaseToken_Click(object sender, EventArgs e) {
			int TokenId = 123; // this should be read from the token given to the user, for now we just use a dummy value
			var (firstName, lastName) = GetUserWithTokenDetails(TokenId); // Get the user's first and last name based on the tokenId

			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			// Stop booking time on the device 'Räumlichkeit' usage
			using (var cmdExec = new SqlCommand("EXEC GeräteNutzungBeenden @FirstName, @LastName, @Device", conn)) {
				cmdExec.Parameters.AddWithValue("@FirstName", firstName);
				cmdExec.Parameters.AddWithValue("@LastName", lastName);
				cmdExec.Parameters.AddWithValue("@Device", "Räumlichkeit");
				cmdExec.ExecuteNonQuery();
			}

			// Update the user record in the database: remove the tokenId and log the end of the hall use session
			using (var cmdExec = new SqlCommand("EXEC HallenNutzungBeenden @FirstName, @LastName", conn)) {
				cmdExec.Parameters.AddWithValue("@FirstName", firstName);
				cmdExec.Parameters.AddWithValue("@LastName", lastName);
				cmdExec.ExecuteNonQuery();
			}
			// Update the list of users that been assigned tokens
			lbUsersWithTokens.Items.Remove($"{firstName} {lastName}");
			PresentTheBill(firstName, lastName); // Present the bill for this user
		}

		// Get the first and last name of the user associated with a given tokenId from the database
		private (string firstName, string lastName) GetUserWithTokenDetails(int TokenId) {
			string firstName, lastName;
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			// First get the first and last name of the user with this tokenId
			using (var cmdSelect = new SqlCommand("SELECT Vorname, Nachname FROM Benutzer WHERE TokenId = @TokenId", conn)) {
				cmdSelect.Parameters.AddWithValue("@TokenId", TokenId);
				using (var reader = cmdSelect.ExecuteReader()) {
					if (reader.Read()) {
						firstName = reader["Vorname"].ToString();
						lastName = reader["Nachname"].ToString();
					}
					else {
						MessageBox.Show($"Kein Benutzer mit TokenId {TokenId} gefunden.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
						return (string.Empty, string.Empty);
					}
				} // reader disposed/closed here
			}
			return (firstName, lastName);
		}

		// Gather all the open costs to present a final bill
		private void PresentTheBill(string firstName, string lastName) {
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using (var cmdSelect = new SqlCommand("SELECT Gerätename, Startzeit, Endzeit, Endkosten FROM Gerätenutzung " +
				"WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname = @FirstName AND Nachname = @LastName", conn)) {
				cmdSelect.Parameters.AddWithValue("@FirstName", firstName);
				cmdSelect.Parameters.AddWithValue("@LastName", lastName);
				using (var reader = cmdSelect.ExecuteReader()) {
					if (reader.HasRows) {
						// Display the open costs in a message box or a new form
						StringBuilder sb = new StringBuilder();
						sb.AppendLine($"Offene Posten für Benutzer {firstName} {lastName}:");
						sb.AppendLine("Gerät\tStartzeit\tEndzeit\tKosten");
						while (reader.Read()) {
							string device = reader["Gerätename"] as string ?? string.Empty;
							object sObj = reader["Startzeit"];
							object eObj = reader["Endzeit"];
							object cObj = reader["Endkosten"];
							// Convert the database values to nullable types
							DateTime? startDt = sObj == DBNull.Value ? (DateTime?)null : (sObj is DateTime dt ? dt : Convert.ToDateTime(sObj));
							DateTime? endDt = eObj == DBNull.Value ? (DateTime?)null : (eObj is DateTime dt2 ? dt2 : Convert.ToDateTime(eObj));
							decimal? chargeInCent = cObj == DBNull.Value ? (decimal?)null : Convert.ToDecimal(cObj);
							decimal? chargInEuro = chargeInCent / 100m;
							// Format the values for display
							string startText = startDt.HasValue ? startDt.Value.ToString("HH:mm:ss") : string.Empty;
							string endText = endDt.HasValue ? endDt.Value.ToString("HH:mm:ss") : string.Empty;
							string chargeText = chargInEuro.HasValue ? chargInEuro.Value.ToString("C2") : string.Empty;
							// Append the formatted line to the StringBuilder
							sb.AppendLine($"{device}\t\t{startText}\t{endText}\t{chargeText}");
						}
						MessageBox.Show(sb.ToString(), "Offene Posten", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					else {
						MessageBox.Show($"Keine offene Posten für Benutzer {firstName} {lastName} gefunden.", "Keine offenen Posten", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
			}
		}



		#endregion

		private void tbEmail_TextChanged(object sender, EventArgs e) {
			try {
				var addr = new MailAddress(tbEmail.Text);
				if (!addr.Address.Equals(tbEmail.Text, StringComparison.OrdinalIgnoreCase)) {
					throw new FormatException();
				}
			}
			catch (FormatException) {
				MessageBox.Show("Bitte geben Sie eine gültige E-Mail-Adresse ein.", "Ungültige E-Mail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}