namespace NuF_Job_Erfassung;

partial class TokenForm {
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.TextBox _tbToken = null!;
    private System.Windows.Forms.Label _lbStatus = null!;

    protected override void Dispose(bool disposing) {
        if (disposing && (components != null)) {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent() {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TokenForm));
        _tbToken = new TextBox();
        _lbStatus = new Label();
        SuspendLayout();
        // 
        // _tbToken
        // 
        _tbToken.Location = new Point(20, 70);
        _tbToken.Name = "_tbToken";
        _tbToken.Size = new Size(380, 30);
        _tbToken.TabIndex = 1;
        // 
        // _lbStatus
        // 
        _lbStatus.Font = new Font("Segoe UI", 12F);
        _lbStatus.Location = new Point(20, 20);
        _lbStatus.Name = "_lbStatus";
        _lbStatus.Size = new Size(380, 40);
        _lbStatus.TabIndex = 0;
        _lbStatus.Text = "Bitte Token auflegen...";
        // 
        // TokenForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 160);
        Controls.Add(_lbStatus);
        Controls.Add(_tbToken);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TokenForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Token-Anmeldung";
        ResumeLayout(false);
    }
}
