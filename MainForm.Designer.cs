namespace NuF_User_Administration
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            bSubmit = new Button();
            label2 = new Label();
            tbEmail = new TextBox();
            label4 = new Label();
            label5 = new Label();
            dtJoinDate = new DateTimePicker();
            label6 = new Label();
            tbNotes = new RichTextBox();
            cbFirstName = new ComboBox();
            cbLastName = new ComboBox();
            label7 = new Label();
            tbTelefon = new TextBox();
            label8 = new Label();
            label9 = new Label();
            lbMembership = new ListBox();
            gbGeräte = new GroupBox();
            pictureBox11 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            pbBandsäge = new PictureBox();
            pbFormatkreissäge = new PictureBox();
            cbNewsletter = new CheckBox();
            label10 = new Label();
            tbPLZ = new TextBox();
            bDataDirect = new Button();
            groupBox1 = new GroupBox();
            lbUsersWithTokens = new ListBox();
            toolTip1 = new ToolTip(components);
            bPrint = new Button();
            bShowPayment = new Button();
            label1 = new Label();
            bBuyCredits = new Button();
            tbCredits = new TextBox();
            gbGeräte.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBandsäge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbFormatkreissäge).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // bSubmit
            // 
            bSubmit.Location = new Point(541, 12);
            bSubmit.Name = "bSubmit";
            bSubmit.Size = new Size(74, 52);
            bSubmit.TabIndex = 2;
            bSubmit.Text = "Submit";
            toolTip1.SetToolTip(bSubmit, "Klicken Sie hier, um vorgenommene Änderungen \r\nan den Benutzerdaten zu speichern.");
            bSubmit.UseVisualStyleBackColor = true;
            bSubmit.Click += bSubmit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 17);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 5;
            label2.Text = "Vorname";
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(105, 70);
            tbEmail.MaxLength = 99;
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(331, 23);
            tbEmail.TabIndex = 3;
            toolTip1.SetToolTip(tbEmail, "E-Mail ist unser primärer Kommunikationsweg; eine gültige \r\nAngabe ist daher hilfreich (aber nicht zwingend erforderlich).");
            tbEmail.Leave += tbEmail_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 78);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 8;
            label4.Text = "E-Mail";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 140);
            label5.Name = "label5";
            label5.Size = new Size(82, 15);
            label5.TabIndex = 10;
            label5.Text = "Beitrittsdatum";
            // 
            // dtJoinDate
            // 
            dtJoinDate.Location = new Point(105, 134);
            dtJoinDate.Name = "dtJoinDate";
            dtJoinDate.Size = new Size(155, 23);
            dtJoinDate.TabIndex = 7;
            toolTip1.SetToolTip(dtJoinDate, "Standardmäßig ist das Beitrittsdatum der heutige Tag; bei der \r\nDateneingabe für bereits bestehende Nutzer kann jedoch ein \r\nfrüheres Datum gewählt werden.");
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 170);
            label6.Name = "label6";
            label6.Size = new Size(83, 15);
            label6.TabIndex = 12;
            label6.Text = "Anmerkungen";
            // 
            // tbNotes
            // 
            tbNotes.Location = new Point(105, 170);
            tbNotes.MaxLength = 999;
            tbNotes.Name = "tbNotes";
            tbNotes.Size = new Size(510, 101);
            tbNotes.TabIndex = 9;
            tbNotes.Text = "";
            toolTip1.SetToolTip(tbNotes, resources.GetString("tbNotes.ToolTip"));
            // 
            // cbFirstName
            // 
            cbFirstName.FormattingEnabled = true;
            cbFirstName.Location = new Point(105, 12);
            cbFirstName.MaxLength = 99;
            cbFirstName.Name = "cbFirstName";
            cbFirstName.Size = new Size(430, 23);
            cbFirstName.TabIndex = 1;
            toolTip1.SetToolTip(cbFirstName, "Der Vorname des Benutzers ist erforderlich. Vorhandene Einträge \r\nwerden aufgelistet – Sie können einen davon auswählen, falls er \r\nzutrifft, oder einfach den Namen eingeben.");
            cbFirstName.SelectedValueChanged += cbFirstName_SelectedValueChanged;
            cbFirstName.TextChanged += cbFirstName_SelectedValueChanged;
            // 
            // cbLastName
            // 
            cbLastName.FormattingEnabled = true;
            cbLastName.Location = new Point(105, 41);
            cbLastName.MaxLength = 99;
            cbLastName.Name = "cbLastName";
            cbLastName.Size = new Size(430, 23);
            cbLastName.TabIndex = 2;
            toolTip1.SetToolTip(cbLastName, "Der Nachname des Benutzers ist erforderlich. Vorhandene \r\nEinträge werden aufgelistet – Sie können einen davon \r\nauswählen, falls er zutrifft, oder einfach den Namen eingeben.");
            cbLastName.SelectedValueChanged += cbLastName_SelectedValueChanged;
            cbLastName.TextChanged += cbLastName_SelectedValueChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 46);
            label7.Name = "label7";
            label7.Size = new Size(65, 15);
            label7.TabIndex = 15;
            label7.Text = "Nachname";
            // 
            // tbTelefon
            // 
            tbTelefon.Location = new Point(105, 99);
            tbTelefon.MaxLength = 99;
            tbTelefon.Name = "tbTelefon";
            tbTelefon.Size = new Size(196, 23);
            tbTelefon.TabIndex = 5;
            toolTip1.SetToolTip(tbTelefon, "Eine gültige Telefonnummer ist hilfreich, \r\naber nicht zwingend erforderlich.");
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(16, 107);
            label8.Name = "label8";
            label8.Size = new Size(46, 15);
            label8.TabIndex = 17;
            label8.Text = "Telefon";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(266, 140);
            label9.Name = "label9";
            label9.Size = new Size(83, 15);
            label9.TabIndex = 19;
            label9.Text = "Mitgliedschaft";
            // 
            // lbMembership
            // 
            lbMembership.FormattingEnabled = true;
            lbMembership.Location = new Point(355, 130);
            lbMembership.Name = "lbMembership";
            lbMembership.ScrollAlwaysVisible = true;
            lbMembership.Size = new Size(260, 34);
            lbMembership.TabIndex = 8;
            toolTip1.SetToolTip(lbMembership, "Standardmäßig haben neue Nutzer keine Mitgliedschaft, \r\ndoch dies kann sich im Laufe der Zeit ändern.");
            // 
            // gbGeräte
            // 
            gbGeräte.Controls.Add(pictureBox11);
            gbGeräte.Controls.Add(pictureBox10);
            gbGeräte.Controls.Add(pictureBox9);
            gbGeräte.Controls.Add(pictureBox8);
            gbGeräte.Controls.Add(pictureBox7);
            gbGeräte.Controls.Add(pictureBox6);
            gbGeräte.Controls.Add(pictureBox5);
            gbGeräte.Controls.Add(pictureBox4);
            gbGeräte.Controls.Add(pictureBox3);
            gbGeräte.Controls.Add(pictureBox2);
            gbGeräte.Controls.Add(pictureBox1);
            gbGeräte.Controls.Add(pbBandsäge);
            gbGeräte.Controls.Add(pbFormatkreissäge);
            gbGeräte.Location = new Point(15, 277);
            gbGeräte.Name = "gbGeräte";
            gbGeräte.Size = new Size(600, 167);
            gbGeräte.TabIndex = 21;
            gbGeräte.TabStop = false;
            gbGeräte.Text = "Einführungspflicht Einrichtungen";
            toolTip1.SetToolTip(gbGeräte, resources.GetString("gbGeräte.ToolTip"));
            // 
            // pictureBox11
            // 
            pictureBox11.Location = new Point(512, 91);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(78, 66);
            pictureBox11.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox11.TabIndex = 12;
            pictureBox11.TabStop = false;
            pictureBox11.Tag = "Räumlichkeit";
            // 
            // pictureBox10
            // 
            pictureBox10.Location = new Point(343, 91);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(78, 66);
            pictureBox10.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox10.TabIndex = 11;
            pictureBox10.TabStop = false;
            pictureBox10.Tag = "Schweißgerät";
            // 
            // pictureBox9
            // 
            pictureBox9.Location = new Point(259, 91);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(78, 66);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 10;
            pictureBox9.TabStop = false;
            pictureBox9.Tag = "Bügelbandsäge";
            // 
            // pictureBox8
            // 
            pictureBox8.Location = new Point(175, 91);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(78, 66);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 9;
            pictureBox8.TabStop = false;
            pictureBox8.Tag = "Fräsmaschine";
            // 
            // pictureBox7
            // 
            pictureBox7.Location = new Point(92, 91);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(78, 66);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 8;
            pictureBox7.TabStop = false;
            pictureBox7.Tag = "Drehmaschine";
            // 
            // pictureBox6
            // 
            pictureBox6.Location = new Point(8, 91);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(78, 66);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 7;
            pictureBox6.TabStop = false;
            pictureBox6.Tag = "Laserschneider";
            // 
            // pictureBox5
            // 
            pictureBox5.Location = new Point(512, 19);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(78, 66);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 6;
            pictureBox5.TabStop = false;
            pictureBox5.Tag = "3D-Drücker";
            // 
            // pictureBox4
            // 
            pictureBox4.Location = new Point(428, 19);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(78, 66);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 5;
            pictureBox4.TabStop = false;
            pictureBox4.Tag = "Shaper";
            // 
            // pictureBox3
            // 
            pictureBox3.Location = new Point(344, 19);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(78, 66);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            pictureBox3.Tag = "Frästisch";
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(260, 19);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(78, 66);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            pictureBox2.Tag = "Drechselbank";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(176, 19);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(78, 66);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Tag = "Hobelmaschine";
            // 
            // pbBandsäge
            // 
            pbBandsäge.Location = new Point(92, 19);
            pbBandsäge.Name = "pbBandsäge";
            pbBandsäge.Size = new Size(78, 66);
            pbBandsäge.SizeMode = PictureBoxSizeMode.StretchImage;
            pbBandsäge.TabIndex = 1;
            pbBandsäge.TabStop = false;
            pbBandsäge.Tag = "Bandsäge";
            // 
            // pbFormatkreissäge
            // 
            pbFormatkreissäge.Location = new Point(8, 19);
            pbFormatkreissäge.Name = "pbFormatkreissäge";
            pbFormatkreissäge.Size = new Size(78, 66);
            pbFormatkreissäge.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFormatkreissäge.TabIndex = 0;
            pbFormatkreissäge.TabStop = false;
            pbFormatkreissäge.Tag = "Formatkreissäge";
            // 
            // cbNewsletter
            // 
            cbNewsletter.AutoSize = true;
            cbNewsletter.Location = new Point(453, 77);
            cbNewsletter.Name = "cbNewsletter";
            cbNewsletter.Size = new Size(82, 19);
            cbNewsletter.TabIndex = 4;
            cbNewsletter.Text = "Newsletter";
            toolTip1.SetToolTip(cbNewsletter, "Hier ankreuzen, falls der Nutzer unseren Newsletter erhalten \r\nmöchte – hierfür ist eine gültige E-Mail-Adresse erforderlich.");
            cbNewsletter.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(322, 102);
            label10.Name = "label10";
            label10.Size = new Size(27, 15);
            label10.TabIndex = 24;
            label10.Text = "PLZ";
            // 
            // tbPLZ
            // 
            tbPLZ.Location = new Point(355, 99);
            tbPLZ.Name = "tbPLZ";
            tbPLZ.Size = new Size(180, 23);
            tbPLZ.TabIndex = 6;
            toolTip1.SetToolTip(tbPLZ, "Eine gültige Postleitzahl oder Ort ist hilfreich, \r\naber nicht zwingend erforderlich.");
            // 
            // bDataDirect
            // 
            bDataDirect.Location = new Point(10, 223);
            bDataDirect.Name = "bDataDirect";
            bDataDirect.Size = new Size(88, 29);
            bDataDirect.TabIndex = 998;
            bDataDirect.Text = "Data direkt";
            bDataDirect.UseVisualStyleBackColor = true;
            bDataDirect.Visible = false;
            bDataDirect.Click += bDataDirect_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lbUsersWithTokens);
            groupBox1.Location = new Point(622, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(236, 473);
            groupBox1.TabIndex = 30;
            groupBox1.TabStop = false;
            groupBox1.Text = "Aktuell aktive Benutzer in der Halle";
            // 
            // lbUsersWithTokens
            // 
            lbUsersWithTokens.BorderStyle = BorderStyle.None;
            lbUsersWithTokens.Dock = DockStyle.Fill;
            lbUsersWithTokens.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbUsersWithTokens.FormattingEnabled = true;
            lbUsersWithTokens.Location = new Point(3, 19);
            lbUsersWithTokens.Name = "lbUsersWithTokens";
            lbUsersWithTokens.SelectionMode = SelectionMode.None;
            lbUsersWithTokens.Size = new Size(230, 451);
            lbUsersWithTokens.Sorted = true;
            lbUsersWithTokens.TabIndex = 0;
            lbUsersWithTokens.TabStop = false;
            toolTip1.SetToolTip(lbUsersWithTokens, "Hier sind alle aktuell angemeldeten Benutzer aufgelistet, zusammen \r\nmit der Information, ob sie ein eingeschränktes Gerät verwenden.");
            lbUsersWithTokens.UseTabStops = false;
            // 
            // bPrint
            // 
            bPrint.Font = new Font("Calibri Light", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bPrint.Location = new Point(541, 70);
            bPrint.Name = "bPrint";
            bPrint.Size = new Size(74, 52);
            bPrint.TabIndex = 32;
            bPrint.Text = "Anmeldung ausdrucken";
            toolTip1.SetToolTip(bPrint, "Um unsere Papierunterlagen vollständig zu halten, sollte \r\njede neue Benutzerregistrierung ausgedruckt und abgelegt \r\nwerden. Dies ermöglicht die Erfassung von Unterschriften.");
            bPrint.UseVisualStyleBackColor = true;
            bPrint.Click += bPrint_Click;
            // 
            // bShowPayment
            // 
            bShowPayment.Location = new Point(2, 188);
            bShowPayment.Name = "bShowPayment";
            bShowPayment.Size = new Size(99, 29);
            bShowPayment.TabIndex = 999;
            bShowPayment.Text = "Show payment";
            bShowPayment.UseVisualStyleBackColor = true;
            bShowPayment.Visible = false;
            bShowPayment.Click += bShowPayment_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 454);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 34;
            label1.Text = "Kreditpunkte";
            // 
            // bBuyCredits
            // 
            bBuyCredits.Location = new Point(164, 447);
            bBuyCredits.Name = "bBuyCredits";
            bBuyCredits.Size = new Size(137, 29);
            bBuyCredits.TabIndex = 35;
            bBuyCredits.Text = "Kaufkreditpunkte";
            bBuyCredits.UseVisualStyleBackColor = true;
            bBuyCredits.Click += bBuyCredits_Click;
            // 
            // tbCredits
            // 
            tbCredits.Enabled = false;
            tbCredits.Font = new Font("Segoe UI", 10F);
            tbCredits.Location = new Point(105, 449);
            tbCredits.Name = "tbCredits";
            tbCredits.Size = new Size(53, 25);
            tbCredits.TabIndex = 888;
            tbCredits.TabStop = false;
            tbCredits.TextAlign = HorizontalAlignment.Right;
            // 
            // MainForm
            // 
            AcceptButton = bSubmit;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(863, 482);
            Controls.Add(tbCredits);
            Controls.Add(bBuyCredits);
            Controls.Add(label1);
            Controls.Add(bPrint);
            Controls.Add(bShowPayment);
            Controls.Add(groupBox1);
            Controls.Add(bDataDirect);
            Controls.Add(tbPLZ);
            Controls.Add(label10);
            Controls.Add(cbNewsletter);
            Controls.Add(gbGeräte);
            Controls.Add(lbMembership);
            Controls.Add(label9);
            Controls.Add(tbTelefon);
            Controls.Add(label8);
            Controls.Add(cbLastName);
            Controls.Add(label7);
            Controls.Add(cbFirstName);
            Controls.Add(tbNotes);
            Controls.Add(label6);
            Controls.Add(dtJoinDate);
            Controls.Add(label5);
            Controls.Add(tbEmail);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(bSubmit);
            HelpButton = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Benutzerzugriffssteuerung und Zahlungssystem = BuZ™";
            HelpButtonClicked += MainForm_HelpButtonClicked;
            gbGeräte.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBandsäge).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbFormatkreissäge).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bSubmit = null!;
		private TextBox tbUserName;
		private Label label2;
		private TextBox tbEmail;
		private Label label4;
		private Label label5;
		private DateTimePicker dtJoinDate;
		private Label label6;
		private RichTextBox tbNotes;
		private ComboBox cbFirstName;
		private ComboBox cbLastName;
		private Label label7;
		private TextBox tbTelefon;
		private Label label8;
		private Label label9;
		private ListBox lbMembership;
		private GroupBox gbGeräte;
		private PictureBox pbFormatkreissäge;
		private PictureBox pbBandsäge;
		private CheckBox cbNewsletter;
		private PictureBox pictureBox1;
		private PictureBox pictureBox2;
		private PictureBox pictureBox3;
		private PictureBox pictureBox4;
		private PictureBox pictureBox5;
		private PictureBox pictureBox6;
		private PictureBox pictureBox7;
		private PictureBox pictureBox8;
		private PictureBox pictureBox9;
		private PictureBox pictureBox10;
		private Label label10;
		private TextBox tbPLZ;
		private Button bDataDirect;
		private PictureBox pictureBox11;
		private GroupBox groupBox1;
		private ListBox lbUsersWithTokens;
		private ToolTip toolTip1;
		private Button bShowPayment;
		private Button bPrint;
		private Label label1;
		private Button bBuyCredits;
		private TextBox tbCredits;
	}
}
