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
		private void InitializeComponent() {
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataDirect));
			dataGridView = new DataGridView();
			groupBox1 = new GroupBox();
			bExport = new Button();
			label1 = new Label();
			comboTables = new ComboBox();
			bCommit = new Button();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// dataGridView
			// 
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Dock = DockStyle.Top;
			dataGridView.Location = new Point(0, 0);
			dataGridView.Margin = new Padding(4, 5, 4, 5);
			dataGridView.Name = "dataGridView";
			dataGridView.RowHeadersWidth = 62;
			dataGridView.Size = new Size(1143, 663);
			dataGridView.TabIndex = 4;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(bExport);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(comboTables);
			groupBox1.Controls.Add(bCommit);
			groupBox1.Dock = DockStyle.Bottom;
			groupBox1.Location = new Point(0, 671);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(1143, 79);
			groupBox1.TabIndex = 8;
			groupBox1.TabStop = false;
			groupBox1.Text = "Select a table to show the content";
			// 
			// bExport
			// 
			bExport.Location = new Point(17, 32);
			bExport.Margin = new Padding(4, 5, 4, 5);
			bExport.Name = "bExport";
			bExport.Size = new Size(149, 33);
			bExport.TabIndex = 9;
			bExport.Text = "Export to Excel";
			bExport.UseVisualStyleBackColor = true;
			bExport.Click += bExport_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(182, 30);
			label1.Name = "label1";
			label1.Size = new Size(52, 25);
			label1.TabIndex = 8;
			label1.Text = "Table";
			// 
			// comboTables
			// 
			comboTables.DropDownStyle = ComboBoxStyle.DropDownList;
			comboTables.FormattingEnabled = true;
			comboTables.Location = new Point(241, 27);
			comboTables.Margin = new Padding(4, 5, 4, 5);
			comboTables.Name = "comboTables";
			comboTables.Size = new Size(692, 33);
			comboTables.TabIndex = 7;
			comboTables.SelectedIndexChanged += comboTables_SelectedIndexChanged;
			// 
			// bCommit
			// 
			bCommit.Location = new Point(963, 20);
			bCommit.Margin = new Padding(4, 5, 4, 5);
			bCommit.Name = "bCommit";
			bCommit.Size = new Size(149, 45);
			bCommit.TabIndex = 6;
			bCommit.Text = "Keep changes";
			bCommit.UseVisualStyleBackColor = true;
			bCommit.Click += bCommit_Click;
			// 
			// DataDirect
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1143, 750);
			Controls.Add(groupBox1);
			Controls.Add(dataGridView);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Margin = new Padding(4, 5, 4, 5);
			MinimizeBox = false;
			Name = "DataDirect";
			StartPosition = FormStartPosition.CenterParent;
			Text = "DataDirect";
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion
		private DataGridView dataGridView;
		private GroupBox groupBox1;
		private Button bExport;
		private Label label1;
		private ComboBox comboTables;
		private Button bCommit;
	}
}