using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmTongQuan : Form
    {
        Panel panelTop;
        Panel panelThongKe;
        Panel panelTable;

        Label lblTitle;

        Panel boxSV;
        Panel boxLop;
        Panel boxMon;
        Panel boxKhoa;

        Label lblSV;
        Label lblLop;
        Label lblMon;
        Label lblKhoa;


        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelThongKe = new System.Windows.Forms.Panel();
            this.boxSV = new System.Windows.Forms.Panel();
            this.lblSV2 = new System.Windows.Forms.Label();
            this.lblSV = new System.Windows.Forms.Label();
            this.boxLop = new System.Windows.Forms.Panel();
            this.lblLop2 = new System.Windows.Forms.Label();
            this.lblLop = new System.Windows.Forms.Label();
            this.boxMon = new System.Windows.Forms.Panel();
            this.lblMonHoc2 = new System.Windows.Forms.Label();
            this.lblMon = new System.Windows.Forms.Label();
            this.boxKhoa = new System.Windows.Forms.Panel();
            this.lblKhoa2 = new System.Windows.Forms.Label();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.panelTable = new System.Windows.Forms.Panel();
            this.dgvTongQuan = new System.Windows.Forms.DataGridView();
            this.panelchart = new System.Windows.Forms.Panel();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelTop.SuspendLayout();
            this.panelThongKe.SuspendLayout();
            this.boxSV.SuspendLayout();
            this.boxLop.SuspendLayout();
            this.boxMon.SuspendLayout();
            this.boxKhoa.SuspendLayout();
            this.panelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongQuan)).BeginInit();
            this.panelchart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1184, 60);
            this.panelTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(240, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "TỔNG QUAN HỆ THỐNG";
            // 
            // panelThongKe
            // 
            this.panelThongKe.BackColor = System.Drawing.Color.White;
            this.panelThongKe.Controls.Add(this.boxSV);
            this.panelThongKe.Controls.Add(this.boxLop);
            this.panelThongKe.Controls.Add(this.boxMon);
            this.panelThongKe.Controls.Add(this.boxKhoa);
            this.panelThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelThongKe.Location = new System.Drawing.Point(0, 60);
            this.panelThongKe.Name = "panelThongKe";
            this.panelThongKe.Size = new System.Drawing.Size(1184, 140);
            this.panelThongKe.TabIndex = 1;
            // 
            // boxSV
            // 
            this.boxSV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.boxSV.Controls.Add(this.lblSV2);
            this.boxSV.Controls.Add(this.lblSV);
            this.boxSV.Location = new System.Drawing.Point(65, 25);
            this.boxSV.Name = "boxSV";
            this.boxSV.Size = new System.Drawing.Size(220, 90);
            this.boxSV.TabIndex = 0;
            // 
            // lblSV2
            // 
            this.lblSV2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSV2.ForeColor = System.Drawing.Color.White;
            this.lblSV2.Location = new System.Drawing.Point(3, 47);
            this.lblSV2.Name = "lblSV2";
            this.lblSV2.Size = new System.Drawing.Size(214, 29);
            this.lblSV2.TabIndex = 1;
            this.lblSV2.Text = "0";
            this.lblSV2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSV
            // 
            this.lblSV.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSV.ForeColor = System.Drawing.Color.White;
            this.lblSV.Location = new System.Drawing.Point(3, 20);
            this.lblSV.Name = "lblSV";
            this.lblSV.Size = new System.Drawing.Size(214, 29);
            this.lblSV.TabIndex = 0;
            this.lblSV.Text = "Tổng sinh viên\n";
            this.lblSV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // boxLop
            // 
            this.boxLop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.boxLop.Controls.Add(this.lblLop2);
            this.boxLop.Controls.Add(this.lblLop);
            this.boxLop.Location = new System.Drawing.Point(325, 25);
            this.boxLop.Name = "boxLop";
            this.boxLop.Size = new System.Drawing.Size(220, 90);
            this.boxLop.TabIndex = 1;
            // 
            // lblLop2
            // 
            this.lblLop2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblLop2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLop2.ForeColor = System.Drawing.Color.White;
            this.lblLop2.Location = new System.Drawing.Point(3, 47);
            this.lblLop2.Name = "lblLop2";
            this.lblLop2.Size = new System.Drawing.Size(214, 29);
            this.lblLop2.TabIndex = 1;
            this.lblLop2.Text = "0";
            this.lblLop2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLop
            // 
            this.lblLop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblLop.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLop.ForeColor = System.Drawing.Color.White;
            this.lblLop.Location = new System.Drawing.Point(3, 20);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(214, 29);
            this.lblLop.TabIndex = 0;
            this.lblLop.Text = "Tổng lớp\n";
            this.lblLop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // boxMon
            // 
            this.boxMon.BackColor = System.Drawing.Color.Olive;
            this.boxMon.Controls.Add(this.lblMonHoc2);
            this.boxMon.Controls.Add(this.lblMon);
            this.boxMon.ForeColor = System.Drawing.Color.Olive;
            this.boxMon.Location = new System.Drawing.Point(585, 25);
            this.boxMon.Name = "boxMon";
            this.boxMon.Size = new System.Drawing.Size(220, 90);
            this.boxMon.TabIndex = 2;
            // 
            // lblMonHoc2
            // 
            this.lblMonHoc2.BackColor = System.Drawing.Color.Olive;
            this.lblMonHoc2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMonHoc2.ForeColor = System.Drawing.Color.White;
            this.lblMonHoc2.Location = new System.Drawing.Point(3, 48);
            this.lblMonHoc2.Name = "lblMonHoc2";
            this.lblMonHoc2.Size = new System.Drawing.Size(214, 29);
            this.lblMonHoc2.TabIndex = 1;
            this.lblMonHoc2.Text = "0";
            this.lblMonHoc2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMon
            // 
            this.lblMon.BackColor = System.Drawing.Color.Olive;
            this.lblMon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMon.ForeColor = System.Drawing.Color.White;
            this.lblMon.Location = new System.Drawing.Point(3, 20);
            this.lblMon.Name = "lblMon";
            this.lblMon.Size = new System.Drawing.Size(214, 29);
            this.lblMon.TabIndex = 0;
            this.lblMon.Text = "Tổng môn học\n";
            this.lblMon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // boxKhoa
            // 
            this.boxKhoa.BackColor = System.Drawing.Color.OliveDrab;
            this.boxKhoa.Controls.Add(this.lblKhoa2);
            this.boxKhoa.Controls.Add(this.lblKhoa);
            this.boxKhoa.Location = new System.Drawing.Point(845, 25);
            this.boxKhoa.Name = "boxKhoa";
            this.boxKhoa.Size = new System.Drawing.Size(220, 90);
            this.boxKhoa.TabIndex = 3;
            // 
            // lblKhoa2
            // 
            this.lblKhoa2.BackColor = System.Drawing.Color.OliveDrab;
            this.lblKhoa2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKhoa2.ForeColor = System.Drawing.Color.White;
            this.lblKhoa2.Location = new System.Drawing.Point(0, 48);
            this.lblKhoa2.Name = "lblKhoa2";
            this.lblKhoa2.Size = new System.Drawing.Size(220, 28);
            this.lblKhoa2.TabIndex = 1;
            this.lblKhoa2.Text = "0";
            this.lblKhoa2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKhoa
            // 
            this.lblKhoa.BackColor = System.Drawing.Color.OliveDrab;
            this.lblKhoa.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKhoa.ForeColor = System.Drawing.Color.White;
            this.lblKhoa.Location = new System.Drawing.Point(0, 20);
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Size = new System.Drawing.Size(220, 28);
            this.lblKhoa.TabIndex = 0;
            this.lblKhoa.Text = "Tổng khoa\n";
            this.lblKhoa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTable
            // 
            this.panelTable.BackColor = System.Drawing.Color.White;
            this.panelTable.Controls.Add(this.dgvTongQuan);
            this.panelTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTable.Location = new System.Drawing.Point(0, 200);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new System.Drawing.Size(1184, 52);
            this.panelTable.TabIndex = 0;
            this.panelTable.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTable_Paint);
            // 
            // dgvTongQuan
            // 
            this.dgvTongQuan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTongQuan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTongQuan.Location = new System.Drawing.Point(-3, 6);
            this.dgvTongQuan.Name = "dgvTongQuan";
            this.dgvTongQuan.Size = new System.Drawing.Size(1184, 10);
            this.dgvTongQuan.TabIndex = 1;
            // 
            // panelchart
            // 
            this.panelchart.Controls.Add(this.chart1);
            this.panelchart.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelchart.Location = new System.Drawing.Point(0, 252);
            this.panelchart.Name = "panelchart";
            this.panelchart.Size = new System.Drawing.Size(1184, 409);
            this.panelchart.TabIndex = 3;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(0, 0);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(1184, 409);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "Tổng Quan Sinh Viên Theo Khoa";
            this.chart1.Titles.Add(title1);
            // 
            // FrmTongQuan
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.panelThongKe);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelchart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmTongQuan";
            this.Load += new System.EventHandler(this.FrmTongQuan_Load);
            this.panelTop.ResumeLayout(false);
            this.panelThongKe.ResumeLayout(false);
            this.boxSV.ResumeLayout(false);
            this.boxLop.ResumeLayout(false);
            this.boxMon.ResumeLayout(false);
            this.boxKhoa.ResumeLayout(false);
            this.panelTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongQuan)).EndInit();
            this.panelchart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);

        }

        private Label lblSV2;
        private Label lblLop2;
        private Label lblMonHoc2;
        private Label lblKhoa2;
        private Panel panelchart;
        private DataGridView dgvTongQuan;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}