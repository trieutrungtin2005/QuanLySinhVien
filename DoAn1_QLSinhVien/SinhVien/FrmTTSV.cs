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
    
    public partial class FrmTTSV : Form
    {
        SinhVienTableAdapter svAdapter = new SinhVienTableAdapter();
        string masv;
        public FrmTTSV(string msv)
        {
            InitializeComponent();
            masv = msv;
        }
        private void FrmTTSV_Load_1(object sender, EventArgs e)
        {
            var sv = svAdapter.TimSV(masv);

            if (sv.Count > 0)
            {
                var row = sv[0];

                txtMaSV.Text = row.MaSV;
                txtHoTen.Text = row.HoTen;
                dtNgaySinh.Value = row.NgaySinh;
                cboGioiTinh.Text = row.GioiTinh;
                txtMaLop.Text = row.MaLop;
            }
        }
    }
}
