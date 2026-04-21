namespace DoAnCoSo1.SinhVien
{
    partial class FrmXemDiem
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelMain;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMaSVText;
        private System.Windows.Forms.Label lblHoTenText;

        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.Label lblHoTen;

        private System.Windows.Forms.DataGridView dgvDiem;

        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemQT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemThi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemTB;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMaSVText = new System.Windows.Forms.Label();
            this.lblHoTenText = new System.Windows.Forms.Label();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.dgvDiem = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblMaSVText);
            this.panelTop.Controls.Add(this.lblHoTenText);
            this.panelTop.Controls.Add(this.lblMaSV);
            this.panelTop.Controls.Add(this.lblHoTen);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(864, 100);
            this.panelTop.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(250, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(256, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "XEM ĐIỂM SINH VIÊN";
            // 
            // lblMaSVText
            // 
            this.lblMaSVText.AutoSize = true;
            this.lblMaSVText.Location = new System.Drawing.Point(30, 60);
            this.lblMaSVText.Name = "lblMaSVText";
            this.lblMaSVText.Size = new System.Drawing.Size(40, 13);
            this.lblMaSVText.TabIndex = 1;
            this.lblMaSVText.Text = "MSSV:";
            // 
            // lblHoTenText
            // 
            this.lblHoTenText.AutoSize = true;
            this.lblHoTenText.Location = new System.Drawing.Point(300, 60);
            this.lblHoTenText.Name = "lblHoTenText";
            this.lblHoTenText.Size = new System.Drawing.Size(42, 13);
            this.lblHoTenText.TabIndex = 2;
            this.lblHoTenText.Text = "Họ tên:";
            // 
            // lblMaSV
            // 
            this.lblMaSV.AutoSize = true;
            this.lblMaSV.Location = new System.Drawing.Point(90, 60);
            this.lblMaSV.Name = "lblMaSV";
            this.lblMaSV.Size = new System.Drawing.Size(16, 13);
            this.lblMaSV.TabIndex = 3;
            this.lblMaSV.Text = "...";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(360, 60);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(16, 13);
            this.lblHoTen.TabIndex = 4;
            this.lblHoTen.Text = "...";
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.dgvDiem);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 100);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(864, 464);
            this.panelMain.TabIndex = 0;
            // 
            // dgvDiem
            // 
            this.dgvDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiem.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDiem.Location = new System.Drawing.Point(0, 0);
            this.dgvDiem.Name = "dgvDiem";
            this.dgvDiem.Size = new System.Drawing.Size(864, 464);
            this.dgvDiem.TabIndex = 0;
            // 
            // FrmXemDiem
            // 
            this.ClientSize = new System.Drawing.Size(864, 564);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmXemDiem";
            this.Text = "Xem Điểm";
            this.Load += new System.EventHandler(this.FrmXemDiem_Load_1);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).EndInit();
            this.ResumeLayout(false);

        }
    }
}