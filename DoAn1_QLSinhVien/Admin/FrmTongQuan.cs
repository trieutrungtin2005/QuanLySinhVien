using DoAnCoSo1.DuLieuTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmTongQuan : Form
    {
        SinhVienTableAdapter svAdapter = new SinhVienTableAdapter();
        LopTableAdapter lopAdapter = new LopTableAdapter();
        MonHocTableAdapter monAdapter = new MonHocTableAdapter();
        KhoaTableAdapter khoaAdapter = new KhoaTableAdapter();
        TongQuanSinhVienTableAdapter tqAdapter = new TongQuanSinhVienTableAdapter();
        ChartTableAdapter chartAdapter = new ChartTableAdapter();
        public FrmTongQuan()
        {
            InitializeComponent();
        }

        private void Chart()
        {
            var data = chartAdapter.GetSVTheoKhoa();

            chart1.Series.Clear();
            chart1.Series.Add("SV");

            chart1.Series["SV"].ChartType =
            System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            foreach (var row in data)
            {
                chart1.Series["SV"].Points.AddXY(
                    row.TenKhoa,
                    row.SoSinhVien
                );
            }

            chart1.Series["SV"].Label = "#VALX: #PERCENT";
        }

        private void FrmTongQuan_Load(object sender, EventArgs e)
        {
            lblSV2.Text = svAdapter.GetData().Rows.Count.ToString();
            lblLop2.Text = lopAdapter.GetData().Rows.Count.ToString();
            lblMonHoc2.Text = monAdapter.GetData().Rows.Count.ToString();
            lblKhoa2.Text = khoaAdapter.GetData().Rows.Count.ToString();

            dgvTongQuan.DataSource = tqAdapter.GetData();

            Chart();
        }

        private void panelTable_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
