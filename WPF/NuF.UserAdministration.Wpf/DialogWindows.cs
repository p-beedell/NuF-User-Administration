using Microsoft.Data.SqlClient;
using Spire.Doc;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NuF.UserAdministration.Wpf;

internal sealed class TrainingWindow : Window
{
    private readonly string _connectionString;
    private readonly string _firstName;
    private readonly string _lastName;
    private readonly string _device;
    private readonly TextBox _trainer = new();
    private readonly DatePicker _date = new() { SelectedDate = DateTime.Today };

    public TrainingWindow(string connectionString, string firstName, string lastName, string device)
    {
        _connectionString = connectionString;
        _firstName = firstName;
        _lastName = lastName;
        _device = device;
        Title = "Einweisung dokumentieren";
        Width = 430;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var grid = new Grid { Margin = new Thickness(14) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        for (var i = 0; i < 5; i++) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        AddRow(grid, 0, "Benutzer", new TextBlock { Text = $"{firstName} {lastName}", VerticalAlignment = VerticalAlignment.Center });
        AddRow(grid, 1, "Gerät", new TextBlock { Text = device, VerticalAlignment = VerticalAlignment.Center });
        AddRow(grid, 2, "Ausbilder", _trainer);
        AddRow(grid, 3, "Schulungsdatum", _date);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var save = new Button { Content = "Speichern", IsDefault = true, Margin = new Thickness(4), Padding = new Thickness(12, 6, 12, 6) };
        save.Click += Save_Click;
        var cancel = new Button { Content = "Abbrechen", IsCancel = true, Margin = new Thickness(4), Padding = new Thickness(12, 6, 12, 6) };
        buttons.Children.Add(save);
        buttons.Children.Add(cancel);
        Grid.SetRow(buttons, 4);
        Grid.SetColumnSpan(buttons, 2);
        grid.Children.Add(buttons);
        Content = grid;
    }

    private static void AddRow(Grid grid, int row, string label, FrameworkElement control)
    {
        var text = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 8, 8, 8) };
        control.Margin = new Thickness(4, 5, 4, 5);
        Grid.SetRow(text, row);
        Grid.SetRow(control, row);
        Grid.SetColumn(control, 1);
        grid.Children.Add(text);
        grid.Children.Add(control);
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_trainer.Text))
        {
            MessageBox.Show("Bitte geben Sie den Namen des Ausbilders an.", "Eingabe erforderlich", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("INSERT INTO Geräteschulung (Vorname, Nachname, Gerätename, Schulungsdatum, Ausbilder) VALUES (@First,@Last,@Device,@Date,@Trainer)", connection);
            command.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
            command.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
            command.Parameters.Add("@Device", SqlDbType.NVarChar, 100).Value = _device;
            command.Parameters.Add("@Date", SqlDbType.DateTime).Value = _date.SelectedDate ?? DateTime.Today;
            command.Parameters.Add("@Trainer", SqlDbType.NVarChar, 100).Value = _trainer.Text.Trim();
            command.ExecuteNonQuery();
            DialogResult = true;
        }
        catch (Exception ex) { MessageBox.Show($"Einweisung konnte nicht gespeichert werden: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
}

internal sealed class CostWindow : Window
{
    private readonly TextBox _description = new() { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 90 };
    private readonly TextBox _cost = new();
    public string Description => _description.Text.Trim();
    public decimal Cost { get; private set; }

    public CostWindow(string description = "", string? cost = null)
    {
        Title = "Kostenpunkt hinzufügen";
        Width = 500;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        _description.Text = description;
        _cost.Text = cost ?? "0,00";
        var panel = new StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(new TextBlock { Text = "Beschreibung", Margin = new Thickness(2) });
        panel.Children.Add(_description);
        panel.Children.Add(new TextBlock { Text = "Betrag in Euro", Margin = new Thickness(2, 10, 2, 2) });
        panel.Children.Add(_cost);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var save = new Button { Content = "Übernehmen", IsDefault = true, Margin = new Thickness(4), Padding = new Thickness(12, 6, 12, 6) };
        save.Click += (_, _) =>
        {
            if (Description.Length == 0 || !decimal.TryParse(_cost.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out var amount) || amount <= 0)
            {
                MessageBox.Show("Bitte geben Sie eine Beschreibung und einen gültigen positiven Betrag ein.", "Eingabe prüfen", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Cost = amount;
            DialogResult = true;
        };
        buttons.Children.Add(save);
        buttons.Children.Add(new Button { Content = "Abbrechen", IsCancel = true, Margin = new Thickness(4), Padding = new Thickness(12, 6, 12, 6) });
        panel.Children.Add(buttons);
        Content = panel;
    }
}

internal sealed class PaymentWindow : Window
{
    private readonly string _connectionString;
    private readonly string _firstName;
    private readonly string _lastName;
    private readonly DataGrid _grid = new() { IsReadOnly = true, AutoGenerateColumns = true, CanUserAddRows = false, Margin = new Thickness(4) };
    private readonly TextBlock _total = new() { FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8) };
    private readonly ComboBox _method = new() { MinWidth = 140, Margin = new Thickness(4), ItemsSource = new[] { "Bargeld", "PayPal", "Sonstige" }, SelectedIndex = -1 };
    private DataTable _items = new();

    public PaymentWindow(string connectionString, string firstName, string lastName)
    {
        _connectionString = connectionString;
        _firstName = firstName;
        _lastName = lastName;
        Title = $"Offene Posten für {firstName} {lastName}";
        Width = 980;
        Height = 550;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var root = new DockPanel { Margin = new Thickness(10) };
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var add = new Button { Content = "Zusätzlichen Artikel", Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        add.Click += AddCost_Click;
        var print = new Button { Content = "Quittung drucken", Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        print.Click += Print_Click;
        actions.Children.Add(_total);
        actions.Children.Add(add);
        actions.Children.Add(print);
        DockPanel.SetDock(actions, Dock.Bottom);
        root.Children.Add(actions);
        var payment = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(4), VerticalAlignment = VerticalAlignment.Center };
        payment.Children.Add(new TextBlock { Text = "Zahlungsart", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4) });
        payment.Children.Add(_method);
        var paid = new Button { Content = "Als bezahlt markieren", Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        paid.Click += Paid_Click;
        payment.Children.Add(paid);
        DockPanel.SetDock(payment, Dock.Bottom);
        root.Children.Add(payment);
        root.Children.Add(_grid);
        Content = root;
        LoadCosts();
    }

    private void LoadCosts()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var adapter = new SqlDataAdapter("SELECT Gerätename AS Gerät, Startzeit, Endzeit, Endkosten AS Kosten, Notizen FROM Gerätenutzung WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname=@First AND Nachname=@Last", connection);
        adapter.SelectCommand!.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
        adapter.SelectCommand.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
        _items = new DataTable();
        adapter.Fill(_items);
        var total = 0m;
        foreach (DataRow row in _items.Rows)
        {
            var charge = row["Kosten"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Kosten"]);
            total += charge;
            if (string.Equals(row["Gerät"]?.ToString(), "Räumlichkeit", StringComparison.OrdinalIgnoreCase))
            {
                var elapsed = row["Startzeit"] == DBNull.Value || row["Endzeit"] == DBNull.Value ? 0 : (int)(Convert.ToDateTime(row["Endzeit"]) - Convert.ToDateTime(row["Startzeit"])).TotalMinutes;
                if (UseSubscription(connection, charge, out var notes))
                {
                    row["Kosten"] = 0m;
                    row["Notizen"] = notes;
                    total -= charge;
                }
                else if (UseCredits(connection, elapsed, charge, out notes))
                {
                    row["Kosten"] = 0m;
                    row["Notizen"] = notes;
                    total -= charge;
                }
                else row["Notizen"] = $"Die Gebühr in Höhe von {charge:F2} € für die Nutzung des Saals muss bezahlt werden.";
            }
        }
        _grid.ItemsSource = _items.DefaultView;
        _total.Text = $"Gesamt: {total.ToString("C2", CultureInfo.GetCultureInfo("de-DE"))}";
    }

    private bool UseSubscription(SqlConnection connection, decimal charge, out string notes)
    {
        using var check = new SqlCommand("SELECT AboEndDatum FROM Benutzer WHERE Vorname=@First AND Nachname=@Last", connection);
        check.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
        check.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
        var value = check.ExecuteScalar();
        if (value is not DateTime endDate || endDate < DateTime.Now) { notes = string.Empty; return false; }
        using var update = new SqlCommand("UPDATE Gerätenutzung SET Bezahlt=GETDATE(), Zahlungsmethode='Abo' WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname=@First AND Nachname=@Last AND Gerätename=N'Räumlichkeit'", connection);
        update.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
        update.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
        update.ExecuteNonQuery();
        notes = $"Die Gebühr in Höhe von {charge:F2} € für die Nutzung des Saals wird durch das Abo abgedeckt.";
        return true;
    }

    private bool UseCredits(SqlConnection connection, int minutes, decimal charge, out string notes)
    {
        var used = minutes / 30;
        using var check = new SqlCommand("SELECT Kreditpunkte FROM Benutzer WHERE Vorname=@First AND Nachname=@Last", connection);
        check.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
        check.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
        var points = Convert.ToInt32(check.ExecuteScalar() ?? 0);
        if (points == 0 || points < used) { notes = string.Empty; return false; }
        using (var updateUser = new SqlCommand("UPDATE Benutzer SET Kreditpunkte=Kreditpunkte-@Used WHERE Vorname=@First AND Nachname=@Last", connection))
        {
            updateUser.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
            updateUser.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
            updateUser.Parameters.Add("@Used", SqlDbType.Int).Value = used;
            updateUser.ExecuteNonQuery();
        }
        using (var updateCost = new SqlCommand("UPDATE Gerätenutzung SET Bezahlt=GETDATE(), Zahlungsmethode='Kreditpunkte' WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname=@First AND Nachname=@Last AND Gerätename=N'Räumlichkeit'", connection))
        {
            updateCost.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
            updateCost.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
            updateCost.ExecuteNonQuery();
        }
        notes = $"Die Gebühr in Höhe von {charge:F2} € für die Nutzung des Saals wird durch Guthabenpunkten abgedeckt.";
        return true;
    }

    private void Paid_Click(object sender, RoutedEventArgs e)
    {
        if (_method.SelectedItem is not string method)
        {
            MessageBox.Show("Bitte wählen Sie eine Zahlungsart.", "Zahlungsart erforderlich", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("UPDATE Gerätenutzung SET Bezahlt=GETDATE(), Zahlungsmethode=@Method WHERE Endzeit IS NOT NULL AND Endkosten IS NOT NULL AND Bezahlt IS NULL AND Vorname=@First AND Nachname=@Last", connection);
            command.Parameters.Add("@Method", SqlDbType.NVarChar, 100).Value = method;
            command.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
            command.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
            command.ExecuteNonQuery();
            MessageBox.Show("Offene Posten wurden als bezahlt markiert.", "Bezahlung erfolgreich", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Offene Posten konnten nicht abgeschlossen werden: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void AddCost_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new CostWindow() { Owner = this };
        if (dialog.ShowDialog() != true) return;
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("INSERT INTO Gerätenutzung (Vorname, Nachname, Gerätename, Endkosten, Notizen, Endzeit) VALUES (@First,@Last,N'Sonstiges',@Cost,@Notes,GETDATE())", connection);
            command.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
            command.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
            command.Parameters.Add("@Cost", SqlDbType.Decimal).Value = dialog.Cost;
            command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = dialog.Description;
            command.ExecuteNonQuery();
            LoadCosts();
        }
        catch (Exception ex) { MessageBox.Show($"Zusätzlicher Kostenpunkt konnte nicht gespeichert werden: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Print_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var template = Path.Combine(AppContext.BaseDirectory, "Templates", "PaymentFormTemplate.docx");
            var output = Path.Combine(AppContext.BaseDirectory, "Templates", "TempPaymentForm.docx");
            File.Copy(template, output, true);
            using var doc = new Document();
            doc.LoadFromFile(output);
            var section = doc.Sections.Count > 0 ? doc.Sections[0] : doc.AddSection();
            section.AddParagraph().AppendText($"Benutzer: {_firstName} {_lastName}\r\nDatum: {DateTime.Now:dd.MM.yyyy}\r\n{_total.Text}");
            var table = section.AddTable(true);
            table.ResetCells(_items.Rows.Count + 1, _items.Columns.Count);
            for (var c = 0; c < _items.Columns.Count; c++) table.Rows[0].Cells[c].AddParagraph().AppendText(_items.Columns[c].ColumnName);
            for (var r = 0; r < _items.Rows.Count; r++)
                for (var c = 0; c < _items.Columns.Count; c++)
                    table.Rows[r + 1].Cells[c].AddParagraph().AppendText(_items.Rows[r][c]?.ToString() ?? string.Empty);
            doc.SaveToFile(output, FileFormat.Docx);
            Process.Start(new ProcessStartInfo(output) { UseShellExecute = true });
        }
        catch (Exception ex) { MessageBox.Show($"Quittung konnte nicht erstellt werden: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
}

internal sealed class DirectDataWindow : Window
{
    private readonly string _connectionString;
    private readonly ComboBox _tables = new() { MinWidth = 250, Margin = new Thickness(4) };
    private readonly DataGrid _grid = new() { AutoGenerateColumns = true, CanUserAddRows = true, CanUserDeleteRows = true, Margin = new Thickness(4) };
    private DataTable? _data;

    public DirectDataWindow(string connectionString)
    {
        _connectionString = connectionString;
        Title = "Datenbank direkt verwalten";
        Width = 1100;
        Height = 700;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var root = new DockPanel { Margin = new Thickness(8) };
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal };
        toolbar.Children.Add(new TextBlock { Text = "Tabelle", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4) });
        _tables.SelectionChanged += (_, _) => LoadTable();
        toolbar.Children.Add(_tables);
        var save = new Button { Content = "Änderungen speichern", Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        save.Click += Save_Click;
        toolbar.Children.Add(save);
        var export = new Button { Content = "CSV exportieren", Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        export.Click += Export_Click;
        toolbar.Children.Add(export);
        DockPanel.SetDock(toolbar, Dock.Top);
        root.Children.Add(toolbar);
        root.Children.Add(_grid);
        Content = root;
        LoadTables();
    }

    private void LoadTables()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read()) _tables.Items.Add(reader.GetString(0));
        if (_tables.Items.Count > 0) _tables.SelectedIndex = 0;
    }

    private void LoadTable()
    {
        if (_tables.SelectedItem is not string table) return;
        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var adapter = new SqlDataAdapter($"SELECT * FROM [{table.Replace("]", "]]", StringComparison.Ordinal)}]", connection);
            _data = new DataTable();
            adapter.Fill(_data);
            _grid.ItemsSource = _data.DefaultView;
        }
        catch (Exception ex) { MessageBox.Show($"Tabellendaten konnten nicht geladen werden: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (_tables.SelectedItem is not string table || _data is null) return;
        try
        {
            _grid.CommitEdit(DataGridEditingUnit.Cell, true);
            _grid.CommitEdit(DataGridEditingUnit.Row, true);
            using var connection = new SqlConnection(_connectionString);
            using var adapter = new SqlDataAdapter($"SELECT * FROM [{table.Replace("]", "]]", StringComparison.Ordinal)}]", connection);
            using var builder = new SqlCommandBuilder(adapter);
            adapter.Update(_data);
            MessageBox.Show("Änderungen wurden gespeichert.", "Datenbank", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Änderungen konnten nicht gespeichert werden: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_tables.SelectedItem is not string table || _data is null) return;
        try
        {
            var directory = @"C:\CsvExport";
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, $"{table}-{DateTime.Now:yyyyMMdd}.csv");
            using var writer = new StreamWriter(path, false, System.Text.Encoding.UTF8);
            writer.WriteLine(string.Join(",", _data.Columns.Cast<DataColumn>().Select(c => Escape(c.ColumnName))));
            foreach (DataRow row in _data.Rows)
                if (row.RowState != DataRowState.Deleted)
                    writer.WriteLine(string.Join(",", row.ItemArray.Select(value => Escape(value?.ToString() ?? string.Empty))));
            MessageBox.Show($"Daten exportiert nach {path}", "Export abgeschlossen", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) { MessageBox.Show($"CSV-Export fehlgeschlagen: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private static string Escape(string value) => "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
