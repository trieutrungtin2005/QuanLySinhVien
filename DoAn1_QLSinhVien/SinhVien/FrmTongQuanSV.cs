using DoAnCoSo1.DuLieuTableAdapters;
using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DoAnCoSo1.SinhVien
{
    public partial class FrmTongQuanSV : Form
    {
        string masv;
        DiemTableAdapter diemAdapter = new DiemTableAdapter();
        HocPhiTableAdapter hpAdapter = new HocPhiTableAdapter();
        ChartTongQuanSVTableAdapter chtAdapter = new ChartTongQuanSVTableAdapter();

        public FrmTongQuanSV(string msv)
        {
            InitializeComponent();
            masv = msv;
        }

        void LoadChart()
        {
            var dt = chtAdapter.ChartDiemTB(masv);

            chartDiem.Series.Clear();

            Series s = new Series("Điểm");
            s.ChartType = SeriesChartType.Column;

            s.IsValueShownAsLabel = true;
            s.LabelFormat = "0.0";

            chartDiem.Series.Add(s);

            foreach (var row in dt)
            {
                double diemTB = (row.DiemQT + row.DiemThi) / 2.0;

                s.Points.AddXY(row.TenMon, diemTB);
            }
        }
        private void FrmTongQuanSV_Load_1(object sender, EventArgs e)
        {
            lblThongTin2.Text = masv;
            lblSoMon2.Text = Convert.ToString(diemAdapter.TinhSoMon(masv));
            lblDiemTB2.Text = Convert.ToString(diemAdapter.TinhDiemTB(masv));

            var hp = hpAdapter.TinhHocPhiNo(masv);
            if (hp != null)
                lblHocPhi2.Text = Convert.ToDecimal(hp).ToString("N0") + " VND";
            else
                lblHocPhi2.Text = "0 VND";

            LoadChart();
        }
    }
}