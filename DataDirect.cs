using Microsoft.Data.SqlClient;
using System.Data;

namespace NuF_User_Administration {
	public partial class DataDirect : Form {

		private readonly string _connectionString;

		public DataDirect(string connectionString) {
			InitializeComponent();

			_connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
			LoadTables();
		}

		// Load the list of tables from the database into the combo box.
		private void LoadTables() {
			var sql = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME";

			using var conn = new SqlConnection(_connectionString);
			using var da = new SqlDataAdapter(sql, conn);
			var dt = new DataTable();
			da.Fill(dt);

			comboTables.Items.Clear();

			foreach (DataRow row in dt.Rows) {
				//var schema = row["TABLE_SCHEMA"].ToString();
				var name = row["TABLE_NAME"].ToString();
				//comboTables.Items.Add($"{schema}.{name}");
				comboTables.Items.Add($"{name}");
			}

			if (comboTables.Items.Count > 0)
				comboTables.SelectedIndex = 0;
		}

		// Quote a table name as a SQL identifier, escaping any closing bracket
		private static string QuoteIdentifier(string name) => $"[{name.Replace("]", "]]")}]";

		// Load the data from the selected table into the DataGridView.
		private void LoadTableData(string tableName) {
			var sql = $"SELECT * FROM {QuoteIdentifier(tableName)}";

			using var conn = new SqlConnection(_connectionString);
			using var da = new SqlDataAdapter(sql, conn);
			var dt = new DataTable();
			da.Fill(dt);
			dataGridView.DataSource = dt;
		}

		// When the user selects a different table from the combo box, load its data into the DataGridView.
		private void comboTables_SelectedIndexChanged(object sender, EventArgs e) {
			var table = comboTables.SelectedItem as string;
			if (string.IsNullOrEmpty(table)) return;

			try {
				LoadTableData(table);
			}
			catch (Exception ex) {
				MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Save changes back to the currently selected table.
		// This uses a SqlDataAdapter + SqlCommandBuilder to auto-generate INSERT/UPDATE/DELETE commands
		// based on the SELECT statement used in LoadTableData. It is suitable for simple scenarios
		// where the table has a primary key and no complex computed columns.
		private void SaveChanges() {
			if (comboTables.SelectedItem == null) {
				MessageBox.Show("No table selected.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var tableName = comboTables.SelectedItem as string;
			var sql = $"SELECT * FROM {QuoteIdentifier(tableName!)}";
			if (!(dataGridView.DataSource is DataTable dt)) {
				MessageBox.Show("No changes to save or unexpected data source.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			try {
				using var conn = new SqlConnection(_connectionString);
				using var da = new SqlDataAdapter(sql, conn);
				using var cb = new SqlCommandBuilder(da);

				// Ensure commands are generated
				da.InsertCommand = da.InsertCommand ?? cb.GetInsertCommand(true);
				da.UpdateCommand = da.UpdateCommand ?? cb.GetUpdateCommand(true);
				da.DeleteCommand = da.DeleteCommand ?? cb.GetDeleteCommand(true);

				// Use a copy of the DataTable to avoid issues if DataGridView is still editing
				var changes = dt.GetChanges();
				if (changes == null) {
					MessageBox.Show("No changes detected.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}

				// If the user is editing a cell, commit the change first
				if (dataGridView.IsCurrentCellInEditMode) {
					dataGridView.EndEdit();
				}

				// Fill a fresh DataTable with the SELECT so the adapter has schema/primary key info
				var dtForAdapter = new DataTable();
				da.Fill(dtForAdapter);

				// Merge user changes into that table so the adapter can detect row states
				dtForAdapter.Merge(dt);

				// Perform the update
				int updatedRows = da.Update(dtForAdapter);

				// Accept changes on the bound table
				dt.AcceptChanges();

				MessageBox.Show($"Saved changes successfully ({updatedRows} rows affected).", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex) {
				MessageBox.Show($"Error saving changes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		// Export the currently displayed data to a CSV file when the "Export" button is clicked
		private void bExport_Click(object sender, EventArgs e) {
			string CsvFpath = $"C:\\CsvExport\\{comboTables.SelectedItem as string}-{DateTime.Now:yyyyMMdd}.csv";
			Directory.CreateDirectory(Path.GetDirectoryName(CsvFpath)!);
			using (StreamWriter csvFileWriter = new StreamWriter(CsvFpath, false)) {
				// Write column headers
				string columnHeaderText = string.Join(",", dataGridView.Columns.Cast<DataGridViewColumn>().Select(column => column.HeaderText));
				csvFileWriter.WriteLine(columnHeaderText);
				// Write rows
				foreach (DataGridViewRow row in dataGridView.Rows) {
					if (!row.IsNewRow) {
						string rowData = string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value?.ToString() ?? ""));
						csvFileWriter.WriteLine(rowData);
					}
				}
			}
			MessageBox.Show($"Data exported to {CsvFpath}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		// Save changes when the "Commit" button is clicked
		private void bCommit_Click(object sender, EventArgs e) {
			SaveChanges();
		}
	}
}
