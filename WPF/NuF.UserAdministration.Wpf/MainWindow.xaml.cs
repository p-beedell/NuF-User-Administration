using Microsoft.Data.SqlClient;
using NuF_BenutzerAdmin;
using Spire.Doc;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Security.Principal;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace NuF.UserAdministration.Wpf;

public partial class MainWindow : Window
{
    private const string HallDevice = "Räumlichkeit";
    private static readonly string[] DeviceNames = ["Bandsäge", "Formatkreissäge", "Hobelmaschine", "Drechselbank", "Frästisch", "Shaper", "3D-Drücker", "Laserschneider", "Drehmaschine", "Fräsmaschine", "Bügelbandsäge", "Schweißgerät", HallDevice];
    private readonly string _connectionString;
    private readonly ObservableCollection<DeviceCard> _devices = [];
    private readonly Dictionary<string, BitmapSource> _deviceImages = [];
    private readonly DispatcherTimer _rfidTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private RfidProximityReader? _rfidReader;
    private LanHttpListener? _listener;
    private string? _lastUid;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private bool _loading;
    private bool _closing;

    public MainWindow()
    {
        InitializeComponent();
        _connectionString = ConfigurationManager.ConnectionStrings["NuFDatabase"]?.ConnectionString
            ?? throw new ConfigurationErrorsException("Missing connection string: NuFDatabase");
        DevicesList.ItemsSource = _devices;
        _rfidTimer.Tick += RfidTimer_Tick;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            SleepPrevention.PreventSleep();
            LoadNameLists();
            LoadMemberships();
            RefreshDevices();
            LoadActiveUsers();
            var isAdministrator = IsRunningAsAdministrator();
            DirectDataButton.Visibility = isAdministrator ? Visibility.Visible : Visibility.Collapsed;
            PushTokensButton.Visibility = isAdministrator ? Visibility.Visible : Visibility.Collapsed;
            try
            {
                _rfidReader = new RfidProximityReader();
                _rfidTimer.Start();
            }
            catch (Exception ex)
            {
                TokenHint.Text = ex.Message;
            }
            var prefix = ConfigurationManager.AppSettings["ListenerPrefix"]
                ?? throw new ConfigurationErrorsException("Missing app setting: ListenerPrefix");
            _listener = new LanHttpListener(HandleApiRequestAsync, prefix);
            _listener.Start();
            FooterStatus.Text = "Datenbank verbunden · LAN-Listener aktiv";
        }
        catch (Exception ex)
        {
            ShowError("Die Benutzerverwaltung konnte nicht vollständig gestartet werden.", ex);
            FooterStatus.Text = "Initialisierung fehlgeschlagen";
        }
    }

    private void LoadNameLists()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("SELECT DISTINCT Vorname, Nachname FROM Benutzer ORDER BY Nachname, Vorname", connection);
        using var reader = command.ExecuteReader();
        var firstNames = new SortedSet<string>(StringComparer.CurrentCultureIgnoreCase);
        var lastNames = new SortedSet<string>(StringComparer.CurrentCultureIgnoreCase);
        while (reader.Read())
        {
            firstNames.Add(reader.GetString(0));
            lastNames.Add(reader.GetString(1));
        }
        _loading = true;
        FirstNameBox.ItemsSource = firstNames.ToList();
        LastNameBox.ItemsSource = lastNames.ToList();
        _loading = false;
    }

    private void LoadMemberships()
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("SELECT Mitgliedschaftstyp FROM Mitgliedschaftstypen ORDER BY Reihenfolge", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read()) MembershipBox.Items.Add(reader.GetString(0));
        if (MembershipBox.Items.Count > 0) MembershipBox.SelectedIndex = 0;
    }

    private void Name_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_loading && IsLoaded) TryLoadSelectedUser();
    }

    private void Name_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) => TryLoadSelectedUser();

    private void TryLoadSelectedUser()
    {
        if (_loading) return;
        var first = FirstNameBox.Text.Trim();
        var last = LastNameBox.Text.Trim();
        if (first.Length == 0 || last.Length == 0 || (first == _firstName && last == _lastName)) return;
        _firstName = first;
        _lastName = last;
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT Email, Newsletter, Telefon, PLZ, Startdatum, Mitgliedschaftstyp, Notizen, Kreditpunkte, AboEndDatum FROM Benutzer WHERE Vorname=@First AND Nachname=@Last", connection);
            command.Parameters.Add("@First", SqlDbType.NVarChar, 256).Value = _firstName;
            command.Parameters.Add("@Last", SqlDbType.NVarChar, 256).Value = _lastName;
            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                ClearUserFields();
                StatusText.Text = $"Neuer Benutzer: {_firstName} {_lastName}";
                return;
            }
            _loading = true;
            EmailBox.Text = ReadText(reader, "Email");
            NewsletterBox.IsChecked = reader["Newsletter"] != DBNull.Value && Convert.ToBoolean(reader["Newsletter"]);
            PhoneBox.Text = ReadText(reader, "Telefon");
            PostalCodeBox.Text = ReadText(reader, "PLZ");
            JoinDatePicker.SelectedDate = reader["Startdatum"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(reader["Startdatum"]);
            MembershipBox.SelectedItem = ReadText(reader, "Mitgliedschaftstyp");
            NotesBox.Text = ReadText(reader, "Notizen");
            CreditsBox.Text = reader["Kreditpunkte"] == DBNull.Value ? "0" : reader["Kreditpunkte"].ToString();
            SubscriptionEndBox.Text = reader["AboEndDatum"] == DBNull.Value ? "" : Convert.ToDateTime(reader["AboEndDatum"]).ToString("dd.MM.yyyy");
            _loading = false;
            RefreshDevices();
            StatusText.Text = $"Ausgewählt: {_firstName} {_lastName}";
        }
        catch (Exception ex)
        {
            _loading = false;
            ShowError("Benutzerdaten konnten nicht geladen werden.", ex);
        }
    }

    private void ClearUserFields()
    {
        _loading = true;
        EmailBox.Clear();
        PhoneBox.Clear();
        PostalCodeBox.Clear();
        JoinDatePicker.SelectedDate = DateTime.Today;
        if (MembershipBox.Items.Count > 0) MembershipBox.SelectedIndex = 0;
        NewsletterBox.IsChecked = false;
        NotesBox.Clear();
        CreditsBox.Text = "0";
        SubscriptionEndBox.Clear();
        _loading = false;
        RefreshDevices();
    }

    private void SaveUser_Click(object sender, RoutedEventArgs e)
    {
        _firstName = FirstNameBox.Text.Trim();
        _lastName = LastNameBox.Text.Trim();
        if (_firstName.Length == 0 || _lastName.Length == 0)
        {
            MessageBox.Show("Bitte geben Sie den vollständigen Namen dieses Benutzers an.", "Eingabe erforderlich", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!string.IsNullOrWhiteSpace(EmailBox.Text) && !MailAddress.TryCreate(EmailBox.Text.Trim(), out _))
        {
            MessageBox.Show("Bitte geben Sie eine gültige E-Mail-Adresse ein.", "Ungültige E-Mail", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var exists = new SqlCommand("SELECT COUNT(*) FROM Benutzer WHERE Vorname=@First AND Nachname=@Last", connection);
            exists.Parameters.Add("@First", SqlDbType.NVarChar, 256).Value = _firstName;
            exists.Parameters.Add("@Last", SqlDbType.NVarChar, 256).Value = _lastName;
            var userExists = Convert.ToInt32(exists.ExecuteScalar()) > 0;
            if (!userExists && MessageBox.Show($"Benutzer '{_firstName} {_lastName}' existiert nicht. Möchten Sie einen neuen Benutzer erstellen?", "Neuer Benutzer", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;
            var sql = userExists
                ? "UPDATE Benutzer SET Email=@Email, Newsletter=@Newsletter, Telefon=@Phone, PLZ=@PostalCode, Startdatum=@StartDate, Mitgliedschaftstyp=@Membership, Notizen=@Notes WHERE Vorname=@First AND Nachname=@Last"
                : "INSERT INTO Benutzer (Vorname, Nachname, Email, Newsletter, Telefon, PLZ, Startdatum, Mitgliedschaftstyp, Notizen) VALUES (@First,@Last,@Email,@Newsletter,@Phone,@PostalCode,@StartDate,@Membership,@Notes)";
            using var command = new SqlCommand(sql, connection);
            AddUserParameters(command);
            command.ExecuteNonQuery();
            var savedFirstName = _firstName;
            var savedLastName = _lastName;
            LoadNameLists();
            _firstName = string.Empty;
            _lastName = string.Empty;
            _loading = true;
            FirstNameBox.Text = savedFirstName;
            LastNameBox.Text = savedLastName;
            _loading = false;
            TryLoadSelectedUser();
            StatusText.Text = userExists ? "Benutzer aktualisiert." : "Benutzer erstellt.";
            MessageBox.Show(userExists ? "Benutzerdaten wurden aktualisiert." : "Benutzer wurde erstellt.", "Benutzerverwaltung", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) { ShowError("Benutzer konnte nicht gespeichert werden.", ex); }
    }

    private void AddUserParameters(SqlCommand command)
    {
        command.Parameters.Add("@First", SqlDbType.NVarChar, 256).Value = _firstName;
        command.Parameters.Add("@Last", SqlDbType.NVarChar, 256).Value = _lastName;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = string.IsNullOrWhiteSpace(EmailBox.Text) ? "k.A." : EmailBox.Text.Trim();
        command.Parameters.Add("@Newsletter", SqlDbType.Bit).Value = NewsletterBox.IsChecked == true;
        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 256).Value = string.IsNullOrWhiteSpace(PhoneBox.Text) ? "k.A." : PhoneBox.Text.Trim();
        command.Parameters.Add("@PostalCode", SqlDbType.NVarChar, 256).Value = string.IsNullOrWhiteSpace(PostalCodeBox.Text) ? "k.A." : PostalCodeBox.Text.Trim();
        command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = JoinDatePicker.SelectedDate ?? DateTime.Today;
        command.Parameters.Add("@Membership", SqlDbType.NVarChar, 256).Value = MembershipBox.SelectedItem?.ToString() ?? "Kein Mitgliedschaft";
        command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = NotesBox.Text.Trim();
    }

    private void RefreshDevices()
    {
        _devices.Clear();
        foreach (var name in DeviceNames)
        {
            bool? allowed = string.IsNullOrEmpty(_firstName) ? null : IsAllowed(name, _firstName, _lastName);
            var path = Path.Combine(AppContext.BaseDirectory, "DeviceImages", name + ".png");
            _devices.Add(new DeviceCard(name, File.Exists(path) ? GetDeviceImage(path) : null, allowed));
        }
    }

    private BitmapSource GetDeviceImage(string path)
    {
        if (_deviceImages.TryGetValue(path, out var cached)) return cached;
        var image = new BitmapImage(new Uri(path));
        var converted = new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0);
        var stride = checked(converted.PixelWidth * 4);
        var pixels = new byte[checked(stride * converted.PixelHeight)];
        converted.CopyPixels(pixels, stride, 0);
        for (var index = 0; index < pixels.Length; index += 4)
        {
            if (pixels[index] == 255 && pixels[index + 1] == 255 && pixels[index + 2] == 255)
                pixels[index + 3] = 0;
        }
        var transparent = BitmapSource.Create(converted.PixelWidth, converted.PixelHeight, converted.DpiX, converted.DpiY, PixelFormats.Bgra32, null, pixels, stride);
        transparent.Freeze();
        _deviceImages.Add(path, transparent);
        return transparent;
    }

    private bool IsAllowed(string device, string firstName, string lastName)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("EXEC IstBenutzerAufDemGerätZugelassen @Vorname, @Nachname, @Gerätename", connection);
        command.Parameters.Add("@Vorname", SqlDbType.NVarChar, 256).Value = firstName;
        command.Parameters.Add("@Nachname", SqlDbType.NVarChar, 256).Value = lastName;
        command.Parameters.Add("@Gerätename", SqlDbType.NVarChar, 256).Value = device;
        var result = command.ExecuteScalar();
        return result is not null and not DBNull && Convert.ToInt32(result) > 0;
    }

    private void Device_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string device } || string.IsNullOrWhiteSpace(_firstName) || string.IsNullOrWhiteSpace(_lastName)) return;
        try
        {
            if (IsAllowed(device, _firstName, _lastName)) return;
            if (MessageBox.Show("Möchten Sie die Einweisung für dieses Gerät dokumentieren?", device, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            var dialog = new TrainingWindow(_connectionString, _firstName, _lastName, device) { Owner = this };
            if (dialog.ShowDialog() == true) RefreshDevices();
        }
        catch (Exception ex) { ShowError("Geräteberechtigung konnte nicht geprüft werden.", ex); }
    }

    private void LoadActiveUsers()
    {
        ActiveUsersList.Items.Clear();
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("SELECT Vorname, Nachname FROM Benutzer WHERE TokenId IS NOT NULL ORDER BY Nachname, Vorname", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read()) ActiveUsersList.Items.Add($"{reader.GetString(0)} {reader.GetString(1)}");
    }

    private void RfidTimer_Tick(object? sender, EventArgs e)
    {
        if (_rfidReader is null) return;
        if (!_rfidReader.TryReadUid(out var token, out var status))
        {
            _lastUid = null;
            RfidStatus.Text = status ?? "Kein Token erkannt";
            return;
        }
        if (token is null || token == _lastUid) return;
        _lastUid = token;
        RfidStatus.Text = token;
        ProcessToken(token);
    }

    private void ProcessToken(string token)
    {
        try
        {
            var user = GetUserWithToken(token);
            if (string.IsNullOrEmpty(user.FirstName) || string.IsNullOrEmpty(user.LastName))
            {
                _firstName = FirstNameBox.Text.Trim();
                _lastName = LastNameBox.Text.Trim();
                if (_firstName.Length == 0 || _lastName.Length == 0)
                {
                    TokenHint.Text = "Unbekannter Token — bitte zuerst einen Benutzer auswählen.";
                    return;
                }
                if (!IsAllowed(HallDevice, _firstName, _lastName))
                {
                    TokenHint.Text = "Zugang verweigert: Für die Halle ist eine Einweisung erforderlich.";
                    return;
                }
                using var connection = new SqlConnection(_connectionString);
                connection.Open();
                using (var check = new SqlCommand("SELECT COUNT(*) FROM Benutzer WHERE Vorname=@First AND Nachname=@Last AND TokenId IS NOT NULL", connection))
                {
                    check.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
                    check.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
                    if (Convert.ToInt32(check.ExecuteScalar()) > 0) throw new InvalidOperationException("Dieser Benutzer hat bereits einen Token.");
                }
                using (var assign = new SqlCommand("EXEC TokenZuordnen @First, @Last, @TokenId", connection))
                {
                    assign.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
                    assign.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
                    assign.Parameters.Add("@TokenId", SqlDbType.NVarChar, 100).Value = token;
                    assign.ExecuteNonQuery();
                }
                using (var start = new SqlCommand("EXEC GeräteNutzungStarten @TokenId, @Device", connection))
                {
                    start.Parameters.Add("@TokenId", SqlDbType.NVarChar, 100).Value = token;
                    start.Parameters.Add("@Device", SqlDbType.NVarChar, 100).Value = HallDevice;
                    start.ExecuteNonQuery();
                }
                ActiveUsersList.Items.Add($"{_firstName} {_lastName}");
                TokenHint.Text = $"Token zugewiesen an {_firstName} {_lastName}.";
                return;
            }
            TokenHint.Text = $"Token erkannt: {user.FirstName} {user.LastName}; Sitzung wird beendet.";
            EndUserSession(token, user.FirstName, user.LastName);
            ActiveUsersList.Items.Remove($"{user.FirstName} {user.LastName}");
            var payment = new PaymentWindow(_connectionString, user.FirstName, user.LastName) { Owner = this };
            payment.ShowDialog();
            TryLoadSelectedUser();
        }
        catch (Exception ex) { ShowError("RFID-Token konnte nicht verarbeitet werden.", ex); }
    }

    private (string FirstName, string LastName) GetUserWithToken(string token)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("SELECT Vorname, Nachname FROM Benutzer WHERE TokenId=@TokenId", connection);
        command.Parameters.Add("@TokenId", SqlDbType.NVarChar, 100).Value = token;
        using var reader = command.ExecuteReader();
        return reader.Read() ? (reader.GetString(0), reader.GetString(1)) : (string.Empty, string.Empty);
    }

    private void EndUserSession(string token, string firstName, string lastName)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using (var command = new SqlCommand("SELECT Gerätename FROM Gerätenutzung WHERE Gerätename<>@Hall AND Vorname=@First AND Nachname=@Last AND Endzeit IS NULL", connection))
        {
            command.Parameters.Add("@Hall", SqlDbType.NVarChar, 100).Value = HallDevice;
            command.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = firstName;
            command.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = lastName;
            using var reader = command.ExecuteReader();
            var active = new List<string>();
            while (reader.Read()) active.Add(reader.GetString(0));
            reader.Close();
            foreach (var device in active) EndDeviceSession(connection, token, device);
        }
        EndDeviceSession(connection, token, HallDevice);
        using var release = new SqlCommand("EXEC TokenFreigeben @TokenId", connection);
        release.Parameters.Add("@TokenId", SqlDbType.NVarChar, 100).Value = token;
        release.ExecuteNonQuery();
    }

    private static void EndDeviceSession(SqlConnection connection, string token, string device)
    {
        using var command = new SqlCommand("EXEC GeräteNutzungBeenden @TokenId, @Device", connection);
        command.Parameters.Add("@TokenId", SqlDbType.NVarChar, 100).Value = token;
        command.Parameters.Add("@Device", SqlDbType.NVarChar, 100).Value = device;
        command.ExecuteNonQuery();
    }

    private Task<ApiResponse> HandleApiRequestAsync(ApiRequest request) => Dispatcher.InvokeAsync(() => HandleApiRequest(request)).Task;

    private ApiResponse HandleApiRequest(ApiRequest request)
    {
        if (request.TokenId is null || string.IsNullOrWhiteSpace(request.Device))
            return new ApiResponse(HttpStatusCode.BadRequest, new { error = "Token-ID and Gerät are required." });
        try
        {
            return request.Action switch
            {
                "Zugangsanfrage" => HandleAccessRequest(request),
                "Zugangsbeendigung" => HandleAccessTermination(request),
                "Jobbuchung" => HandleJobBooking(request),
                _ => new ApiResponse(HttpStatusCode.BadRequest, new { error = $"Unknown Aktion: {request.Action}" })
            };
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return new ApiResponse(HttpStatusCode.InternalServerError, new { error = ex.Message });
        }
    }

    private ApiResponse HandleAccessRequest(ApiRequest request)
    {
        var user = GetUserWithToken(request.TokenId!);
        if (string.IsNullOrWhiteSpace(user.FirstName)) return new ApiResponse(HttpStatusCode.BadRequest, new { Aktion = "Zugang verweigert - Token unbekannt" });
        if (!IsAllowed(request.Device!, user.FirstName, user.LastName)) return new ApiResponse(HttpStatusCode.Forbidden, new { Aktion = "Zugang verweigert", Vorname = user.FirstName, Nachname = user.LastName });
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var command = new SqlCommand("EXEC GeräteNutzungStarten @TokenId, @Device", connection);
        command.Parameters.Add("@TokenId", SqlDbType.NVarChar, 100).Value = request.TokenId;
        command.Parameters.Add("@Device", SqlDbType.NVarChar, 100).Value = request.Device;
        command.ExecuteNonQuery();
        Dispatcher.Invoke(() => SetActiveDevice(user.FirstName, user.LastName, request.Device!));
        return new ApiResponse(HttpStatusCode.OK, new { Aktion = "Zugang gestattet", Vorname = user.FirstName, Nachname = user.LastName });
    }

    private ApiResponse HandleAccessTermination(ApiRequest request)
    {
        var user = GetUserWithToken(request.TokenId!);
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        EndDeviceSession(connection, request.TokenId!, request.Device!);
        Dispatcher.Invoke(() => SetActiveDevice(user.FirstName, user.LastName, request.Device!, false));
        return new ApiResponse(HttpStatusCode.OK, new { Aktion = "Zugang beendet", Vorname = user.FirstName, Nachname = user.LastName });
    }

    private ApiResponse HandleJobBooking(ApiRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Activity) || request.Minutes <= 0)
            return new ApiResponse(HttpStatusCode.BadRequest, new { error = "Eine einzelne Aktivität und eine positive Dauer sind erforderlich." });
        var user = GetUserWithToken(request.TokenId!);
        if (user.FirstName.Length == 0) return new ApiResponse(HttpStatusCode.BadRequest, new { error = "Die Token-ID ist keinem Benutzer zugeordnet." });
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        decimal cost;
        int interval;
        using (var fee = new SqlCommand("SELECT Kostenwert, Kostenintervall FROM Gebühren WHERE Gebührname=@Activity", connection))
        {
            fee.Parameters.Add("@Activity", SqlDbType.NVarChar, 100).Value = request.Activity.Trim();
            using var reader = fee.ExecuteReader();
            if (!reader.Read()) return new ApiResponse(HttpStatusCode.BadRequest, new { error = "Für die ausgewählte Aktivität wurde keine Gebühr festgelegt." });
            cost = reader.GetDecimal(0);
            interval = reader.GetInt32(1);
        }
        if (interval <= 0) throw new InvalidOperationException("Das Gebührenintervall muss positiv sein.");
        var total = decimal.Round(cost * request.Minutes / interval, 2, MidpointRounding.AwayFromZero);
        using var transaction = connection.BeginTransaction();
        using var update = new SqlCommand("UPDATE Gerätenutzung SET Endzeit=@EndTime, Endkosten=@Total, Notizen=@Notes WHERE Vorname=@First AND Nachname=@Last AND Gerätename=@Device AND Endzeit IS NULL AND Bezahlt IS NULL; SELECT @@ROWCOUNT;", connection, transaction);
        update.Parameters.Add("@EndTime", SqlDbType.DateTime2).Value = DateTime.Now.AddMinutes((double)request.Minutes);
        update.Parameters.Add("@Total", SqlDbType.Decimal).Value = total;
        update.Parameters["@Total"].Precision = 10;
        update.Parameters["@Total"].Scale = 2;
        update.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = $"{request.Activity.Trim()}: {request.Minutes} Min. ({cost} € je {interval} Min.)";
        update.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = user.FirstName;
        update.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = user.LastName;
        update.Parameters.Add("@Device", SqlDbType.NVarChar, 100).Value = request.Device;
        var rows = Convert.ToInt32(update.ExecuteScalar());
        if (rows != 1)
        {
            transaction.Rollback();
            return new ApiResponse(rows == 0 ? HttpStatusCode.Conflict : HttpStatusCode.InternalServerError, new { error = "Es wurde keine eindeutige offene Gerätesitzung gefunden." });
        }
        transaction.Commit();
        Dispatcher.Invoke(() => SetActiveDevice(user.FirstName, user.LastName, request.Device!, false));
        return new ApiResponse(HttpStatusCode.OK, new { Aktion = "Arbeit gespeichert", Aktivität = request.Activity.Trim(), Dauer = request.Minutes, Kosten = total });
    }

    private void SetActiveDevice(string firstName, string lastName, string device, bool active = true)
    {
        var name = $"{firstName} {lastName}".Trim();
        for (var index = 0; index < ActiveUsersList.Items.Count; index++)
        {
            var current = ActiveUsersList.Items[index]?.ToString() ?? string.Empty;
            if (current.Equals(name, StringComparison.OrdinalIgnoreCase) || current.StartsWith(name + " - ", StringComparison.OrdinalIgnoreCase))
            {
                if (!active) ActiveUsersList.Items[index] = name;
                else ActiveUsersList.Items[index] = $"{name} - {device}";
                return;
            }
        }
        if (active) ActiveUsersList.Items.Add($"{name} - {device}");
    }

    private async void BuyCredits_Click(object sender, RoutedEventArgs e) => await AddCostAsync("Kaufkreditpunkte", "20 Kreditpunkte - je 1/2 Stunde", ConfigurationManager.AppSettings["10-erKarte"] ?? "45,00");

    private async void BuySubscription_Click(object sender, RoutedEventArgs e) => await AddCostAsync("Kauf Abo (6 Monate)", $"Abo kaufen bis {DateTime.Now.AddMonths(6):dd.MM.yyyy} (6 Monate)", ConfigurationManager.AppSettings["AboPreis6Monate"] ?? "180,00");

    private async Task AddCostAsync(string action, string description, string? defaultPrice = null)
    {
        if (!EnsureSelectedUser()) return;
        var dialog = new CostWindow(description, defaultPrice) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
            using (var insert = new SqlCommand("INSERT INTO Gerätenutzung (Vorname, Nachname, Gerätename, Endkosten, Notizen, Endzeit) VALUES (@First,@Last,N'Sonstiges',@Cost,@Description,@EndTime)", connection, transaction))
            {
                insert.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
                insert.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
                insert.Parameters.Add("@Cost", SqlDbType.Decimal).Value = dialog.Cost;
                insert.Parameters["@Cost"].Precision = 10;
                insert.Parameters["@Cost"].Scale = 2;
                insert.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = dialog.Description;
                insert.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = DateTime.Now;
                await insert.ExecuteNonQueryAsync();
            }
            if (action == "Kaufkreditpunkte")
            {
                using var update = new SqlCommand("UPDATE Benutzer SET Kreditpunkte=10 WHERE Vorname=@First AND Nachname=@Last", connection, transaction);
                update.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
                update.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
                await update.ExecuteNonQueryAsync();
            }
            else if (action == "Kauf Abo (6 Monate)")
            {
                using var update = new SqlCommand("UPDATE Benutzer SET AboEndDatum=@EndDate WHERE Vorname=@First AND Nachname=@Last", connection, transaction);
                update.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
                update.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
                update.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = DateTime.Now.AddMonths(6);
                await update.ExecuteNonQueryAsync();
            }
            await transaction.CommitAsync();
            TryLoadSelectedUser();
        }
        catch (Exception ex) { ShowError("Kosten konnten nicht gespeichert werden.", ex); }
    }

    private bool EnsureSelectedUser()
    {
        _firstName = FirstNameBox.Text.Trim();
        _lastName = LastNameBox.Text.Trim();
        if (_firstName.Length == 0 || _lastName.Length == 0)
        {
            MessageBox.Show("Bitte wählen Sie zuerst einen Benutzer aus.", "Benutzer auswählen", MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT COUNT(*) FROM Benutzer WHERE Vorname=@First AND Nachname=@Last", connection);
            command.Parameters.Add("@First", SqlDbType.NVarChar, 256).Value = _firstName;
            command.Parameters.Add("@Last", SqlDbType.NVarChar, 256).Value = _lastName;
            if (Convert.ToInt32(command.ExecuteScalar()) > 0) return true;
            MessageBox.Show("Bitte wählen Sie einen bereits registrierten Benutzer aus.", "Benutzer nicht gefunden", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) { ShowError("Benutzer konnte nicht geprüft werden.", ex); }
        return false;
    }

    private void Payments_Click(object sender, RoutedEventArgs e)
    {
        if (!EnsureSelectedUser()) return;
        new PaymentWindow(_connectionString, _firstName, _lastName) { Owner = this }.ShowDialog();
        TryLoadSelectedUser();
    }

    private void PrintUser_Click(object sender, RoutedEventArgs e)
    {
        if (!EnsureSelectedUser()) return;
        try
        {
            var values = new Dictionary<string, string>
            {
                ["Vorname"] = _firstName, ["Nachname"] = _lastName, ["Email"] = EmailBox.Text,
                ["Newsletter"] = NewsletterBox.IsChecked == true ? "Ja" : "Nein", ["Telefon"] = PhoneBox.Text,
                ["PLZ"] = PostalCodeBox.Text, ["Startdatum"] = (JoinDatePicker.SelectedDate ?? DateTime.Today).ToString("dd.MM.yyyy"),
                ["Mitgliedschaftstyp"] = MembershipBox.SelectedItem?.ToString() ?? "Kein Mitgliedschaft", ["Notizen"] = NotesBox.Text
            };
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT Gerätename, Schulungsdatum, Ausbilder FROM BenutzerGeräteschulung (@First, @Last)", connection);
            command.Parameters.Add("@First", SqlDbType.NVarChar, 100).Value = _firstName;
            command.Parameters.Add("@Last", SqlDbType.NVarChar, 100).Value = _lastName;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var device = ReadText(reader, "Gerätename");
                values[$"{device}_Datum"] = reader["Schulungsdatum"] == DBNull.Value ? "" : Convert.ToDateTime(reader["Schulungsdatum"]).ToString("dd.MM.yyyy");
                values[$"{device}_Ausbilder"] = ReadText(reader, "Ausbilder");
            }
            var template = Path.Combine(AppContext.BaseDirectory, "Templates", "RegistrationFormTemplate.docx");
            var output = Path.Combine(AppContext.BaseDirectory, "Templates", "TempRegistrationForm.docx");
            File.Copy(template, output, true);
            using var document = new Document();
            document.LoadFromFile(output);
            foreach (var pair in values) document.Replace("{{" + pair.Key + "}}", pair.Value, true, true);
            document.SaveToFile(output, FileFormat.Docx);
            Process.Start(new ProcessStartInfo(output) { UseShellExecute = true });
        }
        catch (Exception ex) { ShowError("Registrierungsformular konnte nicht erstellt werden.", ex); }
    }

    private void DirectData_Click(object sender, RoutedEventArgs e)
    {
        if (!IsRunningAsAdministrator()) return;
        new DirectDataWindow(_connectionString) { Owner = this }.ShowDialog();
    }

    private async void PushTokens_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var results = await new MasterTokenPusher(_connectionString).PushAsync();
            MessageBox.Show(results.Count == 0 ? "Keine Zugangspunkte mit ESP32-Adresse gefunden." : string.Join(Environment.NewLine, results), "Master-Tokens", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) { ShowError("Master-Tokens konnten nicht gesendet werden.", ex); }
    }

    private void Help_Click(object sender, RoutedEventArgs e)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Templates", "UserGuide.docx");
        try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Exception ex) { ShowError("Benutzerhandbuch konnte nicht geöffnet werden.", ex); }
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_closing) return;
        _closing = true;
        _rfidTimer.Stop();
        _rfidReader?.Dispose();
        _listener?.Dispose();
        try
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            var sessions = new List<(string Device, string Token)>();
            using (var command = new SqlCommand("SELECT Gerätename, TokenId FROM Gerätenutzung JOIN Benutzer ON Gerätenutzung.Vorname=Benutzer.Vorname AND Gerätenutzung.Nachname=Benutzer.Nachname WHERE Endzeit IS NULL", connection))
            using (var reader = command.ExecuteReader())
                while (reader.Read()) sessions.Add((reader.GetString(0), reader.GetString(1)));
            foreach (var session in sessions) EndDeviceSession(connection, session.Token, session.Device);
        }
        catch (Exception ex) { ShowError("Offene Sitzungen konnten beim Beenden nicht geschlossen werden.", ex); }
        finally { SleepPrevention.AllowSleep(); }
    }

    private static bool IsRunningAsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static string ReadText(IDataRecord reader, string name) => reader[name] == DBNull.Value ? string.Empty : reader[name].ToString() ?? string.Empty;

    private static void ShowError(string message, Exception exception) => MessageBox.Show($"{message}\n{exception.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
}

internal sealed record DeviceCard(string Name, BitmapSource? Image, bool? IsAllowed)
{
    public ImageSource? ImagePath => Image;
    public Brush PermissionBrush => IsAllowed is null ? Brushes.White : IsAllowed.Value ? Brushes.LimeGreen : Brushes.LightCoral;
    public int Row => Name is "Laserschneider" or "Drehmaschine" or "Fräsmaschine" or "Bügelbandsäge" or "Schweißgerät" or "Räumlichkeit" ? 1 : 0;
    public int Column => Name switch
    {
        "Formatkreissäge" or "Laserschneider" => 0,
        "Bandsäge" or "Drehmaschine" => 1,
        "Hobelmaschine" or "Fräsmaschine" => 2,
        "Drechselbank" or "Bügelbandsäge" => 3,
        "Frästisch" or "Schweißgerät" => 4,
        "Shaper" => 5,
        "3D-Drücker" or "Räumlichkeit" => 6,
        _ => throw new InvalidOperationException($"Unbekanntes Gerät: {Name}")
    };
}