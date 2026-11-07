namespace NuF_User_Administration {
	partial class DataDirect {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataDirect));
            comboTables = new ComboBox();
            dataGridView = new DataGridView();
            bCommit = new Button();
            bExport = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // comboTables
            // 
            comboTables.Dock = DockStyle.Top;
            comboTables.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTables.FormattingEnabled = true;
            comboTables.Location = new Point(0, 0);
            comboTables.Name = "comboTables";
            comboTables.Size = new Size(800, 23);
            comboTables.TabIndex = 3;
            comboTables.SelectedIndexChanged += comboTables_SelectedIndexChanged;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Dock = DockStyle.Top;
            dataGridView.Location = new Point(0, 23);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(800, 387);
            dataGridView.TabIndex = 4;
            // 
            // bCommit
            // 
            bCommit.Location = new Point(684, 416);
            bCommit.Name = "bCommit";
            bCommit.Size = new Size(104, 27);
            bCommit.TabIndex = 5;
            bCommit.Text = "Keep changes";
            bCommit.UseVisualStyleBackColor = true;
            bCommit.Click += bCommit_Click;
            // 
            // bExport
            // 
            bExport.Location = new Point(12, 416);
            bExport.Name = "bExport";
            bExport.Size = new Size(104, 27);
            bExport.TabIndex = 6;
            bExport.Text = "Export to Excel";
            bExport.UseVisualStyleBackColor = true;
            bExport.Click += bExport_Click;
            // 
            // DataDirect
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bExport);
            Controls.Add(bCommit);
            Controls.Add(dataGridView);
            Controls.Add(comboTables);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimizeBox = false;
            Name = "DataDirect";
            StartPosition = FormStartPosition.CenterParent;
            Text = "DataDirect";
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboTables;
		private DataGridView dataGridView;
		private Button bCommit;
		private Button bExport;
	}
}