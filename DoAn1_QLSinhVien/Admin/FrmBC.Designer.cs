using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmBC : Form
    {
        Panel panelTop;
        Panel panelInput;
        Panel panelTable;

        Label lblTitle;
        Label lblChonBC;
        Button btnIn;

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelInput = new System.Windows.Forms.Panel();
            this.cbMaSV = new System.Windows.Forms.ComboBox();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.btnInDiem = new System.Windows.Forms.Button();
            this.btnInSVTheoKhoa = new System.Windows.Forms.Button();
            this.cbMaKhoa = new System.Windows.Forms.ComboBox();
            this.lblMaKhoa = new System.Windows.Forms.Label();
            this.cbMaLop = new System.Windows.Forms.ComboBox();
            this.lblMaLop = new System.Windows.Forms.Label();
            this.cbChonBC = new System.Windows.Forms.ComboBox();
            this.lblChonBC = new System.Windows.Forms.Label();
            this.btnIn = new System.Windows.Forms.Button();
            this.panelTable = new System.Windows.Forms.Panel();
            this.rpt = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panelTop.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.panelTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1119, 60);
            this.panelTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(190, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ BÁO CÁO";
            // 
            // panelInput
            // 
            this.panelInput.Controls.Add(this.cbMaSV);
            this.panelInput.Controls.Add(this.lblMaSV);
            this.panelInput.Controls.Add(this.btnInDiem);
            this.panelInput.Controls.Add(this.btnInSVTheoKhoa);
            this.panelInput.Controls.Add(this.cbMaKhoa);
            this.panelInput.Controls.Add(this.lblMaKhoa);
            this.panelInput.Controls.Add(this.cbMaLop);
            this.panelInput.Controls.Add(this.lblMaLop);
            this.panelInput.Controls.Add(this.cbChonBC);
            this.panelInput.Controls.Add(this.lblChonBC);
            this.panelInput.Controls.Add(this.btnIn);
            this.panelInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInput.Location = new System.Drawing.Point(0, 60);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(1119, 120);
            this.panelInput.TabIndex = 1;
            // 
            // cbMaSV
            // 
            this.cbMaSV.FormattingEnabled = true;
            this.cbMaSV.Location = new System.Drawing.Point(694, 74);
            this.cbMaSV.Name = "cbMaSV";
            this.cbMaSV.Size = new System.Drawing.Size(83, 21);
            this.cbMaSV.TabIndex = 16;
            // 
            // lblMaSV
            // 
            this.lblMaSV.Location = new System.Drawing.Point(633, 75);
            this.lblMaSV.Name = "lblMaSV";
            this.lblMaSV.Size = new System.Drawing.Size(55, 23);
            this.lblMaSV.TabIndex = 17;
            this.lblMaSV.Text = "Mã SV";
            // 
            // btnInDiem
            // 
            this.btnInDiem.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnInDiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInDiem.ForeColor = System.Drawing.Color.White;
            this.btnInDiem.Location = new System.Drawing.Point(478, 61);
            this.btnInDiem.Name = "btnInDiem";
            this.btnInDiem.Size = new System.Drawing.Size(114, 23);
            this.btnInDiem.TabIndex = 15;
            this.btnInDiem.Text = "In điểm của SV";
            this.btnInDiem.UseVisualStyleBackColor = false;
            this.btnInDiem.Click += new System.EventHandler(this.btnInDiem_Click);
            // 
            // btnInSVTheoKhoa
            // 
            this.btnInSVTheoKhoa.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnInSVTheoKhoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInSVTheoKhoa.ForeColor = System.Drawing.Color.White;
            this.btnInSVTheoKhoa.Location = new System.Drawing.Point(373, 61);
            this.btnInSVTheoKhoa.Name = "btnInSVTheoKhoa";
            this.btnInSVTheoKhoa.Size = new System.Drawing.Size(99, 23);
            this.btnInSVTheoKhoa.TabIndex = 14;
            this.btnInSVTheoKhoa.Text = "In SV theo khoa";
            this.btnInSVTheoKhoa.UseVisualStyleBackColor = false;
            this.btnInSVTheoKhoa.Click += new System.EventHandler(this.btnInSVTheoKhoa_Click);
            // 
            // cbMaKhoa
            // 
            this.cbMaKhoa.FormattingEnabled = true;
            this.cbMaKhoa.Location = new System.Drawing.Point(694, 47);
            this.cbMaKhoa.Name = "cbMaKhoa";
            this.cbMaKhoa.Size = new System.Drawing.Size(83, 21);
            this.cbMaKhoa.TabIndex = 12;
            // 
            // lblMaKhoa
            // 
            this.lblMaKhoa.Location = new System.Drawing.Point(633, 48);
            this.lblMaKhoa.Name = "lblMaKhoa";
            this.lblMaKhoa.Size = new System.Drawing.Size(55, 23);
            this.lblMaKhoa.TabIndex = 13;
            this.lblMaKhoa.Text = "Mã khoa";
            // 
            // cbMaLop
            // 
            this.cbMaLop.FormattingEnabled = true;
            this.cbMaLop.Location = new System.Drawing.Point(694, 20);
            this.cbMaLop.Name = "cbMaLop";
            this.cbMaLop.Size = new System.Drawing.Size(83, 21);
            this.cbMaLop.TabIndex = 10;
            // 
            // lblMaLop
            // 
            this.lblMaLop.Location = new System.Drawing.Point(633, 21);
            this.lblMaLop.Name = "lblMaLop";
            this.lblMaLop.Size = new System.Drawing.Size(55, 23);
            this.lblMaLop.TabIndex = 11;
            this.lblMaLop.Text = "Mã lớp";
            // 
            // cbChonBC
            // 
            this.cbChonBC.FormattingEnabled = true;
            this.cbChonBC.Items.AddRange(new object[] {
            "Danh sách sinh viên theo lớp",
            "Danh sách sinh viên theo khoa",
            "Danh sách điểm của sinh viên"});
            this.cbChonBC.Location = new System.Drawing.Point(381, 19);
            this.cbChonBC.Name = "cbChonBC";
            this.cbChonBC.Size = new System.Drawing.Size(170, 21);
            this.cbChonBC.TabIndex = 1;
            this.cbChonBC.SelectedIndexChanged += new System.EventHandler(this.cbChonBC_SelectedIndexChanged);
            // 
            // lblChonBC
            // 
            this.lblChonBC.Location = new System.Drawing.Point(275, 20);
            this.lblChonBC.Name = "lblChonBC";
            this.lblChonBC.Size = new System.Drawing.Size(100, 23);
            this.lblChonBC.TabIndex = 2;
            this.lblChonBC.Text = "Chọn loại báo cáo";
            // 
            // btnIn
            // 
            this.btnIn.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Location = new System.Drawing.Point(278, 60);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(89, 23);
            this.btnIn.TabIndex = 9;
            this.btnIn.Text = "In SV theo lớp";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // panelTable
            // 
            this.panelTable.Controls.Add(this.rpt);
            this.panelTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTable.Location = new System.Drawing.Point(0, 180);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new System.Drawing.Size(1119, 374);
            this.panelTable.TabIndex = 0;
            // 
            // rpt
            // 
            this.rpt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rpt.Location = new System.Drawing.Point(0, 0);
            this.rpt.Name = "rpt";
            this.rpt.ServerReport.BearerToken = null;
            this.rpt.Size = new System.Drawing.Size(1119, 374);
            this.rpt.TabIndex = 0;
            // 
            // FrmBC
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1119, 554);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmBC";
            this.Load += new System.EventHandler(this.FrmBC_Load_1);
            this.panelTop.ResumeLayout(false);
            this.panelInput.ResumeLayout(false);
            this.panelTable.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        private ComboBox cbChonBC;
        private Microsoft.Reporting.WinForms.ReportViewer rpt;
        private ComboBox cbMaKhoa;
        private Label lblMaKhoa;
        private ComboBox cbMaLop;
        private Label lblMaLop;
        private Button btnInDiem;
        private Button btnInSVTheoKhoa;
        private ComboBox cbMaSV;
        private Label lblMaSV;
    }
}