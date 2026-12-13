using Microsoft.Data.SqlClient;
using Spire.Doc;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Security.Principal;

namespace NuF_User_Administration {
    public partial class MainForm : Form {
        private readonly string _connectionString = GetConnectionString();
        // Get the connection string from the configuration file, throw an exception if it's missing
        private static string GetConnectionString() {
            return ConfigurationManager.ConnectionStrings["NuFDatabase"]?.ConnectionString ?? throw new ConfigurationErrorsException("Missing connection string: NuFDatabase");
        }
        // Variables to hold the current user's first and last name for tracking purposes
        private string _firstName = string.Empty; // Initialize firstName to an empty string
        private string _lastName = string.Empty; // Initialize lastName to an empty string	
        private readonly ToolTip _deviceToolTip = new ToolTip();
        // HTTP listener for LAN communication
        private LanHttpListener? _listener;
        // RFID proximity reader for reading RFID tags
        private RfidProximityReader? _rfidReader;
        // Variable to hold the last processed RFID UID to avoid duplicate processing
        private string? _lastProcessedUid;
        // Device name used for the hall (Räumlichkeit) check-in/check-out
        private const string HallDevice = "Räumlichkeit";

        // Constructor for the form, initializes components and sets up the Load event handler
        public MainForm() {
            InitializeComponent();
            try {
                _rfidReader = new RfidProximityReader();
                rfidTimer.Start();
            }
            catch (Exception ex) {
                tbRfidId.Text = ex.Message;
            }
            Load += MainForm_Load; // Load table list after initialization
            Shown += MainForm_Shown; // Start the HTTP listener after the form is shown
            FormClosing += MainForm_FormClosing; // Allow sleep when form is closing
        }

        // Event handler for the form closing event, checks for active device usage sessions and ends them, allows the PC to sleep again
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e) {
            // Check if any user has any active device usage sessions on devices including the hall device, and if so, end those sessions
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var devices = new List<(string DeviceName, string TokenId)>();
            using (var cmdCheck = new SqlCommand(
                    "SELECT Gerätename, TokenId " +
                    "FROM Gerätenutzung " +
                    "JOIN Benutzer ON Gerätenutzung.Vorname = Benutzer.Vorname AND Gerätenutzung.Nachname = Benutzer.Nachname " +
                    "WHERE Endzeit IS NULL", conn)) {
                using (var openSessions = cmdCheck.ExecuteReader()) {
                    while (openSessions.Read()) {
                        devices.Add((
                            openSessions["Gerätename"].ToString() ?? string.Empty,
                            openSessions["TokenId"].ToString() ?? string.Empty
                        ));
                    }
                }
            }
            foreach (var device in devices) {
                MessageBox.Show($"Offene Sitzung auf Gerät: {device.DeviceName} wird jetzt beendet.", "Info - noch offene Sitzung!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                using (var cmdExec = new SqlCommand(
                    "EXEC GeräteNutzungBeenden @TokenId, @OpenDevice", conn)) {
                    cmdExec.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = device.TokenId });
                    cmdExec.Parameters.Add(new SqlParameter("@OpenDevice", SqlDbType.NVarChar, 100) { Value = device.DeviceName });
                    cmdExec.ExecuteNonQuery();
                }
            }

            // Allow the PC to sleep again when the application closes
            rfidTimer.Stop();
            _rfidReader?.Dispose();
            SleepPrevention.AllowSleep();
        }

        // Event handler for the Help button click event, opens the User Guide in Word
        private void MainForm_HelpButtonClicked(object sender, System.ComponentModel.CancelEventArgs e) {
            // open the User Guide in Word where it can be printed or saved as PDF
            string outputPath = @".\Templates\UserGuide.docx";
            Process.Start(new ProcessStartInfo(outputPath) { UseShellExecute = true });
        }

        // Timer tick event handler for RFID reading, updates the RFID ID textbox with the read UID or status message
        private void rfidTimer_Tick(object? sender, EventArgs e) {
            if (_rfidReader is null) {
                return;
            }
            if (_rfidReader.TryReadUid(out string? tokenId, out string? status)) {
                if (tokenId != _lastProcessedUid) {
                    _lastProcessedUid = tokenId;
                    tbRfidId.Text = tokenId;
                    UserCheckinOrCheckout(tokenId); // Handle check-in/check-out
                }
            }
            else {
                _lastProcessedUid = null;
                tbRfidId.Text = status ?? "Kein Token erkannt";
                tbRfidId.BackColor = Color.White;
            }
        }

        // Handle user check-in or check-out based on the RFID token ID, updating the UI and database accordingly
        private void UserCheckinOrCheckout(string? tokenId) {
            try {
                if (string.IsNullOrEmpty(tokenId)) return;
                // Check if the UID is associated with a user in the database
                var (firstName, lastName) = GetUserWithTokenDetails(tokenId);
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName)) {
                    if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName)) { // no user selected but new token detected
                        tbRfidId.Text = "Benutzer auswählen zum Einchecken";
                        tbRfidId.BackColor = Color.LightCoral; // Red for unknown token
                        return; // no user selected, do nothing
                    }
                    else { // user selected but token unknown, assign token to user
                        if (!IsTheUserAllowedToUseTheDevice(HallDevice, _firstName, _lastName)) {
                            tbRfidId.Text = "Zugang verweigert: Hat der Nutzer die obligatorische Einführung in unsere Workshops absolviert?";
                            tbRfidId.BackColor = Color.LightCoral; // Red for unknown token
                            return;
                        }
                        if (AssignTokenToUser(tokenId)) {
                            AddUserWithTokenToList(_firstName, _lastName);
                        }
                    }
                }
                else { // user found, perform check-out
                    tbRfidId.Text = $"Token {tokenId} erkannt für {firstName} {lastName}";
                    tbRfidId.BackColor = Color.LimeGreen; // Green for known token
                                                          // perform the checkout for this user and log the end time in the database
                    ReleaseTokenAndEndSession(tokenId);
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Error processing RFID UID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region LAN HTTP Listener Logic
        // Start the HTTP listener when the form is shown, ensuring that the form handle exists before starting the listener
        private void MainForm_Shown(object? sender, EventArgs e) {
            try {
                var listenerPrefix = ConfigurationManager.AppSettings["ListenerPrefix"]
                    ?? throw new ConfigurationErrorsException("Missing app setting: ListenerPrefix");
                _listener = new LanHttpListener(HandleApiRequestAsync, listenerPrefix);
                _listener.Start(); // start the HTTP listener after the form handle exists
            }
            catch (HttpListenerException ex) {
                MessageBox.Show($"HTTP listener could not start: {ex.Message}", "Network listener error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Handle API requests from the LAN HTTP listener, dispatching them to the appropriate handler based on the action specified in the request
        private Task<ApiResponse> HandleApiRequestAsync(ApiRequest request) {
            if (IsDisposed || !IsHandleCreated) {
                return Task.FromResult(new ApiResponse(
                    HttpStatusCode.ServiceUnavailable,
                    new { error = "The form is not available." }));
            }
            if (!InvokeRequired) {
                return Task.FromResult(HandleApiRequestOnUiThread(request));
            }
            var completion = new TaskCompletionSource<ApiResponse>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            BeginInvoke(new Action(() => {
                try {
                    var result = HandleApiRequestOnUiThread(request);
                    completion.SetResult(result);
                }
                catch (Exception ex) {
                    completion.SetException(ex);
                }
            }));
            return completion.Task;
        }

        // Handle API requests on the UI thread, dispatching them to the appropriate handler based on the action specified in the request
        private ApiResponse HandleApiRequestOnUiThread(ApiRequest request) {
            if (request.TokenId is null || string.IsNullOrWhiteSpace(request.Device)) {
                return new ApiResponse(
                    HttpStatusCode.BadRequest,
                    new { error = "Token-ID and Gerät are required." });
            }
            switch (request.Action) {
                case "Zugangsanfrage":
                    ApiResponse response = HandleAccessRequest(request);
                    return response;
                case "Zugangsbeendigung":
                    ApiResponse terminationResponse = HandleAccessTermination(request);
                    return terminationResponse;
                case "Jobbuchung":
                    ApiResponse jobBookingResponse = HandleJobBooking(request);
                    return jobBookingResponse;
                default:
                    return new ApiResponse(
                        HttpStatusCode.BadRequest,
                        new { error = $"Unknown Aktion: {request.Action}" });
            }
        }
        #endregion

        #region Access Request and Termination Logic
        // Handle access request from the LAN HTTP listener, confirm or deny access based on the user's permissions and the device being accessed
        private ApiResponse HandleAccessRequest(ApiRequest request) {
            try {
                // First check that this token ID is associated with a user
                var (firstName, lastName) = GetUserWithTokenDetails(request.TokenId ?? ""); // this will get the firstName and lastName of the user with the tokenId
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName)) {
                    return new ApiResponse(
                        HttpStatusCode.BadRequest,
                        new { Aktion = $"Zugang verweigert - Token unbekannt" });
                }
                if (!IsTheUserAllowedToUseTheDevice(request.Device ?? "", firstName, lastName)) {
                    return new ApiResponse(
                        HttpStatusCode.Forbidden,
                        new {
                            Aktion = "Zugang verweigert",
                            Vorname = firstName,
                            Nachname = lastName,
                        });
                }
                // Log the start time of the device useage in the database for this user
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using (var cmd = new SqlCommand("EXECUTE GeräteNutzungStarten @TokenId, @Device", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = request.TokenId });
                    cmd.Parameters.Add(new SqlParameter("@Device", SqlDbType.NVarChar, 100) { Value = request.Device });
                    cmd.ExecuteNonQuery();
                }
                DisplayUserWithDeviceUsage(firstName, lastName, request.Device ?? string.Empty);
                // request is positively processed, send positive response back to the requestor (access device)
                return new ApiResponse(
                    HttpStatusCode.OK,
                    new {
                        Aktion = "Zugang gestattet",
                        Vorname = firstName,
                        Nachname = lastName
                    });
            }
            catch (Exception ex) {
                MessageBox.Show($"Fehler bei der Bearbeitung der Anfrage: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new ApiResponse(
                    HttpStatusCode.Forbidden,
                    new {
                        Aktion = "Zugang verweigert",
                        Error = ex.Message,
                    });
            }
        }

        // Store one activity and its planned duration as a completed cost row.
        private ApiResponse HandleJobBooking(ApiRequest request) {
            if (string.IsNullOrWhiteSpace(request.Activity) || request.Minutes <= 0) {
                return new ApiResponse(
                    HttpStatusCode.BadRequest,
                    new { error = "Eine einzelne Aktivität und eine positive Dauer sind erforderlich." });
            }
            try {
                var (firstName, lastName) = GetUserWithTokenDetails(request.TokenId ?? "");
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName)) {
                    return new ApiResponse(
                        HttpStatusCode.BadRequest,
                        new { error = "Die Token-ID ist keinem Benutzer zugeordnet." });
                }

                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                decimal costPerInterval;
                int costInterval;
                using (var feeCmd = new SqlCommand(
                    "SELECT Kostenwert, Kostenintervall FROM Gebühren WHERE Gebührname = @Activity",
                    conn)) {
                    feeCmd.Parameters.Add(new SqlParameter("@Activity", SqlDbType.NVarChar, 100) { Value = request.Activity.Trim() });
                    using var feeReader = feeCmd.ExecuteReader();
                    if (!feeReader.Read()) {
                        return new ApiResponse(
                            HttpStatusCode.BadRequest,
                            new { error = "Für die ausgewählte Aktivität wurde keine Gebühr festgelegt." });
                    }
                    costPerInterval = feeReader.GetDecimal(0);
                    costInterval = feeReader.GetInt32(1);
                }
                if (costInterval <= 0) {
                    throw new InvalidOperationException($"Das Gebührenintervall für die Aktivität '{request.Activity}' muss positiv sein.");
                }

                var total = decimal.Round(costPerInterval * request.Minutes / costInterval, 2, MidpointRounding.AwayFromZero);
                var endTime = DateTime.Now.AddMinutes((double)request.Minutes);
                var notes = $"{request.Activity.Trim()}: {request.Minutes} Min. ({costPerInterval} € je {costInterval} Min.)";
                using var transaction = conn.BeginTransaction();
                using var cmd = new SqlCommand(
                    "UPDATE Gerätenutzung SET Endzeit = @EndTime, Endkosten = @Total, Notizen = @Notes " +
                    "WHERE Vorname = @Vorname AND Nachname = @Nachname AND Gerätename = @Device " +
                    "AND Endzeit IS NULL AND Bezahlt IS NULL; SELECT @@ROWCOUNT;",
                    conn,
                    transaction);
                cmd.Parameters.Add(new SqlParameter("@EndTime", SqlDbType.DateTime2) { Value = endTime });
                cmd.Parameters.Add(new SqlParameter("@Total", SqlDbType.Decimal) { Value = total, Precision = 10, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@Notes", SqlDbType.NVarChar, 1000) { Value = notes });
                cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 100) { Value = firstName });
                cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 100) { Value = lastName });
                cmd.Parameters.Add(new SqlParameter("@Device", SqlDbType.NVarChar, 100) { Value = request.Device });
                var updatedRows = (int)cmd.ExecuteScalar()!;
                if (updatedRows != 1) {
                    transaction.Rollback();
                    return new ApiResponse(
                        updatedRows == 0 ? HttpStatusCode.Conflict : HttpStatusCode.InternalServerError,
                        new { error = updatedRows == 0 ? "Für diesen Benutzer wurde keine offene Gerätesitzung gefunden." : "Es wurde mehr als eine geöffnete Gerätesitzung gefunden." });
                }
                transaction.Commit();
                RemoveDeviceUsageFromUser(firstName, lastName, request.Device ?? string.Empty);
                return new ApiResponse(
                    HttpStatusCode.OK,
                    new { Aktion = "Arbeit gespeichert", Aktivität = request.Activity.Trim(), Dauer = request.Minutes, Endzeit = endTime, Kosten = total });
            }
            catch (Exception ex) {
                return new ApiResponse(
                    HttpStatusCode.InternalServerError,
                    new { error = $"Die Arbeit konnte nicht gespeichert werden: {ex.Message}" });
            }
        }

        // Handle access termination from the LAN HTTP listener, log the end of access in the database and update the UI accordingly
        private ApiResponse HandleAccessTermination(ApiRequest request) {
            var (fnResult, lnResult) = GetUserWithTokenDetails(request.TokenId ?? ""); // get firstName and lastName based on the tokenId
            string firstName = fnResult ?? string.Empty;
            string lastName = lnResult ?? string.Empty;
            // Log the end time of the device useage in the database for this user
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using (var cmd = new SqlCommand("EXECUTE GeräteNutzungBeenden @TokenId, @Device", conn)) {
                cmd.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = request.TokenId });
                cmd.Parameters.Add(new SqlParameter("@Device", SqlDbType.NVarChar, 100) { Value = request.Device });
                cmd.ExecuteNonQuery();
            }
            RemoveDeviceUsageFromUser(firstName, lastName, request.Device ?? "");
            // end the http session
            return new ApiResponse(
                HttpStatusCode.OK,
                new {
                    Aktion = "Zugang beendet",
                    Vorname = firstName,
                    Nachname = lastName
                });
        }

        #region List of user activity management logic
        private void AddUserWithTokenToList(string firstName, string lastName) {
            lbUsersWithTokens.Items.Add($"{firstName} {lastName}");
        }

        private void DisplayUserWithDeviceUsage(string firstName, string lastName, string deviceName) {
            var userName = $"{firstName} {lastName}".Trim();
            var itemWithDevice = $"{userName} - {deviceName}";

            for (var index = 0; index < lbUsersWithTokens.Items.Count; index++) {
                var entry = lbUsersWithTokens.Items[index]?.ToString();
                if (string.Equals(entry, userName, StringComparison.OrdinalIgnoreCase)) {
                    lbUsersWithTokens.Items[index] = itemWithDevice;
                }
            }
        }

        private void RemoveDeviceUsageFromUser(string firstName, string lastName, string deviceName) {
            var userName = $"{firstName} {lastName}".Trim();
            var itemWithDevice = $"{userName} - {deviceName}";

            for (var index = 0; index < lbUsersWithTokens.Items.Count; index++) {
                var entry = lbUsersWithTokens.Items[index]?.ToString();
                if (string.Equals(entry, itemWithDevice, StringComparison.OrdinalIgnoreCase)) {
                    lbUsersWithTokens.Items[index] = userName;
                }
            }
        }

        private void RemoveUserFromTokenList(string firstName, string lastName) {
            lbUsersWithTokens.Items.Remove($"{firstName} {lastName}");
        }
        #endregion

        // Dispose of the HTTP listener when the form is closed
        protected override void OnFormClosed(FormClosedEventArgs e) {
            _listener?.Dispose();
            base.OnFormClosed(e);
        }
        #endregion

        #region Form Load and Initialization Logic
        // Load event handler for the form, loads tables and initializes controls
        private void MainForm_Load(object? sender, EventArgs e) {
            try {
                // Prevent the system from sleeping while the application is running
                SleepPrevention.PreventSleep();

                // Fill the ComboBox with existing user names for auto-complete
                FillListOfExistingUserFirstNames();
                FillListOfExistingUserLastNames();
                FillListOfMembershipTypes(); // Fill the ListBox with membership types	
                LoadImagesForDevices(); // Load images for devices

                 // Call this when initializing/loading picture boxes (e.g., in LoadImagesForDevices)
                foreach (PictureBox pbDevice in gbGeräte.Controls.OfType<PictureBox>()) {
                    // avoid double-subscription
#pragma warning disable CS8622 // Nullability of reference types in type of parameter doesn't match the target delegate (possibly because of nullability attributes).
                    pbDevice.Click -= PictureBox_Click;
                    pbDevice.Click += PictureBox_Click;
#pragma warning restore CS8622 // Nullability of reference types in type of parameter doesn't match the target delegate (possibly because of nullability attributes).
                    pbDevice.Cursor = Cursors.Hand;
                }

                // Check if the application is running with administrative privileges
                if (IsRunningAsAdministrator()) { 
                    bDataDirect.Visible = true; // Show the button for direct database access
                    bShowPayment.Visible = true; // Show the payment button
                    bPushMasterTokens.Visible = true; // Show the button for pushing offline tokens
                }
                CheckForActiveUsers(); // Check for active users and update the ListBox
            }
            catch (Exception ex) {
                MessageBox.Show($"Error loading tables: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Check for users that currently have an assigned token and show them in the list
        private void CheckForActiveUsers() {
            lbUsersWithTokens.Items.Clear();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            const string sql = "SELECT Vorname, Nachname FROM Benutzer WHERE TokenId IS NOT NULL ORDER BY Nachname, Vorname";
            using var cmd = new SqlCommand(sql, conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) {
                var firstName = rdr["Vorname"]?.ToString() ?? string.Empty;
                var lastName = rdr["Nachname"]?.ToString() ?? string.Empty;
                var displayName = $"{firstName} {lastName}".Trim();
                if (!string.IsNullOrWhiteSpace(displayName)) {
                    lbUsersWithTokens.Items.Add(displayName);
                }
            }
        }

        // Load images for all the devices in the GroupBox, make the white background transparent
        private void LoadImagesForDevices() {
            foreach (PictureBox pbDevice in gbGeräte.Controls.OfType<PictureBox>()) {
                var deviceName = pbDevice.Tag?.ToString();
                if (!string.IsNullOrEmpty(deviceName)) {
                    try {
                        var imagePath = Path.Combine($"DeviceImages\\{deviceName}.png");
                        using var original = new Bitmap(imagePath);
                        var bmp = new Bitmap(original);
                        bmp.MakeTransparent(System.Drawing.Color.White);
                        pbDevice.Image?.Dispose();
                        pbDevice.Image = bmp;
                        _deviceToolTip.SetToolTip(pbDevice, deviceName); // Add the tooltip text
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
            var sql = "SELECT Mitgliedschaftstyp FROM Mitgliedschaftstypen ORDER BY Reihenfolge";
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) {
                var membershipType = rdr.GetString(0);
                lbMembership.Items.Add(membershipType);
            }
        }

        // Fill the ComboBox with existing user first names for auto-complete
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
                if (!cbFirstName.Items.Contains(firstName)) {
                    cbFirstName.Items.Add(firstName);
                }
            }
            cbFirstName.DropDownStyle = ComboBoxStyle.DropDown;
            cbFirstName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbFirstName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cbFirstName.AutoCompleteCustomSource = acFirstName;
        }

        // Fill the ComboBox with existing user last names for auto-complete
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
                if (!cbLastName.Items.Contains(lastName)) {
                    cbLastName.Items.Add(lastName);
                }
            }
            cbLastName.DropDownStyle = ComboBoxStyle.DropDown;
            cbLastName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbLastName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            cbLastName.AutoCompleteCustomSource = acLastName;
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
            tbAboEndDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
            tbAboEndDate.BackColor = Color.LightGray;
            tbCredits.Text = "0";
            tbCredits.BackColor = Color.LightGray;
        }

        // Check if email is valid when the text changes in the email textbox
        private void tbEmail_TextChanged(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(tbEmail.Text)) return;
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

        // returns true if the user exists, otherwise returns false
        private bool UserExists() {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Benutzer WHERE Vorname = @FirstName AND Nachname = @LastName", conn);
            cmd.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
            cmd.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
            var userCount = cmd.ExecuteScalar();
            if (userCount == null || userCount == DBNull.Value || Convert.ToInt32(userCount) == 0) {
                return false;
            }
            return true;
        }

        // Get user details and populate the form fields
        private void GetUserDetails() {
            // check if a user is currently selected
            if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName)) return;
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT Vorname, Nachname, Email, Newsletter, Telefon, PLZ, Startdatum, Mitgliedschaftstyp, Notizen, Kreditpunkte, AboEndDatum " +
                "FROM Benutzer WHERE Vorname = @Vorname AND Nachname = @Nachname", conn);
            cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 256) { Value = _firstName });
            cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 256) { Value = _lastName });
            var userDetails = cmd.ExecuteReader();
            // update the form with user details
            if (userDetails.Read()) {
                tbEmail.Text = userDetails["Email"].ToString();
                cbNewsletter.Checked = userDetails["Newsletter"].ToString() == "True";
                tbTelefon.Text = userDetails["Telefon"].ToString();
                tbPLZ.Text = userDetails["PLZ"].ToString();
                dtJoinDate.Value = Convert.ToDateTime(userDetails["Startdatum"]);
                lbMembership.SelectedItem = userDetails["Mitgliedschaftstyp"].ToString();
                tbNotes.Text = userDetails["Notizen"].ToString();
                tbCredits.Text = userDetails["Kreditpunkte"].ToString();
                tbCredits.BackColor = Convert.ToInt32(userDetails["Kreditpunkte"]) <= 0 ? Color.LightCoral : Color.LimeGreen;
                tbCredits.Enabled = true;
                if (userDetails["AboEndDatum"] != DBNull.Value) {
                    tbAboEndDate.Text = Convert.ToDateTime(userDetails["AboEndDatum"]).ToString("dd.MM.yyyy");
                }
                else tbAboEndDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
                tbAboEndDate.BackColor = Convert.ToDateTime(tbAboEndDate.Text) < DateTime.Now ? Color.LightCoral : Color.LimeGreen;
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
            using var cmd = new SqlCommand("INSERT INTO Benutzer (Vorname, Nachname, Email, Newsletter, Telefon, PLZ, Startdatum, Mitgliedschaftstyp, Notizen) " +
                "VALUES (@Vorname, @Nachname, @Email, @Newsletter, @Telefon, @PLZ, @Startdatum, @Mitgliedschaftstyp, @Notizen)", conn);

            // Use SqlCommand to insert a new user
            cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 256) { Value = _firstName });
            cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 256) { Value = _lastName });
            cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbEmail.Text) ? "k.A." : tbEmail.Text.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Newsletter", SqlDbType.Bit) { Value = cbNewsletter.Checked });
            cmd.Parameters.Add(new SqlParameter("@Telefon", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbTelefon.Text) ? "k.A." : tbTelefon.Text.Trim() });
            cmd.Parameters.Add(new SqlParameter("@PLZ", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbPLZ.Text) ? "k.A." : tbPLZ.Text.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Startdatum", SqlDbType.DateTime) { Value = dtJoinDate.Value });
            lbMembership.SelectedIndex = lbMembership.SelectedIndex >= 0 ? lbMembership.SelectedIndex : 0; // Ensure a valid selection
            cmd.Parameters.Add(new SqlParameter("@Mitgliedschaftstyp", SqlDbType.NVarChar, 256) { Value = lbMembership.SelectedItem?.ToString() ?? "Kein Mitgliedschaft" });
            cmd.Parameters.Add(new SqlParameter("@Notizen", SqlDbType.NVarChar, 1000) { Value = tbNotes.Text.Trim() });
            cmd.ExecuteNonQuery();

            FillListOfExistingUserFirstNames(); // update the dropdown lists
            FillListOfExistingUserLastNames();
        }

        // Update an existing user's details in the database
        private void UpdateExistingUser() {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("UPDATE Benutzer SET Email = @Email, Newsletter = @Newsletter, Telefon = @Telefon, PLZ = @PLZ, Startdatum = @Startdatum, Mitgliedschaftstyp = @Mitgliedschaftstyp, Notizen = @Notizen " +
                "WHERE Vorname = @Vorname AND Nachname = @Nachname", conn);
            cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 256) { Value = _firstName });
            cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 256) { Value = _lastName });
            cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbEmail.Text) ? "k.A." : tbEmail.Text.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Newsletter", SqlDbType.Bit) { Value = cbNewsletter.Checked });
            cmd.Parameters.Add(new SqlParameter("@Telefon", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbTelefon.Text) ? "k.A." : tbTelefon.Text.Trim() });
            cmd.Parameters.Add(new SqlParameter("@PLZ", SqlDbType.NVarChar, 256) { Value = string.IsNullOrWhiteSpace(tbPLZ.Text) ? "k.A." : tbPLZ.Text.Trim() });
            cmd.Parameters.Add(new SqlParameter("@Startdatum", SqlDbType.DateTime) { Value = dtJoinDate.Value });
            lbMembership.SelectedIndex = lbMembership.SelectedIndex >= 0 ? lbMembership.SelectedIndex : 0; // Ensure a valid selection
            cmd.Parameters.Add(new SqlParameter("@Mitgliedschaftstyp", SqlDbType.NVarChar, 256) { Value = lbMembership.SelectedItem?.ToString() ?? "Kein Mitgliedschaft" });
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
                        if (IsTheUserAllowedToUseTheDevice(deviceName, _firstName, _lastName)) {
                            pbDevice.BackColor = Color.LimeGreen;
                        }
                        else {
                            pbDevice.BackColor = Color.LightCoral;
                        }
                    }
                }
            }
        }

        // Check if the user is allowed to use the device by calling the stored procedure IstBenutzerAufDemGerätZugelassen
        private bool IsTheUserAllowedToUseTheDevice(string deviceName, string firstName, string lastName) {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("EXEC IstBenutzerAufDemGerätZugelassen @Vorname, @Nachname, @Gerätename", conn);
            cmd.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 256) { Value = firstName });
            cmd.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 256) { Value = lastName });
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
            // check if the user exists in the database
            if (!UserExists()) return;
            // check if the user is already allowed to use the device
            if (IsTheUserAllowedToUseTheDevice(deviceName, _firstName, _lastName)) return;

            AddUserToPermittedUsers(deviceName);
        }

        // Should we add the user to the device's allowed list?
        private void AddUserToPermittedUsers(string deviceName) {
            if (MessageBox.Show("Möchten Sie diese Einweisung zur Liste der für den Benutzer zulässigen Einrichtungen hinzufügen?", deviceName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                using (var dlg = new EinweisungErfassen(_connectionString, _firstName, _lastName, deviceName)) {
                    dlg.ShowDialog(this); // modal, this is owner
                }
                SetVisualDevicePermissions("Update");
            }
        }

        // Assign the token to the user and start a hall use session for this user, logging the start time in the database
        private bool AssignTokenToUser(string tokenId) {
            if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName)) return false; // no user selected
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            // Check if the current user is already assigned a token, if so, return without doing anything
            using (var cmdCheck = new SqlCommand("SELECT COUNT(*) FROM Benutzer WHERE Vorname = @FirstName AND Nachname = @LastName AND TokenId IS NOT NULL", conn)) {
                cmdCheck.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
                cmdCheck.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
                var userCount = cmdCheck.ExecuteScalar();
                if (userCount != null && userCount != DBNull.Value && Convert.ToInt32(userCount) > 0) {
                    tbRfidId.Text = $"Benutzer '{_firstName} {_lastName}' hat bereits einen zugeordneten Token.";
                    tbRfidId.BackColor = Color.LightCoral;
                    return false; // User already has a token assigned, do not assign another one
                }
            }
            // Update the user record in the database with the tokenId
            using (var cmd = new SqlCommand("EXECUTE TokenZuordnen @FirstName, @LastName, @TokenId;", conn)) {
                cmd.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = _firstName });
                cmd.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = _lastName });
                cmd.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = tokenId });
                cmd.ExecuteNonQuery();
            }
            // Start a hall use session for this user and log the start time in the database
            using (var cmd = new SqlCommand("EXECUTE GeräteNutzungStarten @TokenId, " + HallDevice, conn)) {
                cmd.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = tokenId });
                cmd.ExecuteNonQuery();
            }
            tbRfidId.Text = $"Token {tokenId} zugewiesen an {_firstName} {_lastName}";
            tbRfidId.BackColor = Color.LimeGreen; // Green for known token
            return true;
        }

        // the user has returned his token to the reception desk. The system should log this event in the database and
        // calculate all the relevant costs for this user
        private void ReleaseTokenAndEndSession(string TokenId) {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            // Get the user's first and last name based on the tokenId
            var (firstName, lastName) = GetUserWithTokenDetails(TokenId);
            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName)) {
                // MessageBox.Show($"Benutzer mit Token-ID '{TokenId}' nicht gefunden.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Check if the user has any active device usage sessions on devices other than the hall device, and if so, end those sessions
            var devices = new List<string>();
            using (var cmdCheck = new SqlCommand(
                "SELECT Gerätename FROM Gerätenutzung " +
                "WHERE Gerätename != @HallDevice AND Vorname = @Firstname " +
                "AND Nachname = @Lastname AND Endzeit IS NULL", conn)) {
                cmdCheck.Parameters.Add(new SqlParameter("@HallDevice", SqlDbType.NVarChar, 100) { Value = HallDevice });
                cmdCheck.Parameters.Add(new SqlParameter("@Firstname", SqlDbType.NVarChar, 100) { Value = firstName });
                cmdCheck.Parameters.Add(new SqlParameter("@Lastname", SqlDbType.NVarChar, 100) { Value = lastName });

                using (var openSessions = cmdCheck.ExecuteReader()) {
                    while (openSessions.Read()) {
                        devices.Add(openSessions["Gerätename"].ToString() ?? string.Empty);
                    }
                } // Reader closes here
            }
            foreach (var deviceName in devices) {
                MessageBox.Show($"Offene Sitzung auf Gerät: {deviceName} wird jetzt beendet.", "Info - noch offene Sitzung!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                using (var cmdExec = new SqlCommand(
                    "EXEC GeräteNutzungBeenden @TokenId, @OpenDevice", conn)) {
                    cmdExec.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = TokenId });
                    cmdExec.Parameters.Add(new SqlParameter("@OpenDevice", SqlDbType.NVarChar, 100) { Value = deviceName });
                    cmdExec.ExecuteNonQuery();
                }
            }
            // Stop booking time on the device 'Räumlichkeit' usage
            using (var cmdExec = new SqlCommand("EXEC GeräteNutzungBeenden @TokenId, " + HallDevice, conn)) {
                cmdExec.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = TokenId });
                cmdExec.ExecuteNonQuery();
            }
            // Update the user record in the database: remove the tokenId and log the end of the hall use session
            using (var cmdExec = new SqlCommand("EXEC TokenFreigeben @TokenId", conn)) {
                cmdExec.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = TokenId });
                cmdExec.ExecuteNonQuery();
            }
            // All WinForms controls must be accessed on the UI thread. This method
            // is started with Task.Run, so marshal the list update and dialog.
            BeginInvoke(() => {
                lbUsersWithTokens.Items.Remove($"{firstName} {lastName}");
                // Show the payment form for this user.
                using (var dlg = new Bezahlung(_connectionString, firstName, lastName)) {
                    dlg.ShowDialog(this); // modal, this is owner
                }
                GetUserDetails(); // Refresh the user details in the form after payment
            });
        }

        // Get the first and last name of the user associated with a given tokenId from the database
        private (string? firstName, string? lastName) GetUserWithTokenDetails(string TokenId) {
            string? firstName = null;
            string? lastName = null;
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            // First get the first and last name of the user with this tokenId
            using (var cmdSelect = new SqlCommand("SELECT Vorname, Nachname FROM Benutzer WHERE TokenId = @TokenId", conn)) {
                cmdSelect.Parameters.Add(new SqlParameter("@TokenId", SqlDbType.NVarChar, 100) { Value = TokenId });
                using (var reader = cmdSelect.ExecuteReader()) {
                    if (reader.Read()) {
                        firstName = reader["Vorname"].ToString() ?? string.Empty;
                        lastName = reader["Nachname"].ToString() ?? string.Empty;
                    }
                    else {
                        firstName = string.Empty;
                        lastName = string.Empty;
                    }
                } // reader disposed/closed here
            }
            return (firstName, lastName);
        }

        // Print the registration form for this user
        private void bPrint_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName) || !UserExists()) return;

            // Collect the personal information to fill in the Word document template
            var itemsToPrint = new Dictionary<string, string> {
                { "Vorname", _firstName },
                { "Nachname", _lastName },
                { "Email", tbEmail.Text },
                { "Newsletter", cbNewsletter.Checked ? "Ja" : "Nein" },
                { "Telefon", tbTelefon.Text },
                { "PLZ", tbPLZ.Text },
                { "Startdatum", dtJoinDate.Value.ToString("dd.MM.yyyy") },
                { "Mitgliedschaftstyp", lbMembership.SelectedItem?.ToString() ?? "Kein Mitgliedschaft" },
                { "Notizen", tbNotes.Text }
            };

            // Now add all the devices that the user is allowed to use (and the ones that he is not allowed to use as well!)
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            // Get the list of restricted devices including the ones that the user is trained to use, with trainig date and trainer name (using db function)
            using (var cmdSelect = new SqlCommand("SELECT Gerätename, Schulungsdatum, Ausbilder " +
                                                    "FROM BenutzerGeräteschulung (@Vorname, @Nachname)", conn)) {
                cmdSelect.Parameters.Add(new SqlParameter("@Vorname", SqlDbType.NVarChar, 100) { Value = _firstName });
                cmdSelect.Parameters.Add(new SqlParameter("@Nachname", SqlDbType.NVarChar, 100) { Value = _lastName });
                using (var reader = cmdSelect.ExecuteReader()) {
                    if (reader.Read()) {
                        // Add the device information to the itemsToPrint dictionary
                        do {
                            string deviceName = reader["Gerätename"].ToString() ?? string.Empty;
                            string trainingDate = reader["Schulungsdatum"].ToString() ?? string.Empty;
                            string trainerName = reader["Ausbilder"].ToString() ?? string.Empty;
                            itemsToPrint.Add($"{deviceName}_Datum", trainingDate);
                            itemsToPrint.Add($"{deviceName}_Ausbilder", trainerName);
                        } while (reader.Read());
                    }
                }
            }
            ReplaceWordDocumentFields("Templates\\RegistrationFormTemplate.docx", itemsToPrint);
        }

        // Fill the fields in a Word document template with the provided values and open it for printing or saving as PDF
        private void ReplaceWordDocumentFields(string templatePath, Dictionary<string, string> values) {
            try {
                if (string.IsNullOrEmpty(templatePath)) throw new ArgumentNullException(nameof(templatePath));
                if (values == null) throw new ArgumentNullException(nameof(values));
                if (!File.Exists(templatePath)) throw new FileNotFoundException("Template not found", templatePath);
                // Create writable copy so template remains unchanged
                string outputPath = @".\Templates\TempRegistrationForm.docx";
                File.Copy(@".\Templates\RegistrationFormTemplate.docx", outputPath, overwrite: true);
                using (var doc = new Document()) {
                    doc.LoadFromFile(outputPath);
                    // Replace simple placeholders like {{Key}} 
                    foreach (var kv in values) {
                        string placeholder = "{{" + kv.Key + "}}";
                        doc.Replace(placeholder, kv.Value ?? string.Empty, true, true);
                    }
                    doc.SaveToFile(outputPath, FileFormat.Docx);
                }
                // open the result in Word where it can be printed or saved as PDF
                Process.Start(new ProcessStartInfo(outputPath) { UseShellExecute = true });
            }
            catch (Exception ex) {
                MessageBox.Show($"Fehler beim Erstellen des Registrierungsformulars: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler for the "Buy Credits" button click event, opens a form to allow the user to purchase credits
        private void bBuyCredits_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName) || !UserExists()) return;
            //Show the payment form for this user
            using (var dlg = new AddCostItem(_connectionString, _firstName, _lastName)) {
                var creditPrice = ConfigurationManager.AppSettings["10-erKarte"] ?? "45,00"; // Default price if not set in config
                dlg.SetupFixedCostItem("Kaufkreditpunkte", "20 Kreditpunkte - je 1/2 Stunde", creditPrice);
                dlg.ShowDialog(this);
            }
            GetUserDetails(); // refresh the form to show the adjusted credits
        }

        // Event handler for the "Buy Subscription" button click event, opens a form to allow the user to purchase a subscription
        private void bBuyAbo_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName) || !UserExists()) return;
            //Show the payment form for this user
            using (var dlg = new AddCostItem(_connectionString, _firstName, _lastName)) {
                var endDate = DateTime.Now.AddMonths(6).ToString("dd.MM.yyyy");
                var aboPrice = ConfigurationManager.AppSettings["AboPreis6Monate"] ?? "180,00"; // Default price if not set in config
                dlg.SetupFixedCostItem("Kauf Abo (6 Monate)", "Abo kaufen bis " + endDate + " (6 Monate)", aboPrice);
                dlg.ShowDialog(this);
            }
            GetUserDetails(); // refresh the form to show the adjusted credits
        }

        #endregion

        #region short-cut buttons - only shown when the application is running with administrator privileges
        // Check if the application is running with administrator privileges
        private static bool IsRunningAsAdministrator() {
            using WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        // Show the payment form for the currently selected user
        private void bShowPayment_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(_firstName) || string.IsNullOrEmpty(_lastName) || !UserExists()) return;
            //Show the payment form for this user
            using (var dlg = new Bezahlung(_connectionString, _firstName, _lastName)) {
                dlg.ShowDialog(this); // modal, this is owner
            }
        }

        // Open the DataDirect form to view and manage database tables
        private void bDataDirect_Click(object sender, EventArgs e) {
            using (var dlg = new DataDirect(_connectionString)) {
                dlg.ShowDialog(this); // modal, this is owner
            }
        }

        // Send the active master token list to all access points
        private async void bPushMasterTokens_Click(object sender, EventArgs e) {
            try {
                var results = await new MasterTokenPusher(_connectionString).PushAsync();
                MessageBox.Show(results.Count == 0 ? "Keine Zugangspunkte mit ESP32-Adresse gefunden." : string.Join(Environment.NewLine, results), "Master-Tokens");
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message, "Master-Tokens", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}