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
        Title = "Dokumentieren Sie die Einweisung eines neuen Geräts.";
        SizeToContent = SizeToContent.WidthAndHeight;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var canvas = new Canvas { Width = 369, Height = 235, Background = SystemColors.ControlBrush };
        Place(canvas, new TextBlock { Text = "Vorname" }, 12, 15, 80, 23);
        Place(canvas, new TextBox { Text = firstName, IsReadOnly = true }, 98, 13, 262, 23);
        Place(canvas, new TextBlock { Text = "Nachname" }, 12, 49, 80, 23);
        Place(canvas, new TextBox { Text = lastName, IsReadOnly = true }, 98, 44, 262, 23);
        Place(canvas, new TextBlock { Text = "Gerät" }, 12, 83, 80, 23);
        Place(canvas, new TextBox { Text = device, IsReadOnly = true }, 98, 76, 262, 23);
        Place(canvas, new TextBlock { Text = "Ausbilder" }, 12, 111, 80, 23);
        Place(canvas, _trainer, 98, 107, 262, 23);
        Place(canvas, new TextBlock { Text = "Schulungsdatum" }, 12, 156, 100, 23);
        Place(canvas, _date, 115, 150, 136, 25);
        Place(canvas, new TextBlock { Text = "Vergessen Sie nicht, die Unterschriften auf dem Anmeldeformular zu erfassen.", TextWrapping = TextWrapping.Wrap }, 12, 187, 240, 40);
        var save = new Button { Content = "Speichern", IsDefault = true };
        save.Click += Save_Click;
        Place(canvas, save, 269, 168, 91, 28);
        Place(canvas, new Button { Content = "Abbrechen", IsCancel = true }, 269, 200, 91, 27);
        Content = canvas;
    }

    private static void Place(Canvas canvas, FrameworkElement element, double x, double y, double width, double height)
    {
        element.Width = width;
        element.Height = height;
        Canvas.SetLeft(element, x);
        Canvas.SetTop(element, y);
        canvas.Children.Add(element);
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
        Title = "Einen weiteren Kostenpunkt hinzufügen";
        SizeToContent = SizeToContent.WidthAndHeight;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        _description.Text = description;
        _cost.Text = cost ?? "0,00";
        var panel = new Grid { Width = 523, Height = 206, Background = SystemColors.ControlBrush };
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(27) });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(126) });
        panel.RowDefinitions.Add(new RowDefinition());
        panel.Children.Add(new TextBlock { Text = "Beschreibung: z.B. verbrauchte Materialien oder Schulungsgebühren", Margin = new Thickness(12, 8, 0, 0) });
        _description.Margin = new Thickness(12, 0, 12, 0);
        Grid.SetRow(_description, 1);
        panel.Children.Add(_description);
        var bottom = new DockPanel { Margin = new Thickness(12, 8, 12, 8) };
        Grid.SetRow(bottom, 2);
        panel.Children.Add(bottom);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var save = new Button { Content = "Fertig", IsDefault = true, Margin = new Thickness(4, 0, 4, 0), Padding = new Thickness(12, 4, 12, 4) };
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
        buttons.Children.Add(new Button { Content = "Abbrechen", IsCancel = true, Margin = new Thickness(4, 0, 0, 0), Padding = new Thickness(8, 4, 8, 4) });
        DockPanel.SetDock(buttons, Dock.Right);
        bottom.Children.Add(buttons);
        bottom.Children.Add(new TextBlock { Text = "Rechnung:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
        _cost.Width = 88;
        _cost.FontSize = 16;
        bottom.Children.Add(_cost);
        bottom.Children.Add(new TextBlock { Text = "Euro", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 0) });
        Content = panel;
    }
}

internal sealed class PaymentWindow : Window
{
    private readonly string _connectionString;
    private readonly string _firstName;
    private readonly string _lastName;
    private readonly DataGrid _grid = new() { IsReadOnly = true, AutoGenerateColumns = true, CanUserAddRows = false };
    private readonly TextBlock _total = new() { FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Right };
    private readonly ListBox _method = new() { ItemsSource = new[] { "Bargeld", "PayPal", "Sonstige" }, SelectedIndex = -1 };
    private DataTable _items = new();

    public PaymentWindow(string connectionString, string firstName, string lastName)
    {
        _connectionString = connectionString;
        _firstName = firstName;
        _lastName = lastName;
        Title = "Rechnung und Bezahlung erfassen";
        SizeToContent = SizeToContent.WidthAndHeight;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var root = new Grid { Width = 516, Height = 362, Background = SystemColors.ControlBrush };
        var charges = new GroupBox { Header = $"Offene Posten für {firstName} {lastName}", Content = _grid, Margin = new Thickness(12, 12, 121, 67) };
        root.Children.Add(charges);
        var add = new Button { Content = new TextBlock { Text = "Zusätzlichen Artikel einfügen", TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center }, Width = 107, Height = 65, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(401, 30, 0, 0) };
        add.Click += AddCost_Click;
        root.Children.Add(add);
        var print = new Button { Content = new TextBlock { Text = "Quittung drucken", TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center }, Width = 107, Height = 52, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(401, 144, 0, 0) };
        print.Click += Print_Click;
        root.Children.Add(print);
        root.Children.Add(new GroupBox { Header = "Gesamtsumme", Content = _total, Width = 106, Height = 49, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(402, 246, 0, 0) });
        root.Children.Add(new TextBlock { Text = "Zahlungsart", HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(15, 321, 0, 0) });
        _method.Width = 302;
        _method.Height = 49;
        _method.HorizontalAlignment = HorizontalAlignment.Left;
        _method.VerticalAlignment = VerticalAlignment.Top;
        _method.Margin = new Thickness(90, 301, 0, 0);
        root.Children.Add(_method);
        var paid = new Button { Content = "Bezahlt", Width = 107, Height = 49, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(401, 301, 0, 0) };
        paid.Click += Paid_Click;
        root.Children.Add(paid);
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
        Title = "DataDirect";
        Width = 1100;
        Height = 700;
        MinWidth = 700;
        MinHeight = 400;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var root = new DockPanel();
        var toolbar = new Grid { Margin = new Thickness(8) };
        toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        toolbar.ColumnDefinitions.Add(new ColumnDefinition());
        toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var export = new Button { Content = "CSV exportieren", Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        export.Click += Export_Click;
        toolbar.Children.Add(export);
        var label = new TextBlock { Text = "Tabelle", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 4, 4, 4) };
        Grid.SetColumn(label, 1);
        toolbar.Children.Add(label);
        _tables.SelectionChanged += (_, _) => LoadTable();
        Grid.SetColumn(_tables, 2);
        toolbar.Children.Add(_tables);
        var save = new Button { Content = "Änderungen speichern", Margin = new Thickness(4), Padding = new Thickness(10, 6, 10, 6) };
        save.Click += Save_Click;
        Grid.SetColumn(save, 3);
        toolbar.Children.Add(save);
        var controls = new GroupBox { Header = "Select a table to show the content", Content = toolbar };
        DockPanel.SetDock(controls, Dock.Bottom);
        root.Children.Add(controls);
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
