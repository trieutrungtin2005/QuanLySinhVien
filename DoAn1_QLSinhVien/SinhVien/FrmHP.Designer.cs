namespace DoAnCoSo1.SinhVien
{
    partial class FrmHP
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvHP;

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvHP = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHP)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvHP);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(900, 500);
            this.panel1.TabIndex = 0;
            // 
            // dgvHP
            // 
            this.dgvHP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHP.Location = new System.Drawing.Point(0, 0);
            this.dgvHP.Name = "dgvHP";
            this.dgvHP.Size = new System.Drawing.Size(900, 500);
            this.dgvHP.TabIndex = 0;
            // 
            // FrmHP
            // 
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmHP";
            this.Text = "Học Phí";
            this.Load += new System.EventHandler(this.FrmHP_Load_1);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHP)).EndInit();
            this.ResumeLayout(false);

        }
    }
}