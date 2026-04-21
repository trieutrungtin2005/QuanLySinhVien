namespace DoAnCoSo1.SinhVien
{
    partial class FrmTKB
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvTKB;

        private System.Windows.Forms.BindingSource sVXemTKBBindingSource;
        private DuLieu duLieu;
        private DuLieuTableAdapters.SVXemTKBTableAdapter sVXemTKBTableAdapter;

        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvTKB = new System.Windows.Forms.DataGridView();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTiet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenLop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sVXemTKBBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.duLieu = new DoAnCoSo1.DuLieu();
            this.sVXemTKBTableAdapter = new DoAnCoSo1.DuLieuTableAdapters.SVXemTKBTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTKB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sVXemTKBBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.duLieu)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvTKB);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(939, 515);
            this.panel1.TabIndex = 0;
            // 
            // dgvTKB
            // 
            this.dgvTKB.AutoGenerateColumns = false;
            this.dgvTKB.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTKB.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHoTen,
            this.colThu,
            this.colTiet,
            this.colTenLop,
            this.colTenMon});
            this.dgvTKB.DataSource = this.sVXemTKBBindingSource;
            this.dgvTKB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTKB.Location = new System.Drawing.Point(0, 0);
            this.dgvTKB.Name = "dgvTKB";
            this.dgvTKB.Size = new System.Drawing.Size(939, 515);
            this.dgvTKB.TabIndex = 0;
            // 
            // colHoTen
            // 
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.Name = "colHoTen";
            // 
            // colThu
            // 
            this.colThu.DataPropertyName = "Thu";
            this.colThu.HeaderText = "Thứ";
            this.colThu.Name = "colThu";
            // 
            // colTiet
            // 
            this.colTiet.DataPropertyName = "Tiet";
            this.colTiet.HeaderText = "Tiết";
            this.colTiet.Name = "colTiet";
            // 
            // colTenLop
            // 
            this.colTenLop.DataPropertyName = "TenLop";
            this.colTenLop.HeaderText = "Tên lớp";
            this.colTenLop.Name = "colTenLop";
            // 
            // colTenMon
            // 
            this.colTenMon.DataPropertyName = "TenMon";
            this.colTenMon.HeaderText = "Tên môn";
            this.colTenMon.Name = "colTenMon";
            // 
            // sVXemTKBBindingSource
            // 
            this.sVXemTKBBindingSource.DataMember = "SVXemTKB";
            this.sVXemTKBBindingSource.DataSource = this.duLieu;
            // 
            // duLieu
            // 
            this.duLieu.DataSetName = "DuLieu";
            this.duLieu.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sVXemTKBTableAdapter
            // 
            this.sVXemTKBTableAdapter.ClearBeforeFill = true;
            // 
            // FrmTKB
            // 
            this.ClientSize = new System.Drawing.Size(939, 515);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmTKB";
            this.Text = "Xem Thời Khóa Biểu";
            this.Load += new System.EventHandler(this.FrmTKB_Load_1);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTKB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sVXemTKBBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.duLieu)).EndInit();
            this.ResumeLayout(false);

        }
    }
}