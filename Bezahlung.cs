using Microsoft.Data.SqlClient;
using Spire.Doc;
using Spire.Doc.Documents;
using System.Data;
using System.Diagnostics;

namespace NuF_User_Administration {
	public partial class Bezahlung : Form {
		private readonly string _connectionString;
		private readonly string _firstName;
		private readonly string _lastName;

		// Constructor for the Bezahlung form, which takes a connection string, first name, and last name as parameters.
		public Bezahlung (string connectionString, string firstName, string lastName) {
			InitializeComponent();
			try {
				_connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
				_firstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
				_lastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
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
			dgvItems.Columns["Charge"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dgvItems.Columns["Charge"].DefaultCellStyle.Format = "C2"; // currency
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
				cmdSelect.Parameters.AddWithValue("@FirstName", _firstName);
				cmdSelect.Parameters.AddWithValue("@LastName", _lastName);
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
							
							object cObj = reader["Endkosten"];
							decimal? chargeInEuro = cObj == DBNull.Value ? null : Convert.ToDecimal(cObj);

							string notes = reader["Notizen"] as string ?? string.Empty;

							// Use a credit point for the hall cost, if the use has any
							if (device.Equals("Räumlichkeit", StringComparison.InvariantCultureIgnoreCase)) {
								if (ReduceUserCredit()) {
									notes += $"Die Gebühr in Höhe von {chargeInEuro} € für die Nutzung des Saals wird durch einen Guthabenpunkt abgedeckt.";
									chargeInEuro = 0;
								}
							}

							dgvItems.Rows.Add(device, startText, endText, chargeInEuro, notes);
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

		// If the user has credit points, then reduce them by one and return true, else return false
		bool ReduceUserCredit() {
			try {
				using var conn = new SqlConnection(_connectionString);
				conn.Open();
				using (var cmdCheck = new SqlCommand("SELECT Kreditpunkte FROM Benutzer WHERE Vorname = @firstname AND Nachname = @lastname", conn)) {
					cmdCheck.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdCheck.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					int creditPoints = (int)cmdCheck.ExecuteScalar();
					if (creditPoints < 1) return false; // no credit, return with false
				}
				using (var cmdUpdateUser = new SqlCommand("UPDATE Benutzer SET Kreditpunkte = Kreditpunkte - 1 WHERE Vorname = @firstname AND Nachname = @lastname", conn)) {
					cmdUpdateUser.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdUpdateUser.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					cmdUpdateUser.ExecuteNonQuery();
				}
				using (var cmdUpdateCosts = new SqlCommand("UPDATE Gerätenutzung SET Bezahlt = GETDATE(), Zahlungsmethode = 'Kreditpunkt' " +
					"WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname = @firstname AND Nachname = @lastname AND Gerätename = 'Räumlichkeit'", conn)) {
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
					cmdUpdateCosts.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
					cmdUpdateCosts.ExecuteNonQuery();
				}
				return true;
			}
			catch (Exception ex) {
				MessageBox.Show($"Fehler bei der Verringerung des Nutzerguthabens: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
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
					}
					else {
						MessageBox.Show($"Keine offenen Posten für Benutzer {_firstName} {_lastName} gefunden.", "Keine offenen Posten", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					this.Close();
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
						table.Rows[row + 1].Cells[3].AddParagraph().AppendText((dgvItems.Rows[row].Cells[3].Value ?? 0) + " €"); // Charge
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

