using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmQLHP : Form
    {
        Panel panelTop;
        Panel panelInput;
        Panel panelTable;

        Label lblTitle;

        Label lblMaSV;
        Label lblHocKy;
        Label lblSoTien;

        TextBox txtMaSV;
        TextBox txtSoTien;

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
            this.btnChuaDongHP = new System.Windows.Forms.Button();
            this.btnDaDongHP = new System.Windows.Forms.Button();
            this.cbTrangThai = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cbHocKy = new System.Windows.Forms.ComboBox();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.lblHocKy = new System.Windows.Forms.Label();
            this.lblSoTien = new System.Windows.Forms.Label();
            this.txtSoTien = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnTim = new System.Windows.Forms.Button();
            this.panelTable = new System.Windows.Forms.Panel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.txtDaThu = new System.Windows.Forms.TextBox();
            this.txtConNo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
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
            this.panelTop.Size = new System.Drawing.Size(1028, 60);
            this.panelTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(203, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ HỌC PHÍ";
            // 
            // panelInput
            // 
            this.panelInput.Controls.Add(this.label2);
            this.panelInput.Controls.Add(this.label1);
            this.panelInput.Controls.Add(this.txtConNo);
            this.panelInput.Controls.Add(this.txtDaThu);
            this.panelInput.Controls.Add(this.btnChuaDongHP);
            this.panelInput.Controls.Add(this.btnDaDongHP);
            this.panelInput.Controls.Add(this.cbTrangThai);
            this.panelInput.Controls.Add(this.lblTrangThai);
            this.panelInput.Controls.Add(this.cbHocKy);
            this.panelInput.Controls.Add(this.lblMaSV);
            this.panelInput.Controls.Add(this.txtMaSV);
            this.panelInput.Controls.Add(this.lblHocKy);
            this.panelInput.Controls.Add(this.lblSoTien);
            this.panelInput.Controls.Add(this.txtSoTien);
            this.panelInput.Controls.Add(this.btnThem);
            this.panelInput.Controls.Add(this.btnSua);
            this.panelInput.Controls.Add(this.btnXoa);
            this.panelInput.Controls.Add(this.btnTim);
            this.panelInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInput.Location = new System.Drawing.Point(0, 60);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(1028, 120);
            this.panelInput.TabIndex = 1;
            // 
            // btnChuaDongHP
            // 
            this.btnChuaDongHP.BackColor = System.Drawing.Color.Red;
            this.btnChuaDongHP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuaDongHP.ForeColor = System.Drawing.Color.White;
            this.btnChuaDongHP.Location = new System.Drawing.Point(801, 60);
            this.btnChuaDongHP.Name = "btnChuaDongHP";
            this.btnChuaDongHP.Size = new System.Drawing.Size(215, 23);
            this.btnChuaDongHP.TabIndex = 14;
            this.btnChuaDongHP.Text = "Tổng hợp sinh viên chưa đóng học phí";
            this.btnChuaDongHP.UseVisualStyleBackColor = false;
            this.btnChuaDongHP.Click += new System.EventHandler(this.btnChuaDongHP_Click);
            // 
            // btnDaDongHP
            // 
            this.btnDaDongHP.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnDaDongHP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDaDongHP.ForeColor = System.Drawing.Color.White;
            this.btnDaDongHP.Location = new System.Drawing.Point(537, 60);
            this.btnDaDongHP.Name = "btnDaDongHP";
            this.btnDaDongHP.Size = new System.Drawing.Size(227, 23);
            this.btnDaDongHP.TabIndex = 13;
            this.btnDaDongHP.Text = "Tổng hợp sinh viên đã đóng học phí";
            this.btnDaDongHP.UseVisualStyleBackColor = false;
            this.btnDaDongHP.Click += new System.EventHandler(this.btnDaDongHP_Click);
            // 
            // cbTrangThai
            // 
            this.cbTrangThai.FormattingEnabled = true;
            this.cbTrangThai.Items.AddRange(new object[] {
            "Đã đóng",
            "Chưa đóng"});
            this.cbTrangThai.Location = new System.Drawing.Point(879, 18);
            this.cbTrangThai.Name = "cbTrangThai";
            this.cbTrangThai.Size = new System.Drawing.Size(137, 21);
            this.cbTrangThai.TabIndex = 12;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(798, 20);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(74, 23);
            this.lblTrangThai.TabIndex = 11;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // cbHocKy
            // 
            this.cbHocKy.FormattingEnabled = true;
            this.cbHocKy.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4"});
            this.cbHocKy.Location = new System.Drawing.Point(351, 19);
            this.cbHocKy.Name = "cbHocKy";
            this.cbHocKy.Size = new System.Drawing.Size(150, 21);
            this.cbHocKy.TabIndex = 10;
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
            // lblHocKy
            // 
            this.lblHocKy.Location = new System.Drawing.Point(270, 20);
            this.lblHocKy.Name = "lblHocKy";
            this.lblHocKy.Size = new System.Drawing.Size(75, 23);
            this.lblHocKy.TabIndex = 2;
            this.lblHocKy.Text = "Học kỳ";
            // 
            // lblSoTien
            // 
            this.lblSoTien.Location = new System.Drawing.Point(534, 20);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.Size = new System.Drawing.Size(74, 23);
            this.lblSoTien.TabIndex = 4;
            this.lblSoTien.Text = "Số Tiền";
            // 
            // txtSoTien
            // 
            this.txtSoTien.Location = new System.Drawing.Point(614, 20);
            this.txtSoTien.Name = "txtSoTien";
            this.txtSoTien.Size = new System.Drawing.Size(150, 20);
            this.txtSoTien.TabIndex = 5;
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
            this.panelTable.Size = new System.Drawing.Size(1028, 380);
            this.panelTable.TabIndex = 0;
            // 
            // dgv
            // 
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 0);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(1028, 380);
            this.dgv.TabIndex = 0;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // 
            // txtDaThu
            // 
            this.txtDaThu.Location = new System.Drawing.Point(614, 91);
            this.txtDaThu.Name = "txtDaThu";
            this.txtDaThu.Size = new System.Drawing.Size(150, 20);
            this.txtDaThu.TabIndex = 17;
            // 
            // txtConNo
            // 
            this.txtConNo.Location = new System.Drawing.Point(879, 91);
            this.txtConNo.Name = "txtConNo";
            this.txtConNo.Size = new System.Drawing.Size(137, 20);
            this.txtConNo.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(534, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 23);
            this.label1.TabIndex = 19;
            this.label1.Text = "Tiền đã thu";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(798, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 23);
            this.label2.TabIndex = 20;
            this.label2.Text = "Tiền còn nợ";
            // 
            // FrmQLHP
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1028, 560);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmQLHP";
            this.Load += new System.EventHandler(this.FrmQLHP_Load_1);
            this.panelTop.ResumeLayout(false);
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.panelTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        private ComboBox cbHocKy;
        private Label lblTrangThai;
        private ComboBox cbTrangThai;
        private Button btnChuaDongHP;
        private Button btnDaDongHP;
        private TextBox txtConNo;
        private TextBox txtDaThu;
        private Label label2;
        private Label label1;
    }
}