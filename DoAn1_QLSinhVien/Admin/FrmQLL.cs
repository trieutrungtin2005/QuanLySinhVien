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
    public partial class FrmQLL : Form
    {
        KhoaTableAdapter khoaAdapter = new KhoaTableAdapter();
        LopTableAdapter lopAdapter = new LopTableAdapter();
        public FrmQLL()
        {
            InitializeComponent();
        }
       
        private void FrmQLL_Load_1(object sender, EventArgs e)
        {
            dgvLop.DataSource = lopAdapter.GetData();

            cbMaKhoa.DataSource = khoaAdapter.GetData();
            cbMaKhoa.DisplayMember = "MaKhoa";
            cbMaKhoa.ValueMember = "MaKhoa";
        }
        private void dgvLop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            txtMaLop.Text = dgvLop.Rows[dong].Cells["MaLop"].Value.ToString();
            txtTenLop.Text = dgvLop.Rows[dong].Cells["TenLop"].Value.ToString();
            cbMaKhoa.Text = dgvLop.Rows[dong].Cells["MaKhoa"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string malop = txtMaLop.Text;
            string tenlop = txtTenLop.Text;
            string makhoa = cbMaKhoa.Text;

            if (malop == "")
            {
                MessageBox.Show("Vui lòng nhập mã lớp");
                txtMaLop.Focus();
                return;
            }

            if (tenlop == "")
            {
                MessageBox.Show("Vui lòng nhập tên lớp");
                txtTenLop.Focus();
                return;
            }

            if (makhoa == "")
            {
                MessageBox.Show("Vui lòng chọn mã khoa");
                cbMaKhoa.Focus();
                return;
            }

            var data = lopAdapter.GetData();

            foreach (var row in data)
            {
                if (row.MaLop == malop)
                {
                    MessageBox.Show("Mã lớp đã tồn tại");
                    return;
                }
            }

            try
            {
                lopAdapter.Insert(malop, tenlop, makhoa);

                MessageBox.Show("Thêm lớp thành công");
                dgvLop.DataSource = lopAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string malop = txtMaLop.Text;
            string tenlop = txtTenLop.Text;
            string makhoa = cbMaKhoa.Text;

            if (tenlop == "")
            {
                MessageBox.Show("Vui lòng nhập tên lớp");
                txtTenLop.Focus();
                return;
            }

            if (makhoa == "")
            {
                MessageBox.Show("Vui lòng chọn mã khoa");
                cbMaKhoa.Focus();
                return;
            }

            DialogResult kq = MessageBox.Show(
               "Bạn có chắc muốn sửa lớp này?",
               "Xác nhận",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (kq == DialogResult.No)
                return;

            try
            {
                lopAdapter.SuaLop(tenlop, makhoa, malop);

                MessageBox.Show("Sửa lớp thành công");

                dgvLop.DataSource = lopAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

            private void btnXoa_Click(object sender, EventArgs e)
        {
            string malop = txtMaLop.Text;

            if (malop == "")
            {
                MessageBox.Show("Vui lòng chọn lớp cần xóa");
                return;
            }

            DialogResult r = MessageBox.Show(
                "Bạn có chắc muốn xóa lớp này?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (r == DialogResult.Yes)
            {
                try
                {
                    lopAdapter.XoaLop(malop);

                    MessageBox.Show("Xóa thành công");

                    dgvLop.DataSource = lopAdapter.GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string malop = txtMaLop.Text;
            if (malop == "")
            {
                MessageBox.Show("Vui lòng nhập mã lớp cần tìm");
                return;
            }

            var data = lopAdapter.TimLop(malop);

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy lớp");
                dgvLop.DataSource = lopAdapter.GetData();
            }
            else
            {
                dgvLop.DataSource = data;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string makhoa = cbMaKhoa.Text;

            DataTable dt = lopAdapter.GetData();
            DataView dv = new DataView(dt);

            dv.RowFilter = "MaKhoa = '" + makhoa + "'";

            dgvLop.DataSource = dv;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgvLop.DataSource = lopAdapter.GetData();
        }
    }   
}
