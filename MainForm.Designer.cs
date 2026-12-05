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
            label3 = new Label();
            bBuyAbo = new Button();
            tbAboEndDate = new TextBox();
            tbRfidId = new TextBox();
            labelRfidId = new Label();
            bPushMasterTokens = new Button();
            rfidTimer = new System.Windows.Forms.Timer(components);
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
            resources.ApplyResources(bSubmit, "bSubmit");
            bSubmit.Name = "bSubmit";
            bSubmit.TabStop = false;
            toolTip1.SetToolTip(bSubmit, resources.GetString("bSubmit.ToolTip"));
            bSubmit.UseVisualStyleBackColor = true;
            bSubmit.Click += bSubmit_Click;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            toolTip1.SetToolTip(label2, resources.GetString("label2.ToolTip"));
            // 
            // tbEmail
            // 
            resources.ApplyResources(tbEmail, "tbEmail");
            tbEmail.Name = "tbEmail";
            toolTip1.SetToolTip(tbEmail, resources.GetString("tbEmail.ToolTip"));
            tbEmail.Leave += tbEmail_TextChanged;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            toolTip1.SetToolTip(label4, resources.GetString("label4.ToolTip"));
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            toolTip1.SetToolTip(label5, resources.GetString("label5.ToolTip"));
            // 
            // dtJoinDate
            // 
            resources.ApplyResources(dtJoinDate, "dtJoinDate");
            dtJoinDate.Format = DateTimePickerFormat.Short;
            dtJoinDate.Name = "dtJoinDate";
            toolTip1.SetToolTip(dtJoinDate, resources.GetString("dtJoinDate.ToolTip"));
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.Name = "label6";
            toolTip1.SetToolTip(label6, resources.GetString("label6.ToolTip"));
            // 
            // tbNotes
            // 
            resources.ApplyResources(tbNotes, "tbNotes");
            tbNotes.Name = "tbNotes";
            toolTip1.SetToolTip(tbNotes, resources.GetString("tbNotes.ToolTip"));
            // 
            // cbFirstName
            // 
            resources.ApplyResources(cbFirstName, "cbFirstName");
            cbFirstName.FormattingEnabled = true;
            cbFirstName.Name = "cbFirstName";
            toolTip1.SetToolTip(cbFirstName, resources.GetString("cbFirstName.ToolTip"));
            cbFirstName.SelectedValueChanged += cbFirstName_SelectedValueChanged;
            cbFirstName.TextChanged += cbFirstName_SelectedValueChanged;
            // 
            // cbLastName
            // 
            resources.ApplyResources(cbLastName, "cbLastName");
            cbLastName.FormattingEnabled = true;
            cbLastName.Name = "cbLastName";
            toolTip1.SetToolTip(cbLastName, resources.GetString("cbLastName.ToolTip"));
            cbLastName.SelectedValueChanged += cbLastName_SelectedValueChanged;
            cbLastName.TextChanged += cbLastName_SelectedValueChanged;
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.Name = "label7";
            toolTip1.SetToolTip(label7, resources.GetString("label7.ToolTip"));
            // 
            // tbTelefon
            // 
            resources.ApplyResources(tbTelefon, "tbTelefon");
            tbTelefon.Name = "tbTelefon";
            toolTip1.SetToolTip(tbTelefon, resources.GetString("tbTelefon.ToolTip"));
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.Name = "label8";
            toolTip1.SetToolTip(label8, resources.GetString("label8.ToolTip"));
            // 
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.Name = "label9";
            toolTip1.SetToolTip(label9, resources.GetString("label9.ToolTip"));
            // 
            // lbMembership
            // 
            resources.ApplyResources(lbMembership, "lbMembership");
            lbMembership.Name = "lbMembership";
            toolTip1.SetToolTip(lbMembership, resources.GetString("lbMembership.ToolTip"));
            // 
            // gbGeräte
            // 
            resources.ApplyResources(gbGeräte, "gbGeräte");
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
            gbGeräte.Name = "gbGeräte";
            gbGeräte.TabStop = false;
            toolTip1.SetToolTip(gbGeräte, resources.GetString("gbGeräte.ToolTip"));
            // 
            // pictureBox11
            // 
            resources.ApplyResources(pictureBox11, "pictureBox11");
            pictureBox11.Name = "pictureBox11";
            pictureBox11.TabStop = false;
            pictureBox11.Tag = "Räumlichkeit";
            toolTip1.SetToolTip(pictureBox11, resources.GetString("pictureBox11.ToolTip"));
            // 
            // pictureBox10
            // 
            resources.ApplyResources(pictureBox10, "pictureBox10");
            pictureBox10.Name = "pictureBox10";
            pictureBox10.TabStop = false;
            pictureBox10.Tag = "Schweißgerät";
            toolTip1.SetToolTip(pictureBox10, resources.GetString("pictureBox10.ToolTip"));
            // 
            // pictureBox9
            // 
            resources.ApplyResources(pictureBox9, "pictureBox9");
            pictureBox9.Name = "pictureBox9";
            pictureBox9.TabStop = false;
            pictureBox9.Tag = "Bügelbandsäge";
            toolTip1.SetToolTip(pictureBox9, resources.GetString("pictureBox9.ToolTip"));
            // 
            // pictureBox8
            // 
            resources.ApplyResources(pictureBox8, "pictureBox8");
            pictureBox8.Name = "pictureBox8";
            pictureBox8.TabStop = false;
            pictureBox8.Tag = "Fräsmaschine";
            toolTip1.SetToolTip(pictureBox8, resources.GetString("pictureBox8.ToolTip"));
            // 
            // pictureBox7
            // 
            resources.ApplyResources(pictureBox7, "pictureBox7");
            pictureBox7.Name = "pictureBox7";
            pictureBox7.TabStop = false;
            pictureBox7.Tag = "Drehmaschine";
            toolTip1.SetToolTip(pictureBox7, resources.GetString("pictureBox7.ToolTip"));
            // 
            // pictureBox6
            // 
            resources.ApplyResources(pictureBox6, "pictureBox6");
            pictureBox6.Name = "pictureBox6";
            pictureBox6.TabStop = false;
            pictureBox6.Tag = "Laserschneider";
            toolTip1.SetToolTip(pictureBox6, resources.GetString("pictureBox6.ToolTip"));
            // 
            // pictureBox5
            // 
            resources.ApplyResources(pictureBox5, "pictureBox5");
            pictureBox5.Name = "pictureBox5";
            pictureBox5.TabStop = false;
            pictureBox5.Tag = "3D-Drücker";
            toolTip1.SetToolTip(pictureBox5, resources.GetString("pictureBox5.ToolTip"));
            // 
            // pictureBox4
            // 
            resources.ApplyResources(pictureBox4, "pictureBox4");
            pictureBox4.Name = "pictureBox4";
            pictureBox4.TabStop = false;
            pictureBox4.Tag = "Shaper";
            toolTip1.SetToolTip(pictureBox4, resources.GetString("pictureBox4.ToolTip"));
            // 
            // pictureBox3
            // 
            resources.ApplyResources(pictureBox3, "pictureBox3");
            pictureBox3.Name = "pictureBox3";
            pictureBox3.TabStop = false;
            pictureBox3.Tag = "Frästisch";
            toolTip1.SetToolTip(pictureBox3, resources.GetString("pictureBox3.ToolTip"));
            // 
            // pictureBox2
            // 
            resources.ApplyResources(pictureBox2, "pictureBox2");
            pictureBox2.Name = "pictureBox2";
            pictureBox2.TabStop = false;
            pictureBox2.Tag = "Drechselbank";
            toolTip1.SetToolTip(pictureBox2, resources.GetString("pictureBox2.ToolTip"));
            // 
            // pictureBox1
            // 
            resources.ApplyResources(pictureBox1, "pictureBox1");
            pictureBox1.Name = "pictureBox1";
            pictureBox1.TabStop = false;
            pictureBox1.Tag = "Hobelmaschine";
            toolTip1.SetToolTip(pictureBox1, resources.GetString("pictureBox1.ToolTip"));
            // 
            // pbBandsäge
            // 
            resources.ApplyResources(pbBandsäge, "pbBandsäge");
            pbBandsäge.Name = "pbBandsäge";
            pbBandsäge.TabStop = false;
            pbBandsäge.Tag = "Bandsäge";
            toolTip1.SetToolTip(pbBandsäge, resources.GetString("pbBandsäge.ToolTip"));
            // 
            // pbFormatkreissäge
            // 
            resources.ApplyResources(pbFormatkreissäge, "pbFormatkreissäge");
            pbFormatkreissäge.Name = "pbFormatkreissäge";
            pbFormatkreissäge.TabStop = false;
            pbFormatkreissäge.Tag = "Formatkreissäge";
            toolTip1.SetToolTip(pbFormatkreissäge, resources.GetString("pbFormatkreissäge.ToolTip"));
            // 
            // cbNewsletter
            // 
            resources.ApplyResources(cbNewsletter, "cbNewsletter");
            cbNewsletter.Name = "cbNewsletter";
            toolTip1.SetToolTip(cbNewsletter, resources.GetString("cbNewsletter.ToolTip"));
            cbNewsletter.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            resources.ApplyResources(label10, "label10");
            label10.Name = "label10";
            toolTip1.SetToolTip(label10, resources.GetString("label10.ToolTip"));
            // 
            // tbPLZ
            // 
            resources.ApplyResources(tbPLZ, "tbPLZ");
            tbPLZ.Name = "tbPLZ";
            toolTip1.SetToolTip(tbPLZ, resources.GetString("tbPLZ.ToolTip"));
            // 
            // bDataDirect
            // 
            resources.ApplyResources(bDataDirect, "bDataDirect");
            bDataDirect.Name = "bDataDirect";
            toolTip1.SetToolTip(bDataDirect, resources.GetString("bDataDirect.ToolTip"));
            bDataDirect.UseVisualStyleBackColor = true;
            bDataDirect.Click += bDataDirect_Click;
            // 
            // groupBox1
            // 
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Controls.Add(lbUsersWithTokens);
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            toolTip1.SetToolTip(groupBox1, resources.GetString("groupBox1.ToolTip"));
            // 
            // lbUsersWithTokens
            // 
            resources.ApplyResources(lbUsersWithTokens, "lbUsersWithTokens");
            lbUsersWithTokens.BorderStyle = BorderStyle.None;
            lbUsersWithTokens.FormattingEnabled = true;
            lbUsersWithTokens.Name = "lbUsersWithTokens";
            lbUsersWithTokens.SelectionMode = SelectionMode.None;
            lbUsersWithTokens.Sorted = true;
            lbUsersWithTokens.TabStop = false;
            toolTip1.SetToolTip(lbUsersWithTokens, resources.GetString("lbUsersWithTokens.ToolTip"));
            lbUsersWithTokens.UseTabStops = false;
            // 
            // bPrint
            // 
            resources.ApplyResources(bPrint, "bPrint");
            bPrint.Name = "bPrint";
            toolTip1.SetToolTip(bPrint, resources.GetString("bPrint.ToolTip"));
            bPrint.UseVisualStyleBackColor = true;
            bPrint.Click += bPrint_Click;
            // 
            // bShowPayment
            // 
            resources.ApplyResources(bShowPayment, "bShowPayment");
            bShowPayment.Name = "bShowPayment";
            toolTip1.SetToolTip(bShowPayment, resources.GetString("bShowPayment.ToolTip"));
            bShowPayment.UseVisualStyleBackColor = true;
            bShowPayment.Click += bShowPayment_Click;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            toolTip1.SetToolTip(label1, resources.GetString("label1.ToolTip"));
            // 
            // bBuyCredits
            // 
            resources.ApplyResources(bBuyCredits, "bBuyCredits");
            bBuyCredits.Name = "bBuyCredits";
            toolTip1.SetToolTip(bBuyCredits, resources.GetString("bBuyCredits.ToolTip"));
            bBuyCredits.UseVisualStyleBackColor = true;
            bBuyCredits.Click += bBuyCredits_Click;
            // 
            // tbCredits
            // 
            resources.ApplyResources(tbCredits, "tbCredits");
            tbCredits.Name = "tbCredits";
            tbCredits.ReadOnly = true;
            tbCredits.TabStop = false;
            toolTip1.SetToolTip(tbCredits, resources.GetString("tbCredits.ToolTip"));
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            toolTip1.SetToolTip(label3, resources.GetString("label3.ToolTip"));
            // 
            // bBuyAbo
            // 
            resources.ApplyResources(bBuyAbo, "bBuyAbo");
            bBuyAbo.Name = "bBuyAbo";
            toolTip1.SetToolTip(bBuyAbo, resources.GetString("bBuyAbo.ToolTip"));
            bBuyAbo.UseVisualStyleBackColor = true;
            bBuyAbo.Click += bBuyAbo_Click;
            // 
            // tbAboEndDate
            // 
            resources.ApplyResources(tbAboEndDate, "tbAboEndDate");
            tbAboEndDate.Name = "tbAboEndDate";
            tbAboEndDate.ReadOnly = true;
            tbAboEndDate.TabStop = false;
            toolTip1.SetToolTip(tbAboEndDate, resources.GetString("tbAboEndDate.ToolTip"));
            // 
            // tbRfidId
            // 
            resources.ApplyResources(tbRfidId, "tbRfidId");
            tbRfidId.Name = "tbRfidId";
            tbRfidId.ReadOnly = true;
            tbRfidId.TabStop = false;
            toolTip1.SetToolTip(tbRfidId, resources.GetString("tbRfidId.ToolTip"));
            // 
            // labelRfidId
            // 
            resources.ApplyResources(labelRfidId, "labelRfidId");
            labelRfidId.Name = "labelRfidId";
            toolTip1.SetToolTip(labelRfidId, resources.GetString("labelRfidId.ToolTip"));
            // 
            // bPushMasterTokens
            // 
            resources.ApplyResources(bPushMasterTokens, "bPushMasterTokens");
            bPushMasterTokens.Name = "bPushMasterTokens";
            toolTip1.SetToolTip(bPushMasterTokens, resources.GetString("bPushMasterTokens.ToolTip"));
            bPushMasterTokens.UseVisualStyleBackColor = true;
            bPushMasterTokens.Click += bPushMasterTokens_Click;
            // 
            // rfidTimer
            // 
            rfidTimer.Interval = 500;
            rfidTimer.Tick += rfidTimer_Tick;
            // 
            // MainForm
            // 
            AcceptButton = bSubmit;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(tbAboEndDate);
            Controls.Add(tbRfidId);
            Controls.Add(labelRfidId);
            Controls.Add(bBuyAbo);
            Controls.Add(label3);
            Controls.Add(tbCredits);
            Controls.Add(bBuyCredits);
            Controls.Add(label1);
            Controls.Add(bPrint);
            Controls.Add(bPushMasterTokens);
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
            FormBorderStyle = FormBorderStyle.Fixed3D;
            HelpButton = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            toolTip1.SetToolTip(this, resources.GetString("$this.ToolTip"));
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
		private Button bPushMasterTokens;
		private Label label1;
		private Button bBuyCredits;
		private TextBox tbCredits;
		private Label label3;
		private Button bBuyAbo;
		private TextBox tbAboEndDate;
		private TextBox tbRfidId;
		private Label labelRfidId;
		private System.Windows.Forms.Timer rfidTimer;
	}
}
