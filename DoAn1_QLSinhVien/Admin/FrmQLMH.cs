using DoAnCoSo1.DuLieuTableAdapters;
using System;
using System.Data;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmQLMH : Form
    {
        MonHocTableAdapter mhAdapter = new MonHocTableAdapter();
        KhoaTableAdapter khoaAdapter = new KhoaTableAdapter();

        public FrmQLMH()
        {
            InitializeComponent();
        }

        private void FrmQLMH_Load_1(object sender, EventArgs e)
        {
            dgv.DataSource = mhAdapter.GetData();

            cbMaKhoa.DataSource = khoaAdapter.GetData();
            cbMaKhoa.ValueMember = "MaKhoa";
            cbMaKhoa.DisplayMember = "MaKhoa";

            dgv.CellClick += dgv_CellClick;
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int dong = e.RowIndex;

            txtMa.Text = dgv.Rows[dong].Cells["MaMon"].Value.ToString();
            txtTen.Text = dgv.Rows[dong].Cells["TenMon"].Value.ToString();
            txtSoTinChi.Text = dgv.Rows[dong].Cells["SoTinChi"].Value.ToString();
            cbMaKhoa.Text = dgv.Rows[dong].Cells["MaKhoa"].Value.ToString();

            txtMa.ReadOnly = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string mamh = txtMa.Text;
            string ten = txtTen.Text;
            string makhoa = cbMaKhoa.Text;

            if (mamh == "")
            {
                MessageBox.Show("Nhập mã môn");
                txtMa.Focus();
                return;
            }

            if (ten == "")
            {
                MessageBox.Show("Nhập tên môn");
                txtTen.Focus();
                return;
            }

            int stc;
            if (!int.TryParse(txtSoTinChi.Text, out stc))
            {
                MessageBox.Show("Số tín chỉ phải là số");
                txtSoTinChi.Focus();
                return;
            }

            var data = mhAdapter.GetData();
            foreach (var row in data)
            {
                if (row.MaMon == mamh)
                {
                    MessageBox.Show("Mã môn đã tồn tại");
                    return;
                }
            }

            try
            {
                mhAdapter.Insert(mamh, ten, stc, makhoa);

                MessageBox.Show("Thêm môn học thành công");

                dgv.DataSource = mhAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string mamh = txtMa.Text;
            string ten = txtTen.Text;
            string makhoa = cbMaKhoa.Text;

            int stc;
            if (!int.TryParse(txtSoTinChi.Text, out stc))
            {
                MessageBox.Show("Số tín chỉ phải là số");
                return;
            }

            DialogResult r = MessageBox.Show(
                "Bạn có chắc muốn sửa?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (r == DialogResult.No) return;

            try
            {
                mhAdapter.SuaMH(ten, stc, makhoa, mamh);

                MessageBox.Show("Sửa thành công");

                dgv.DataSource = mhAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string mamh = txtMa.Text;

            if (mamh == "")
            {
                MessageBox.Show("Chọn môn cần xóa");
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
                    mhAdapter.XoaMH(mamh);

                    MessageBox.Show("Xóa thành công");

                    dgv.DataSource = mhAdapter.GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string mamh = txtMa.Text;

            if (mamh == "")
            {
                MessageBox.Show("Nhập mã môn cần tìm");
                return;
            }

            var data = mhAdapter.TimMH(mamh);

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy");
                dgv.DataSource = mhAdapter.GetData();
            }
            else
            {
                dgv.DataSource = data;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgv.DataSource = mhAdapter.GetData();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            string makhoa = cbMaKhoa.Text;

            DataTable dt = mhAdapter.GetData();
            DataView dv = new DataView(dt);

            dv.RowFilter = "MaKhoa = '" + makhoa + "'";

            dgv.DataSource = dv;
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            txtMa.Clear();
            txtTen.Clear();
            txtSoTinChi.Clear();
            cbMaKhoa.SelectedIndex = 0;

            txtMa.ReadOnly = false;
            txtMa.Focus();
        }
    }
}