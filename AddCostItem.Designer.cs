namespace NuF_User_Administration {
	partial class AddCostItem {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddCostItem));
            label1 = new Label();
            rtbDescription = new RichTextBox();
            label2 = new Label();
            bClose = new Button();
            nudCost = new NumericUpDown();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCost).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(367, 15);
            label1.TabIndex = 0;
            label1.Text = "Beschreibung: z.B. verbrauchte Materialien oder Schulungsgebühren";
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(12, 27);
            rtbDescription.MaxLength = 999;
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(499, 126);
            rtbDescription.TabIndex = 1;
            rtbDescription.Text = "";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 172);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 2;
            label2.Text = "Rechnung:";
            // 
            // bClose
            // 
            bClose.Location = new Point(348, 161);
            bClose.Name = "bClose";
            bClose.Size = new Size(163, 37);
            bClose.TabIndex = 4;
            bClose.Text = "Fertig";
            bClose.UseVisualStyleBackColor = true;
            bClose.Click += bClose_Click;
            // 
            // nudCost
            // 
            nudCost.DecimalPlaces = 2;
            nudCost.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudCost.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudCost.Location = new Point(82, 165);
            nudCost.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudCost.Name = "nudCost";
            nudCost.Size = new Size(88, 29);
            nudCost.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(176, 172);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 5;
            label3.Text = "Euro";
            // 
            // AddCostItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(523, 206);
            Controls.Add(nudCost);
            Controls.Add(label3);
            Controls.Add(bClose);
            Controls.Add(label2);
            Controls.Add(rtbDescription);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            Name = "AddCostItem";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Einen weiteren Kostenpunkt hinzufügen";
            ((System.ComponentModel.ISupportInitialize)nudCost).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
		private RichTextBox rtbDescription;
		private Label label2;
		private Button bClose;
		private NumericUpDown nudCost;
		private Label label3;
	}
}