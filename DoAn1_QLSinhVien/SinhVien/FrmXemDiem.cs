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

namespace DoAnCoSo1.SinhVien
{
    public partial class FrmXemDiem : Form
    {
        XemDiemSinhVienTableAdapter xdsvAdapter = new XemDiemSinhVienTableAdapter();
        string mssv;
        public FrmXemDiem(string msv)
        {
            InitializeComponent();
            mssv = msv;
        }

        private void FrmXemDiem_Load_1(object sender, EventArgs e)
        {
            var diemsv = xdsvAdapter.XemDiemSV(mssv);

            if (diemsv.Count > 0)
            {
                var row = diemsv[0];

                lblHoTen.Text = row.HoTen;
                lblMaSV.Text = row.MaSV;

                dgvDiem.DataSource = xdsvAdapter.XemDiemSV(mssv);

            }

        }
    }
}
