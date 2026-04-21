using DoAnCoSo1.DuLieuTableAdapters;
using System;
using System.Data;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmQLHP : Form
    {
        HocPhiTableAdapter hpAdapter = new HocPhiTableAdapter();
        SinhVienTableAdapter svAdapter = new SinhVienTableAdapter();

        public FrmQLHP()
        {
            InitializeComponent();
        }
        private void FrmQLHP_Load_1(object sender, EventArgs e)
        {
            dgv.DataSource = hpAdapter.GetData();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            txtMaSV.Text = dgv.Rows[dong].Cells["MaSV"].Value.ToString();
            cbHocKy.Text = dgv.Rows[dong].Cells["HocKy"].Value.ToString();
            txtSoTien.Text = dgv.Rows[dong].Cells["SoTien"].Value.ToString();
            cbTrangThai.Text = dgv.Rows[dong].Cells["TrangThai"].Value.ToString();
            TinhTienSV(txtMaSV.Text);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;
            string hocky = cbHocKy.Text;
            string sotien = txtSoTien.Text;
            string trangthai = cbTrangThai.Text;

            if (masv == "")
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên");
                txtMaSV.Focus();
                return;
            }

            try
            {
                hpAdapter.Insert(masv, Convert.ToInt32(hocky), Convert.ToDouble(sotien), trangthai);

                MessageBox.Show("Thêm học phí thành công");

                dgv.DataSource = hpAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;
            string hocky = cbHocKy.Text;
            string sotien = txtSoTien.Text;
            string trangthai = cbTrangThai.Text;

            DialogResult r = MessageBox.Show(
                "Bạn có chắc muốn sửa?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (r == DialogResult.No)
                return;

            try
            {
                hpAdapter.SuaHocPhi(Convert.ToInt32(hocky), Convert.ToDouble(sotien), trangthai, masv);

                MessageBox.Show("Sửa thành công");

                dgv.DataSource = hpAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;

            if (masv == "")
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa");
                return;
            }

            DialogResult r = MessageBox.Show(
                "Bạn có chắc muốn xóa?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (r == DialogResult.Yes)
            {
                try
                {
                    hpAdapter.XoaHocPhi(masv);

                    MessageBox.Show("Xóa thành công");

                    dgv.DataSource = hpAdapter.GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi " + ex.Message);
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;

            if (masv == "")
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên cần tìm");
                return;
            }

            var data = hpAdapter.TimHocPhi(masv);

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy");
                dgv.DataSource = hpAdapter.GetData();
            }
            else
            {
                dgv.DataSource = data;
            }
        }

        private void btnDaDongHP_Click(object sender, EventArgs e)
        {
            DataTable dt = hpAdapter.GetData();
            DataView dv = new DataView(dt);
            dv.RowFilter = "TrangThai = 'Đã đóng'";
            dgv.DataSource = dv;
        }

        private void btnChuaDongHP_Click(object sender, EventArgs e)
        {
            DataTable dt = hpAdapter.GetData();
            DataView dv = new DataView(dt);
            dv.RowFilter = "TrangThai = 'Chưa đóng'";
            dgv.DataSource = dv;
        }

        private void TinhTienSV(string masv)
        {
            DataTable dt = hpAdapter.GetData();

            double daThu = 0;
            double conNo = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["MaSV"].ToString() == masv)
                {
                    double tien = Convert.ToDouble(row["SoTien"]);
                    string tt = row["TrangThai"].ToString();

                    if (tt == "Đã đóng")
                        daThu += tien;
                    else
                        conNo += tien;
                }
            }

            txtDaThu.Text = daThu.ToString("N0");
            txtConNo.Text = conNo.ToString("N0");
        }
    }
}