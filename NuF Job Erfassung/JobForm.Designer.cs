namespace NuF_Job_Erfassung;

partial class JobForm {
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Button _bSave = null!;
    private System.Windows.Forms.Label _lbUser = null!;
    private System.Windows.Forms.Label _lbTotal = null!;
    private System.Windows.Forms.FlowLayoutPanel _activityPanel = null!;

    protected override void Dispose(bool disposing) {
        if (disposing && (components != null)) {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent() {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JobForm));
        _bSave = new Button();
        _lbUser = new Label();
        nudEstimatedDuration = new NumericUpDown();
        label1 = new Label();
        groupBox1 = new GroupBox();
        _activityPanel = new FlowLayoutPanel();
        ((System.ComponentModel.ISupportInitialize)nudEstimatedDuration).BeginInit();
        groupBox1.SuspendLayout();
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
        // _lbUser
        // 
        _lbUser.BorderStyle = BorderStyle.FixedSingle;
        _lbUser.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lbUser.Location = new Point(12, 10);
        _lbUser.Name = "_lbUser";
        _lbUser.Size = new Size(421, 24);
        _lbUser.TabIndex = 0;
        // 
        // nudEstimatedDuration
        // 
        nudEstimatedDuration.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
        nudEstimatedDuration.Location = new Point(181, 89);
        nudEstimatedDuration.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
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
        label1.Text = "Bitte geben Sie die voraussichtliche Dauer der ausgewählten Aktivität in Minuten ein.";
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(_activityPanel);
        groupBox1.Location = new Point(12, 48);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(163, 131);
        groupBox1.TabIndex = 8;
        groupBox1.TabStop = false;
        groupBox1.Text = "Aktivitäten";
        // 
        // _activityPanel
        // 
        _activityPanel.Dock = DockStyle.Fill;
        _activityPanel.FlowDirection = FlowDirection.TopDown;
        _activityPanel.Location = new Point(3, 19);
        _activityPanel.Name = "_activityPanel";
        _activityPanel.Padding = new Padding(3);
        _activityPanel.Size = new Size(157, 109);
        _activityPanel.TabIndex = 0;
        _activityPanel.WrapContents = false;
        // 
        // JobForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(443, 190);
        Controls.Add(groupBox1);
        Controls.Add(label1);
        Controls.Add(nudEstimatedDuration);
        Controls.Add(_lbUser);
        Controls.Add(_bSave);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "JobForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Arbeiten erfassen";
        ((System.ComponentModel.ISupportInitialize)nudEstimatedDuration).EndInit();
        groupBox1.ResumeLayout(false);
        ResumeLayout(false);
    }
    private NumericUpDown nudEstimatedDuration;
    private Label label1;
    private GroupBox groupBox1;
}
