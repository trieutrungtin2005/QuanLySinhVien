using DoAnCoSo1.DuLieuTableAdapters;
using System;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmQLK : Form
    {
        KhoaTableAdapter khoaAdapter = new KhoaTableAdapter();

        public FrmQLK()
        {
            InitializeComponent();
        }


        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            txtMaKhoa.Text = dgvKhoa.Rows[dong].Cells["MaKhoa"].Value.ToString();
            txtTenKhoa.Text = dgvKhoa.Rows[dong].Cells["TenKhoa"].Value.ToString();
        }

        private void FrmQLK_Load_1(object sender, EventArgs e)
        {
            dgvKhoa.DataSource = khoaAdapter.GetData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string makhoa = txtMaKhoa.Text;
            string tenkhoa = txtTenKhoa.Text;

            if (makhoa == "")
            {
                MessageBox.Show("Vui lòng nhập mã khoa");
                txtMaKhoa.Focus();
                return;
            }

            if (tenkhoa == "")
            {
                MessageBox.Show("Vui lòng nhập tên khoa");
                txtTenKhoa.Focus();
                return;
            }

            var data = khoaAdapter.GetData();

            foreach (var row in data)
            {
                if (row.MaKhoa == makhoa)
                {
                    MessageBox.Show("Mã khoa đã tồn tại");
                    return;
                }
            }

            try
            {
                khoaAdapter.Insert(makhoa, tenkhoa);

                MessageBox.Show("Thêm khoa thành công");

                dgvKhoa.DataSource = khoaAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string makhoa = txtMaKhoa.Text;
            string tenkhoa = txtTenKhoa.Text;

            if (tenkhoa == "")
            {
                MessageBox.Show("Vui lòng nhập tên khoa");
                txtTenKhoa.Focus();
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn sửa khoa này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.No)
                return;

            try
            {
                khoaAdapter.SuaKhoa(tenkhoa, makhoa);

                MessageBox.Show("Sửa khoa thành công");

                dgvKhoa.DataSource = khoaAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string makhoa = txtMaKhoa.Text;

            if (makhoa == "")
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa");
                return;
            }

            DialogResult r = MessageBox.Show(
                "Bạn có chắc muốn xóa khoa này?",
                "Xác nhận",
                MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                try
                {
                    khoaAdapter.XoaKhoa(makhoa);

                    MessageBox.Show("Xóa thành công");

                    dgvKhoa.DataSource = khoaAdapter.GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string makhoa = txtMaKhoa.Text;

            if (makhoa == "")
            {
                MessageBox.Show("Vui lòng nhập mã khoa cần tìm");
                return;
            }

            var data = khoaAdapter.TimKhoa(makhoa);

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy khoa");
                dgvKhoa.DataSource = khoaAdapter.GetData();
            }
            else
            {
                dgvKhoa.DataSource = data;
            }
        }


     
    }
}