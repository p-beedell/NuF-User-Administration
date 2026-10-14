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
			comboTables = new ComboBox();
			dataGridView = new DataGridView();
			button1 = new Button();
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
			dataGridView.Size = new Size(800, 397);
			dataGridView.TabIndex = 4;
			// 
			// button1
			// 
			button1.Location = new Point(517, 424);
			button1.Name = "button1";
			button1.Size = new Size(169, 27);
			button1.TabIndex = 5;
			button1.Text = "Keep changes";
			button1.UseVisualStyleBackColor = true;
			button1.Click += button1_Click;
			// 
			// DataDirect
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(button1);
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
		private Button button1;
	}
}