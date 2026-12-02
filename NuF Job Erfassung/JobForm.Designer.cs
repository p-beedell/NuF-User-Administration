namespace NuF_Job_Erfassung;

partial class JobForm {
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.DataGridView _grid = null!;
    private System.Windows.Forms.Button _bSave = null!;
    private System.Windows.Forms.Button _bCancel = null!;
    private System.Windows.Forms.Label _lbUser = null!;
    private System.Windows.Forms.Label _lbTotal = null!;

    protected override void Dispose(bool disposing) {
        if (disposing && (components != null)) {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent() {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JobForm));
        _grid = new DataGridView();
        _bSave = new Button();
        _bCancel = new Button();
        _lbUser = new Label();
        _lbTotal = new Label();
        Description = new DataGridViewTextBoxColumn();
        Minutes = new DataGridViewTextBoxColumn();
        Rate = new DataGridViewTextBoxColumn();
        Cost = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        SuspendLayout();
        // 
        // _grid
        // 
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _grid.Columns.AddRange(new DataGridViewColumn[] { Description, Minutes, Rate, Cost });
        _grid.Location = new Point(12, 40);
        _grid.Name = "_grid";
        _grid.RowHeadersVisible = false;
        _grid.Size = new Size(736, 360);
        _grid.TabIndex = 1;
        // 
        // _bSave
        // 
        _bSave.Location = new Point(440, 440);
        _bSave.Name = "_bSave";
        _bSave.Size = new Size(170, 28);
        _bSave.TabIndex = 3;
        _bSave.Text = "Speichern und beenden";
        _bSave.UseVisualStyleBackColor = true;
        // 
        // _bCancel
        // 
        _bCancel.Location = new Point(618, 440);
        _bCancel.Name = "_bCancel";
        _bCancel.Size = new Size(130, 28);
        _bCancel.TabIndex = 4;
        _bCancel.Text = "Abbrechen";
        _bCancel.UseVisualStyleBackColor = true;
        // 
        // _lbUser
        // 
        _lbUser.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lbUser.Location = new Point(12, 10);
        _lbUser.Name = "_lbUser";
        _lbUser.Size = new Size(736, 24);
        _lbUser.TabIndex = 0;
        // 
        // _lbTotal
        // 
        _lbTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lbTotal.Location = new Point(12, 410);
        _lbTotal.Name = "_lbTotal";
        _lbTotal.Size = new Size(500, 24);
        _lbTotal.TabIndex = 2;
        // 
        // Description
        // 
        Description.HeaderText = "Arbeit";
        Description.Name = "Description";
        // 
        // Minutes
        // 
        Minutes.HeaderText = "Dauer (Min.)";
        Minutes.Name = "Minutes";
        // 
        // Rate
        // 
        Rate.HeaderText = "Preis je Min.";
        Rate.Name = "Rate";
        // 
        // Cost
        // 
        Cost.HeaderText = "Kosten";
        Cost.Name = "Cost";
        Cost.ReadOnly = true;
        // 
        // JobForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 480);
        Controls.Add(_lbUser);
        Controls.Add(_grid);
        Controls.Add(_lbTotal);
        Controls.Add(_bSave);
        Controls.Add(_bCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "JobForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Arbeiten erfassen";
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        ResumeLayout(false);
    }

    private DataGridViewTextBoxColumn Description;
    private DataGridViewTextBoxColumn Minutes;
    private DataGridViewTextBoxColumn Rate;
    private DataGridViewTextBoxColumn Cost;
}
