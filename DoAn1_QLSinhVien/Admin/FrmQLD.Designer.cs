using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmQLD : Form
    {
        Panel panelTop;
        Panel panelInput;
        Panel panelTable;

        Label lblTitle;

        Label lblMaSV;
        Label lblMaMon;
        Label lblDiemQT;

        TextBox txtMaSV;
        TextBox txtDiemQT;

        Button btnThem;
        Button btnSua;
        Button btnXoa;
        Button btnTim;

        DataGridView dgv;

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelInput = new System.Windows.Forms.Panel();
            this.btnXepHangSV = new System.Windows.Forms.Button();
            this.btn = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnDiemTB = new System.Windows.Forms.Button();
            this.cbMaMon = new System.Windows.Forms.ComboBox();
            this.lblDiemThi = new System.Windows.Forms.Label();
            this.txtDiemThi = new System.Windows.Forms.TextBox();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.lblMaMon = new System.Windows.Forms.Label();
            this.lblDiemQT = new System.Windows.Forms.Label();
            this.txtDiemQT = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnTim = new System.Windows.Forms.Button();
            this.panelTable = new System.Windows.Forms.Panel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.panelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1283, 60);
            this.panelTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(155, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ ĐIỂM";
            // 
            // panelInput
            // 
            this.panelInput.Controls.Add(this.btnXepHangSV);
            this.panelInput.Controls.Add(this.btn);
            this.panelInput.Controls.Add(this.btnReset);
            this.panelInput.Controls.Add(this.btnDiemTB);
            this.panelInput.Controls.Add(this.cbMaMon);
            this.panelInput.Controls.Add(this.lblDiemThi);
            this.panelInput.Controls.Add(this.txtDiemThi);
            this.panelInput.Controls.Add(this.lblMaSV);
            this.panelInput.Controls.Add(this.txtMaSV);
            this.panelInput.Controls.Add(this.lblMaMon);
            this.panelInput.Controls.Add(this.lblDiemQT);
            this.panelInput.Controls.Add(this.txtDiemQT);
            this.panelInput.Controls.Add(this.btnThem);
            this.panelInput.Controls.Add(this.btnSua);
            this.panelInput.Controls.Add(this.btnXoa);
            this.panelInput.Controls.Add(this.btnTim);
            this.panelInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInput.Location = new System.Drawing.Point(0, 60);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(1283, 120);
            this.panelInput.TabIndex = 1;
            // 
            // btnXepHangSV
            // 
            this.btnXepHangSV.BackColor = System.Drawing.Color.DimGray;
            this.btnXepHangSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXepHangSV.ForeColor = System.Drawing.Color.White;
            this.btnXepHangSV.Location = new System.Drawing.Point(773, 60);
            this.btnXepHangSV.Name = "btnXepHangSV";
            this.btnXepHangSV.Size = new System.Drawing.Size(181, 23);
            this.btnXepHangSV.TabIndex = 17;
            this.btnXepHangSV.Text = "Top 5 sinh viên điểm cao nhất";
            this.btnXepHangSV.UseVisualStyleBackColor = false;
            this.btnXepHangSV.Click += new System.EventHandler(this.btnXepHang_Click);
            // 
            // btn
            // 
            this.btn.BackColor = System.Drawing.Color.DimGray;
            this.btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn.ForeColor = System.Drawing.Color.White;
            this.btn.Location = new System.Drawing.Point(960, 60);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(184, 23);
            this.btn.TabIndex = 16;
            this.btn.Text = "Top 5 sinh viên điểm thấp nhất";
            this.btn.UseVisualStyleBackColor = false;
            this.btn.Click += new System.EventHandler(this.btnTop5Thap_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(251, 89);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 15;
            this.btnReset.Text = "Làm mới ";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnDiemTB
            // 
            this.btnDiemTB.BackColor = System.Drawing.Color.DimGray;
            this.btnDiemTB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiemTB.ForeColor = System.Drawing.Color.White;
            this.btnDiemTB.Location = new System.Drawing.Point(583, 60);
            this.btnDiemTB.Name = "btnDiemTB";
            this.btnDiemTB.Size = new System.Drawing.Size(184, 23);
            this.btnDiemTB.TabIndex = 14;
            this.btnDiemTB.Text = "Tính điểm trung bình và xếp loại";
            this.btnDiemTB.UseVisualStyleBackColor = false;
            this.btnDiemTB.Click += new System.EventHandler(this.btnDiemTB_Click);
            // 
            // cbMaMon
            // 
            this.cbMaMon.FormattingEnabled = true;
            this.cbMaMon.Location = new System.Drawing.Point(381, 19);
            this.cbMaMon.Name = "cbMaMon";
            this.cbMaMon.Size = new System.Drawing.Size(170, 21);
            this.cbMaMon.TabIndex = 1;
            // 
            // lblDiemThi
            // 
            this.lblDiemThi.Location = new System.Drawing.Point(861, 23);
            this.lblDiemThi.Name = "lblDiemThi";
            this.lblDiemThi.Size = new System.Drawing.Size(84, 23);
            this.lblDiemThi.TabIndex = 10;
            this.lblDiemThi.Text = "Điểm Quá Trình";
            // 
            // txtDiemThi
            // 
            this.txtDiemThi.Location = new System.Drawing.Point(975, 20);
            this.txtDiemThi.Name = "txtDiemThi";
            this.txtDiemThi.Size = new System.Drawing.Size(132, 20);
            this.txtDiemThi.TabIndex = 11;
            // 
            // lblMaSV
            // 
            this.lblMaSV.Location = new System.Drawing.Point(20, 20);
            this.lblMaSV.Name = "lblMaSV";
            this.lblMaSV.Size = new System.Drawing.Size(74, 23);
            this.lblMaSV.TabIndex = 0;
            this.lblMaSV.Text = "Mã SV";
            // 
            // txtMaSV
            // 
            this.txtMaSV.Location = new System.Drawing.Point(100, 20);
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Size = new System.Drawing.Size(150, 20);
            this.txtMaSV.TabIndex = 1;
            // 
            // lblMaMon
            // 
            this.lblMaMon.Location = new System.Drawing.Point(300, 20);
            this.lblMaMon.Name = "lblMaMon";
            this.lblMaMon.Size = new System.Drawing.Size(75, 23);
            this.lblMaMon.TabIndex = 2;
            this.lblMaMon.Text = "Mã môn";
            // 
            // lblDiemQT
            // 
            this.lblDiemQT.Location = new System.Drawing.Point(580, 23);
            this.lblDiemQT.Name = "lblDiemQT";
            this.lblDiemQT.Size = new System.Drawing.Size(84, 23);
            this.lblDiemQT.TabIndex = 4;
            this.lblDiemQT.Text = "Điểm Quá Trình";
            // 
            // txtDiemQT
            // 
            this.txtDiemQT.Location = new System.Drawing.Point(694, 20);
            this.txtDiemQT.Name = "txtDiemQT";
            this.txtDiemQT.Size = new System.Drawing.Size(132, 20);
            this.txtDiemQT.TabIndex = 5;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(100, 60);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(200, 60);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.Firebrick;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(300, 60);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(400, 60);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(75, 23);
            this.btnTim.TabIndex = 9;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // panelTable
            // 
            this.panelTable.Controls.Add(this.dgv);
            this.panelTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTable.Location = new System.Drawing.Point(0, 180);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new System.Drawing.Size(1283, 482);
            this.panelTable.TabIndex = 0;
            // 
            // dgv
            // 
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 0);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(1283, 482);
            this.dgv.TabIndex = 0;
            // 
            // FrmQLD
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1283, 662);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmQLD";
            this.Load += new System.EventHandler(this.FrmQLD_Load_1);
            this.panelTop.ResumeLayout(false);
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.panelTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        private Label lblDiemThi;
        private TextBox txtDiemThi;
        private ComboBox cbMaMon;
        private Button btnDiemTB;
        private Button btnReset;
        private Button btnXepHangSV;
        private Button btn;
    }
}