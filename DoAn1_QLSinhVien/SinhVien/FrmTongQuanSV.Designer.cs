using System.Drawing;
using System.Windows.Forms;

namespace DoAnCoSo1.SinhVien
{
    partial class FrmTongQuanSV
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTop;
        private Panel panelThongKe;
        private Panel panelTable;

        private Label lblTitle;

        private Panel boxDiemTB;
        private Panel boxSoMon;
        private Panel boxHocPhi;
        private Panel boxThongTin;

        private Label lblDiemTB;
        private Label lblSoMon;
        private Label lblHocPhi;
        private Label lblThongTin;

        private Label lblDiemTB2;
        private Label lblSoMon2;
        private Label lblHocPhi2;
        private Label lblThongTin2;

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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelThongKe = new System.Windows.Forms.Panel();
            this.boxDiemTB = new System.Windows.Forms.Panel();
            this.lblDiemTB = new System.Windows.Forms.Label();
            this.lblDiemTB2 = new System.Windows.Forms.Label();
            this.boxSoMon = new System.Windows.Forms.Panel();
            this.lblSoMon = new System.Windows.Forms.Label();
            this.lblSoMon2 = new System.Windows.Forms.Label();
            this.boxHocPhi = new System.Windows.Forms.Panel();
            this.lblHocPhi = new System.Windows.Forms.Label();
            this.lblHocPhi2 = new System.Windows.Forms.Label();
            this.boxThongTin = new System.Windows.Forms.Panel();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblThongTin2 = new System.Windows.Forms.Label();
            this.panelTable = new System.Windows.Forms.Panel();
            this.chartDiem = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelTop.SuspendLayout();
            this.panelThongKe.SuspendLayout();
            this.boxDiemTB.SuspendLayout();
            this.boxSoMon.SuspendLayout();
            this.boxHocPhi.SuspendLayout();
            this.boxThongTin.SuspendLayout();
            this.panelTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDiem)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(979, 60);
            this.panelTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(327, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(263, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "TỔNG QUAN SINH VIÊN";
            // 
            // panelThongKe
            // 
            this.panelThongKe.BackColor = System.Drawing.Color.White;
            this.panelThongKe.Controls.Add(this.boxDiemTB);
            this.panelThongKe.Controls.Add(this.boxSoMon);
            this.panelThongKe.Controls.Add(this.boxHocPhi);
            this.panelThongKe.Controls.Add(this.boxThongTin);
            this.panelThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelThongKe.Location = new System.Drawing.Point(0, 60);
            this.panelThongKe.Name = "panelThongKe";
            this.panelThongKe.Size = new System.Drawing.Size(979, 150);
            this.panelThongKe.TabIndex = 1;
            // 
            // boxDiemTB
            // 
            this.boxDiemTB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.boxDiemTB.Controls.Add(this.lblDiemTB);
            this.boxDiemTB.Controls.Add(this.lblDiemTB2);
            this.boxDiemTB.Location = new System.Drawing.Point(40, 20);
            this.boxDiemTB.Name = "boxDiemTB";
            this.boxDiemTB.Size = new System.Drawing.Size(200, 100);
            this.boxDiemTB.TabIndex = 0;
            // 
            // lblDiemTB
            // 
            this.lblDiemTB.ForeColor = System.Drawing.Color.White;
            this.lblDiemTB.Location = new System.Drawing.Point(10, 10);
            this.lblDiemTB.Name = "lblDiemTB";
            this.lblDiemTB.Size = new System.Drawing.Size(100, 23);
            this.lblDiemTB.TabIndex = 0;
            this.lblDiemTB.Text = "Điểm TB";
            // 
            // lblDiemTB2
            // 
            this.lblDiemTB2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDiemTB2.ForeColor = System.Drawing.Color.White;
            this.lblDiemTB2.Location = new System.Drawing.Point(10, 40);
            this.lblDiemTB2.Name = "lblDiemTB2";
            this.lblDiemTB2.Size = new System.Drawing.Size(100, 23);
            this.lblDiemTB2.TabIndex = 1;
            this.lblDiemTB2.Text = "0";
            // 
            // boxSoMon
            // 
            this.boxSoMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.boxSoMon.Controls.Add(this.lblSoMon);
            this.boxSoMon.Controls.Add(this.lblSoMon2);
            this.boxSoMon.Location = new System.Drawing.Point(260, 20);
            this.boxSoMon.Name = "boxSoMon";
            this.boxSoMon.Size = new System.Drawing.Size(200, 100);
            this.boxSoMon.TabIndex = 1;
            // 
            // lblSoMon
            // 
            this.lblSoMon.ForeColor = System.Drawing.Color.White;
            this.lblSoMon.Location = new System.Drawing.Point(10, 10);
            this.lblSoMon.Name = "lblSoMon";
            this.lblSoMon.Size = new System.Drawing.Size(100, 23);
            this.lblSoMon.TabIndex = 0;
            this.lblSoMon.Text = "Số môn";
            // 
            // lblSoMon2
            // 
            this.lblSoMon2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSoMon2.ForeColor = System.Drawing.Color.White;
            this.lblSoMon2.Location = new System.Drawing.Point(10, 40);
            this.lblSoMon2.Name = "lblSoMon2";
            this.lblSoMon2.Size = new System.Drawing.Size(100, 23);
            this.lblSoMon2.TabIndex = 1;
            this.lblSoMon2.Text = "0";
            // 
            // boxHocPhi
            // 
            this.boxHocPhi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.boxHocPhi.Controls.Add(this.lblHocPhi);
            this.boxHocPhi.Controls.Add(this.lblHocPhi2);
            this.boxHocPhi.Location = new System.Drawing.Point(480, 20);
            this.boxHocPhi.Name = "boxHocPhi";
            this.boxHocPhi.Size = new System.Drawing.Size(200, 100);
            this.boxHocPhi.TabIndex = 2;
            // 
            // lblHocPhi
            // 
            this.lblHocPhi.ForeColor = System.Drawing.Color.White;
            this.lblHocPhi.Location = new System.Drawing.Point(10, 10);
            this.lblHocPhi.Name = "lblHocPhi";
            this.lblHocPhi.Size = new System.Drawing.Size(100, 23);
            this.lblHocPhi.TabIndex = 0;
            this.lblHocPhi.Text = "Học phí nợ";
            // 
            // lblHocPhi2
            // 
            this.lblHocPhi2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHocPhi2.ForeColor = System.Drawing.Color.White;
            this.lblHocPhi2.Location = new System.Drawing.Point(10, 40);
            this.lblHocPhi2.Name = "lblHocPhi2";
            this.lblHocPhi2.Size = new System.Drawing.Size(100, 23);
            this.lblHocPhi2.TabIndex = 1;
            this.lblHocPhi2.Text = "0";
            // 
            // boxThongTin
            // 
            this.boxThongTin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.boxThongTin.Controls.Add(this.lblThongTin);
            this.boxThongTin.Controls.Add(this.lblThongTin2);
            this.boxThongTin.Location = new System.Drawing.Point(700, 20);
            this.boxThongTin.Name = "boxThongTin";
            this.boxThongTin.Size = new System.Drawing.Size(200, 100);
            this.boxThongTin.TabIndex = 3;
            // 
            // lblThongTin
            // 
            this.lblThongTin.ForeColor = System.Drawing.Color.White;
            this.lblThongTin.Location = new System.Drawing.Point(10, 10);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(100, 23);
            this.lblThongTin.TabIndex = 0;
            this.lblThongTin.Text = "Mã SV";
            // 
            // lblThongTin2
            // 
            this.lblThongTin2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblThongTin2.ForeColor = System.Drawing.Color.White;
            this.lblThongTin2.Location = new System.Drawing.Point(10, 40);
            this.lblThongTin2.Name = "lblThongTin2";
            this.lblThongTin2.Size = new System.Drawing.Size(100, 23);
            this.lblThongTin2.TabIndex = 1;
            this.lblThongTin2.Text = "SV001";
            // 
            // panelTable
            // 
            this.panelTable.Controls.Add(this.chartDiem);
            this.panelTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTable.Location = new System.Drawing.Point(0, 210);
            this.panelTable.Name = "panelTable";
            this.panelTable.Size = new System.Drawing.Size(979, 344);
            this.panelTable.TabIndex = 0;
            // 
            // chartDiem
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDiem.ChartAreas.Add(chartArea1);
            this.chartDiem.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartDiem.Legends.Add(legend1);
            this.chartDiem.Location = new System.Drawing.Point(0, 0);
            this.chartDiem.Name = "chartDiem";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartDiem.Series.Add(series1);
            this.chartDiem.Size = new System.Drawing.Size(979, 344);
            this.chartDiem.TabIndex = 0;
            this.chartDiem.Text = "chart1";
            // 
            // FrmTongQuanSV
            // 
            this.ClientSize = new System.Drawing.Size(979, 554);
            this.Controls.Add(this.panelTable);
            this.Controls.Add(this.panelThongKe);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmTongQuanSV";
            this.Text = "Tổng quan sinh viên";
            this.Load += new System.EventHandler(this.FrmTongQuanSV_Load_1);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelThongKe.ResumeLayout(false);
            this.boxDiemTB.ResumeLayout(false);
            this.boxSoMon.ResumeLayout(false);
            this.boxHocPhi.ResumeLayout(false);
            this.boxThongTin.ResumeLayout(false);
            this.panelTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDiem)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiem;
    }
}