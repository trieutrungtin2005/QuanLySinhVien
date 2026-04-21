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
    public partial class FrmHP : Form
    {
        SVXemHPTableAdapter svhpAdapter = new SVXemHPTableAdapter();
        string masv;
        public FrmHP(string msv)
        {
            InitializeComponent();
            masv = msv;
        }

        private void FrmHP_Load_1(object sender, EventArgs e)
        {
            dgvHP.DataSource = svhpAdapter.SVXemHP(masv);
            dgvHP.Columns["HoTen"].HeaderText = "Họ Tên";
            dgvHP.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
            dgvHP.Columns["GioiTinh"].HeaderText = "Giới Tính";
            dgvHP.Columns["HocKy"].HeaderText = "Học Kỳ";
            dgvHP.Columns["SoTien"].HeaderText = "Số Tiền";
            dgvHP.Columns["TrangThai"].HeaderText = "Trạng Thái";
        }
    }
}
