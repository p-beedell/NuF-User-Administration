using Microsoft.Data.SqlClient;
using Spire.Doc;
using Spire.Doc.Documents;
using System.Data;
using System.Diagnostics;
using System.Globalization;

namespace NuF_User_Administration {
	public partial class Bezahlung : Form {
		private readonly string _connectionString;
		private readonly string _firstName;
		private readonly string _lastName;
		private const string HallDevice = "Räumlichkeit";
		private int _timeInTheHallInMinutes = 0;

		// Constructor for the Bezahlung form, which takes a connection string, first name, and last name as parameters.
		public Bezahlung(string connectionString, string firstName, string lastName) {
			InitializeComponent();
			_connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
			_firstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
			_lastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
			try {
				LoadCosts();
				gbCharges.Text = $"Offene Posten für {_firstName} {_lastName}";
			}
			catch (Exception ex) {
				MessageBox.Show($"Fehler beim Initialisieren des Bezahlungsformulars: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				this.Close();
			}
		}

		// Load the open costs for the user from the database and display them in the DataGridView.
		private void LoadCosts() {
			// set up the DataGridView columns
			dgvItems.Columns.Clear();
			dgvItems.Columns.Add("Device", "Gerät");
			dgvItems.Columns.Add("Start", "Startzeit");
			dgvItems.Columns.Add("End", "Endzeit");
			dgvItems.Columns.Add("Charge", "Kosten");
			dgvItems.Columns["Charge"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dgvItems.Columns["Charge"]!.DefaultCellStyle.Format = "C2"; // currency
			dgvItems.Columns.Add("Notes", "Notizen");
			dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvItems.AllowUserToResizeColumns = true;
			dgvItems.AllowUserToAddRows = false;
			dgvItems.ReadOnly = true;

			decimal totalCostInCent = 0;
			using var conn = new SqlConnection(_connectionString);
			conn.Open();
			using (var cmdSelect = new SqlCommand("SELECT Gerätename, Startzeit, Endzeit, Endkosten, Notizen FROM Gerätenutzung " +
				"WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname = @FirstName AND Nachname = @LastName", conn)) {
				cmdSelect.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
				cmdSelect.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
				using (var reader = cmdSelect.ExecuteReader()) {
					if (reader.HasRows) {
						// Display the open costs in a data grid view
						while (reader.Read()) {
							string device = reader["Gerätename"] as string ?? string.Empty;

							object sObj = reader["Startzeit"];
							DateTime? startDt = sObj == DBNull.Value ? null : (sObj is DateTime dt ? dt : Convert.ToDateTime(sObj));
							string startText = startDt.HasValue ? startDt.Value.ToString("HH:mm:ss") : string.Empty;

							object eObj = reader["Endzeit"];
							DateTime? endDt = eObj == DBNull.Value ? null : (eObj is DateTime dt2 ? dt2 : Convert.ToDateTime(eObj));
							string endText = endDt.HasValue ? endDt.Value.ToString("HH:mm:ss") : string.Empty;
							_timeInTheHallInMinutes = (startDt.HasValue && endDt.HasValue) ? (int)(endDt.Value - startDt.Value).TotalMinutes : 0;

							object cObj = reader["Endkosten"];
							decimal? chargeInEuro = cObj == DBNull.Value ? null : Convert.ToDecimal(cObj);

							string paymentNotes = reader["Notizen"] as string ?? string.Empty;

							// Use a credit point for the hall cost, if the use has any
							if (device.Equals(HallDevice, StringComparison.InvariantCultureIgnoreCase)) {
								(bool hasActiveAbo, string aboPaymentNotes) = UseTheUserAbo(chargeInEuro?.ToString("F2") ?? "0.00");
								if (hasActiveAbo) {
									chargeInEuro = 0;
									paymentNotes = aboPaymentNotes;
								}
								else {
									(bool hasSufficientCredit, string creditPaymentNotes) = ReduceUserCredit(chargeInEuro?.ToString("F2") ?? "0.00");
									if (hasSufficientCredit) {
										chargeInEuro = 0;
										paymentNotes = creditPaymentNotes;
									}
									else {
										paymentNotes = $"Die Gebühr in Höhe von {chargeInEuro} € für die Nutzung des Saals muss bezahlt werden.";
									}
								}
							}
							dgvItems.Rows.Add(device, startText, endText, chargeInEuro!, paymentNotes);
							totalCostInCent += (decimal)(chargeInEuro ?? 0m);
						}
						tbTotalCost.Text = totalCostInCent.ToString("F2") + " €";
					}
					else {
						MessageBox.Show($"Keine offene Posten für Benutzer {_firstName} {_lastName} gefunden.", "Keine offenen Posten", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
			}
		}

		// Check if the user has a valid subscription (Abo) and return true if they do, else return false
		private (bool, string) UseTheUserAbo(string chargeInEuro) {
			try {
				using var conn = new SqlConnection(_connectionString);
				conn.Open();
				using (var cmdCheckAbo = new SqlCommand("SELECT AboEndDatum FROM Benutzer WHERE Vorname = @firstname AND Nachname = @lastname", conn)) {
					cmdCheckAbo.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdCheckAbo.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					object aboEndValue = cmdCheckAbo.ExecuteScalar();
					DateTime? aboEndDatum = aboEndValue is DateTime date ? date : null;
					if (!aboEndDatum.HasValue || aboEndDatum.Value < DateTime.Now) return (false, string.Empty); // no valid Abo, return with false
				}
				var paymentNotes = $"Die Gebühr in Höhe von {chargeInEuro} € für die Nutzung des Saals wird durch das Abo abgedeckt.";
				using (var cmdUpdateCosts = new SqlCommand("UPDATE Gerätenutzung SET Bezahlt = GETDATE(), Zahlungsmethode = 'Abo', Notizen = @PaymentNotes " +
					"WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname = @firstname AND Nachname = @lastname AND Gerätename = @Device", conn)) {
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@PaymentNotes", SqlDbType.NVarChar, 256) { Value = paymentNotes });
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@Device", SqlDbType.NVarChar, 100) { Value = HallDevice });
					cmdUpdateCosts.ExecuteNonQuery();
				}
				return (true, paymentNotes); // user has a valid Abo
			}
			catch (Exception ex) {
				MessageBox.Show($"Fehler bei der Überprüfung des Abo-Status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return (false, string.Empty);
			}
		}

		// If the user has credit points, then reduce them by one and return true, else return false
		private (bool, string) ReduceUserCredit(string chargeInEuro) {
			try {
				using var conn = new SqlConnection(_connectionString);
				conn.Open();
				int creditsUsed = _timeInTheHallInMinutes / 60; // 1 credit per hour, rounded down
				using (var cmdCheck = new SqlCommand("SELECT Kreditpunkte FROM Benutzer WHERE Vorname = @firstname AND Nachname = @lastname", conn)) {
					cmdCheck.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdCheck.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					int creditPoints = Convert.ToInt32(cmdCheck.ExecuteScalar() ?? 0);
					if (creditPoints == 0 || creditPoints < creditsUsed) return (false, string.Empty); // no or not enough credit, return with false
				}
				// Reduce the user's credit points by the number of credits used
				using (var cmdUpdateUser = new SqlCommand("UPDATE Benutzer SET Kreditpunkte = Kreditpunkte - @CreditsUsed " +
					"WHERE Vorname = @firstname AND Nachname = @lastname", conn)) {
					cmdUpdateUser.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdUpdateUser.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					cmdUpdateUser.Parameters.Add(new SqlParameter("@CreditsUsed", SqlDbType.Int) { Value = creditsUsed });
					cmdUpdateUser.ExecuteNonQuery();
				}
				var paymentNotes = $"Die Gebühr in Höhe von {chargeInEuro} € für die Nutzung des Saals wird durch Guthabenpunkten abgedeckt.";
				using (var cmdUpdateCosts = new SqlCommand("UPDATE Gerätenutzung SET Bezahlt = GETDATE(), Zahlungsmethode = 'Kreditpunkte', Notizen = @PaymentNotes " +
					"WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname = @firstname AND Nachname = @lastname AND Gerätename = @Device", conn)) {
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@PaymentNotes", SqlDbType.NVarChar, 256) { Value = paymentNotes });
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@Device", SqlDbType.NVarChar, 100) { Value = HallDevice });
					cmdUpdateCosts.ExecuteNonQuery();
				}
				return (true, paymentNotes);
			}
			catch (Exception ex) {
				MessageBox.Show($"Fehler bei der Verringerung des Nutzerguthabens: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return (false, string.Empty);
			}
		}

		// Enable the "Paid" button only when a payment method is selected
		private void lbPaymentMethod_SelectedIndexChanged(object sender, EventArgs e) {
			bPaid.Enabled = lbPaymentMethod.SelectedIndex >= 0;
		}

		// Mark all the open costs for the user as paid when the "Paid" button is clicked
		private void bPaid_Click(object sender, EventArgs e) {
			// Update all the open costs for the user to mark them as paid
			CloseOpenCosts();
		}

		// Update all the open costs for the user to mark them as paid
		private void CloseOpenCosts() {
			try {
				using var conn = new SqlConnection(_connectionString);
				conn.Open();
				using (var cmdUpdate = new SqlCommand("UPDATE Gerätenutzung SET Bezahlt = GETDATE(), Zahlungsmethode = @PaymentMethod " +
					"WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname = @FirstName AND Nachname = @LastName", conn)) {
					cmdUpdate.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdUpdate.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					cmdUpdate.Parameters.Add(new SqlParameter("@PaymentMethod", SqlDbType.NVarChar, 100) { Value = lbPaymentMethod.SelectedItem?.ToString() ?? string.Empty });
					int rowsAffected = cmdUpdate.ExecuteNonQuery();
					if (rowsAffected > 0) {
						MessageBox.Show($"Alle offenen Posten für Benutzer {_firstName} {_lastName} wurden als bezahlt markiert.", "Bezahlung erfolgreich", MessageBoxButtons.OK, MessageBoxIcon.Information);
						this.Close();
					}
					else {
						MessageBox.Show($"Keine offenen Posten für Benutzer {_firstName} {_lastName} gefunden.", "Keine offenen Posten", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
			}
			catch (Exception ex) {
				MessageBox.Show($"Fehler beim Abschließen offener Kosten: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Export the DataGridView content to a Word document using Spire.Doc
		private void bPrint_Click(object sender, EventArgs e) {
			try {
				string outputPath = @".\Templates\TempPaymentForm.docx";
				File.Copy(@".\Templates\PaymentFormTemplate.docx", outputPath, overwrite: true);
				using (var doc = new Document()) {
					doc.LoadFromFile(outputPath);
					Section sec = doc.Sections.Count > 0 ? doc.Sections[0] : doc.AddSection(); // use existing section
					Paragraph para = sec.AddParagraph();
					para.AppendText($"Benutzer: {_firstName} {_lastName}\r\n");
					para.AppendText($"Datum: {DateTime.Now.ToString("dd.MM.yyyy")}\r\n");
					para.AppendText($"Gesamt: {tbTotalCost.Text}\r\n");
					Table table = sec.AddTable(true); // Create a table in Word
													  // Add header row
					table.ResetCells(dgvItems.Rows.Count + 1, dgvItems.ColumnCount);
					TableRow headerRow = table.Rows[0];
					headerRow.IsHeader = true;
					headerRow.Height = 20;
					for (int col = 0; col < dgvItems.ColumnCount; col++) {
						headerRow.Cells[col].AddParagraph().AppendText(dgvItems.Columns[col].HeaderText);
					}
					// Add data rows
					for (int row = 0; row < dgvItems.Rows.Count; row++) {
						// Fixed at four columns: Device, Start, End, Charge
						table.Rows[row + 1].Cells[0].AddParagraph().AppendText(dgvItems.Rows[row].Cells[0].Value?.ToString() ?? ""); // Device
						table.Rows[row + 1].Cells[1].AddParagraph().AppendText(dgvItems.Rows[row].Cells[1].Value?.ToString() ?? ""); // Start
						table.Rows[row + 1].Cells[2].AddParagraph().AppendText(dgvItems.Rows[row].Cells[2].Value?.ToString() ?? ""); // End
						var charge = Convert.ToDecimal(dgvItems.Rows[row].Cells[3].Value ?? 0, CultureInfo.InvariantCulture);
						table.Rows[row + 1].Cells[3].AddParagraph().AppendText(charge.ToString("C2", CultureInfo.GetCultureInfo("de-DE"))); // Charge
						table.Rows[row + 1].Cells[4].AddParagraph().AppendText(dgvItems.Rows[row].Cells[4].Value?.ToString() ?? ""); // Notes
					}
					// Save the Word document
					doc.SaveToFile(outputPath, FileFormat.Docx);
				}
				// open the result in Word where it can be printed or saved as PDF
				Process.Start(new ProcessStartInfo(outputPath) { UseShellExecute = true });
			}
			catch (Exception ex) {
				MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Open the AddCostItem form to add a new cost item for the user
		private void bAddCostItem_Click(object sender, EventArgs e) {
			using (var dlg = new AddCostItem(_connectionString, _firstName, _lastName)) {
				dlg.ShowDialog(this); // modal, this is owner
			}
			LoadCosts(); // refresh the costs after adding a new cost item
		}
	}
}

