namespace NuF_User_Administration {
	partial class EinführungErfassen {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EinführungErfassen));
            label7 = new Label();
            label2 = new Label();
            bSubmit = new Button();
            label9 = new Label();
            dtTrainingDate = new DateTimePicker();
            label5 = new Label();
            label1 = new Label();
            tbFirstName = new TextBox();
            tbTrainer = new TextBox();
            tbLastName = new TextBox();
            tbDevice = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 49);
            label7.Name = "label7";
            label7.Size = new Size(65, 15);
            label7.TabIndex = 19;
            label7.Text = "Nachname";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 15);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 18;
            label2.Text = "Vorname";
            // 
            // bSubmit
            // 
            bSubmit.Enabled = false;
            bSubmit.Location = new Point(269, 168);
            bSubmit.Name = "bSubmit";
            bSubmit.Size = new Size(74, 52);
            bSubmit.TabIndex = 6;
            bSubmit.Text = "Submit";
            bSubmit.UseVisualStyleBackColor = true;
            bSubmit.Click += bSubmit_Click;
            // 
            // label9
            // 
            label9.Location = new Point(12, 117);
            label9.MaximumSize = new Size(80, 0);
            label9.Name = "label9";
            label9.Size = new Size(80, 20);
            label9.TabIndex = 24;
            label9.Text = "Ausbilder";
            // 
            // dtTrainingDate
            // 
            dtTrainingDate.Location = new Point(115, 150);
            dtTrainingDate.Name = "dtTrainingDate";
            dtTrainingDate.Size = new Size(136, 23);
            dtTrainingDate.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 156);
            label5.Name = "label5";
            label5.Size = new Size(97, 15);
            label5.TabIndex = 23;
            label5.Text = "Schulungsdatum";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 83);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 26;
            label1.Text = "Gerät";
            // 
            // tbFirstName
            // 
            tbFirstName.Location = new Point(98, 13);
            tbFirstName.MaxLength = 99;
            tbFirstName.Name = "tbFirstName";
            tbFirstName.ReadOnly = true;
            tbFirstName.Size = new Size(262, 23);
            tbFirstName.TabIndex = 2;
            // 
            // tbTrainer
            // 
            tbTrainer.Location = new Point(98, 107);
            tbTrainer.MaxLength = 99;
            tbTrainer.Name = "tbTrainer";
            tbTrainer.Size = new Size(262, 23);
            tbTrainer.TabIndex = 1;
            tbTrainer.TextChanged += tbTrainer_TextChanged;
            // 
            // tbLastName
            // 
            tbLastName.Location = new Point(98, 44);
            tbLastName.MaxLength = 99;
            tbLastName.Name = "tbLastName";
            tbLastName.ReadOnly = true;
            tbLastName.Size = new Size(262, 23);
            tbLastName.TabIndex = 3;
            // 
            // tbDevice
            // 
            tbDevice.Location = new Point(98, 76);
            tbDevice.MaxLength = 99;
            tbDevice.Name = "tbDevice";
            tbDevice.ReadOnly = true;
            tbDevice.Size = new Size(262, 23);
            tbDevice.TabIndex = 4;
            // 
            // label3
            // 
            label3.Location = new Point(12, 187);
            label3.Name = "label3";
            label3.Size = new Size(251, 39);
            label3.TabIndex = 31;
            label3.Text = "Vergessen Sie nicht, die Unterschriften auf dem Anmeldeformular zu erfassen.";
            // 
            // EinführungErfassen
            // 
            AcceptButton = bSubmit;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 235);
            Controls.Add(label3);
            Controls.Add(tbDevice);
            Controls.Add(tbLastName);
            Controls.Add(tbTrainer);
            Controls.Add(tbFirstName);
            Controls.Add(label1);
            Controls.Add(label9);
            Controls.Add(dtTrainingDate);
            Controls.Add(label5);
            Controls.Add(bSubmit);
            Controls.Add(label7);
            Controls.Add(label2);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EinführungErfassen";
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dokumentieren Sie die Einführung eines neuen Geräts.";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label7;
		private Label label2;
		private Button bSubmit;
		private Label label9;
		private DateTimePicker dtTrainingDate;
		private Label label5;
		private Label label1;
		private TextBox tbFirstName;
		private TextBox tbTrainer;
		private TextBox tbLastName;
		private TextBox tbDevice;
		private Label label3;
	}
}