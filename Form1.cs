using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace NuF_User_Administration
{
    public partial class Form1 : Form
    {


        // Default connection string using LocalDB per user selection
        private readonly string _connectionString = "Data Source=PUDDLESPOWER\\SQLEXPRESS;User ID=Admin;Password=Admin;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

		public Form1()
        {
            InitializeComponent();

            // Load table list after initialization
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tables: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTables()
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                // Get user tables
                cmd.CommandText = "SELECT TABLE_SCHEMA, TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_SCHEMA, TABLE_NAME";
                using (var reader = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(reader);

                    comboTables.Items.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        var schema = row["TABLE_SCHEMA"].ToString();
                        var name = row["TABLE_NAME"].ToString();
                        comboTables.Items.Add($"{schema}.{name}");
                    }
                }

                if (comboTables.Items.Count > 0)
                    comboTables.SelectedIndex = 0;
            }
        }

        private void comboTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            var table = comboTables.SelectedItem as string;
            if (string.IsNullOrEmpty(table)) return;

            try
            {
                LoadTableData(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTableData(string schemaAndName)
        {
            // schemaAndName expected as schema.table
            var parts = schemaAndName.Split('.');
            if (parts.Length != 2) return;

            var schema = parts[0].Replace("'", "''");
            var table = parts[1].Replace("'", "''");

            var sql = $"SELECT * FROM [{schema}].[{table}]";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(reader);
                    dataGridView.DataSource = dt;
                }
            }
        }
    }
}
