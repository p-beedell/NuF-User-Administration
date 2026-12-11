namespace NuF_Job_Erfassung;

partial class JobForm {
    private System.ComponentModel.IContainer? components = null;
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
        _bSave = new Button();
        _bCancel = new Button();
        _lbUser = new Label();
        clActivity = new CheckedListBox();
        nudEstimatedDuration = new NumericUpDown();
        label1 = new Label();
        ((System.ComponentModel.ISupportInitialize)nudEstimatedDuration).BeginInit();
        SuspendLayout();
        // 
        // _bSave
        // 
        _bSave.Location = new Point(282, 150);
        _bSave.Name = "_bSave";
        _bSave.Size = new Size(151, 28);
        _bSave.TabIndex = 3;
        _bSave.Text = "Speichern und beenden";
        _bSave.UseVisualStyleBackColor = true;
        // 
        // _bCancel
        // 
        _bCancel.Location = new Point(181, 150);
        _bCancel.Name = "_bCancel";
        _bCancel.Size = new Size(95, 28);
        _bCancel.TabIndex = 4;
        _bCancel.Text = "Abbrechen";
        _bCancel.UseVisualStyleBackColor = true;
        // 
        // _lbUser
        // 
        _lbUser.BorderStyle = BorderStyle.FixedSingle;
        _lbUser.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lbUser.Location = new Point(12, 10);
        _lbUser.Name = "_lbUser";
        _lbUser.Size = new Size(421, 24);
        _lbUser.TabIndex = 0;
        // 
        // clActivity
        // 
        clActivity.FormattingEnabled = true;
        clActivity.Location = new Point(12, 48);
        clActivity.Name = "clActivity";
        clActivity.Size = new Size(153, 130);
        clActivity.TabIndex = 5;
        // 
        // nudEstimatedDuration
        // 
        nudEstimatedDuration.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
        nudEstimatedDuration.Location = new Point(181, 89);
        nudEstimatedDuration.Name = "nudEstimatedDuration";
        nudEstimatedDuration.Size = new Size(252, 43);
        nudEstimatedDuration.TabIndex = 6;
        // 
        // label1
        // 
        label1.Location = new Point(181, 48);
        label1.Name = "label1";
        label1.Size = new Size(252, 38);
        label1.TabIndex = 7;
        label1.Text = "Please enter the estimated duration for the selected activity in minutes";
        // 
        // JobForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(443, 190);
        Controls.Add(label1);
        Controls.Add(nudEstimatedDuration);
        Controls.Add(clActivity);
        Controls.Add(_lbUser);
        Controls.Add(_bSave);
        Controls.Add(_bCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "JobForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Arbeiten erfassen";
        ((System.ComponentModel.ISupportInitialize)nudEstimatedDuration).EndInit();
        ResumeLayout(false);
    }

    private CheckedListBox clActivity;
    private NumericUpDown nudEstimatedDuration;
    private Label label1;
}
