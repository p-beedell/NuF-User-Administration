namespace NuF_User_Administration {
	partial class Bezahlung {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bezahlung));
            bPrint = new Button();
            bAddCostItem = new Button();
            bPaid = new Button();
            gbCharges = new GroupBox();
            dgvItems = new DataGridView();
            lbPaymentMethod = new ListBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            tbTotalCost = new TextBox();
            gbCharges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // bPrint
            // 
            bPrint.Location = new Point(401, 162);
            bPrint.Name = "bPrint";
            bPrint.Size = new Size(107, 34);
            bPrint.TabIndex = 0;
            bPrint.Text = "Ausdruck";
            bPrint.UseVisualStyleBackColor = true;
            bPrint.Click += bPrint_Click;
            // 
            // bAddCostItem
            // 
            bAddCostItem.Location = new Point(401, 30);
            bAddCostItem.Name = "bAddCostItem";
            bAddCostItem.Size = new Size(107, 65);
            bAddCostItem.TabIndex = 1;
            bAddCostItem.Text = "Zusätzlichen Artikel einfügen";
            bAddCostItem.UseVisualStyleBackColor = true;
            bAddCostItem.Click += bAddCostItem_Click;
            // 
            // bPaid
            // 
            bPaid.Enabled = false;
            bPaid.Location = new Point(401, 301);
            bPaid.Name = "bPaid";
            bPaid.Size = new Size(107, 49);
            bPaid.TabIndex = 2;
            bPaid.Text = "Bezahlt";
            bPaid.UseVisualStyleBackColor = true;
            bPaid.Click += bPaid_Click;
            // 
            // gbCharges
            // 
            gbCharges.Controls.Add(dgvItems);
            gbCharges.Location = new Point(12, 12);
            gbCharges.Name = "gbCharges";
            gbCharges.Size = new Size(383, 283);
            gbCharges.TabIndex = 3;
            gbCharges.TabStop = false;
            gbCharges.Text = "Kostenaufstellung";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AllowUserToResizeRows = false;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.Location = new Point(3, 19);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvItems.Size = new Size(377, 261);
            dgvItems.TabIndex = 0;
            // 
            // lbPaymentMethod
            // 
            lbPaymentMethod.FormattingEnabled = true;
            lbPaymentMethod.Items.AddRange(new object[] { "Bargeld", "PayPal", "Sonstige" });
            lbPaymentMethod.Location = new Point(90, 301);
            lbPaymentMethod.Name = "lbPaymentMethod";
            lbPaymentMethod.ScrollAlwaysVisible = true;
            lbPaymentMethod.Size = new Size(302, 49);
            lbPaymentMethod.TabIndex = 4;
            lbPaymentMethod.SelectedIndexChanged += lbPaymentMethod_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 321);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 5;
            label1.Text = "Zahlungsart";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tbTotalCost);
            groupBox1.Location = new Point(402, 246);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(106, 49);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Gesamtsumme";
            // 
            // tbTotalCost
            // 
            tbTotalCost.Dock = DockStyle.Fill;
            tbTotalCost.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tbTotalCost.Location = new Point(3, 19);
            tbTotalCost.Name = "tbTotalCost";
            tbTotalCost.Size = new Size(100, 23);
            tbTotalCost.TabIndex = 0;
            tbTotalCost.TextAlign = HorizontalAlignment.Right;
            // 
            // Bezahlung
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(516, 362);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(lbPaymentMethod);
            Controls.Add(gbCharges);
            Controls.Add(bPaid);
            Controls.Add(bAddCostItem);
            Controls.Add(bPrint);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Bezahlung";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Rechnung und Bezahlung erfassen";
            gbCharges.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bPrint;
		private Button bAddCostItem;
		private Button bPaid;
		private GroupBox gbCharges;
		private ListBox lbPaymentMethod;
		private Label label1;
		private GroupBox groupBox1;
		private TextBox tbTotalCost;
		private DataGridView dgvItems;
	}
}