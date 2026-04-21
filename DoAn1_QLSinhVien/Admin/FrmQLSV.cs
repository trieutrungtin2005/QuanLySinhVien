using DoAnCoSo1.DuLieuTableAdapters;
using System;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmQLSV : Form
    {
        SinhVienTableAdapter svAdapter = new SinhVienTableAdapter();
        TaiKhoanTableAdapter tkAdapter = new TaiKhoanTableAdapter();
        DiemTableAdapter diemAdapter = new DiemTableAdapter();
        LopTableAdapter lopAdapter = new LopTableAdapter();
        HocPhiTableAdapter hpAdapter = new HocPhiTableAdapter();
        ToolTip tip = new ToolTip();

        public FrmQLSV()
        {
            InitializeComponent();
            tip.SetToolTip(btnThem, "Tự động tạo tài khoảng khi thêm\n" +
                "Username = Mã Sinh Viên\n" +
                "Password = 123");
        }

        private void FrmQLSV_Load(object sender, EventArgs e)
        {
            dgvSinhVien.DataSource = svAdapter.GetData();
            cbMaLop.DataSource = lopAdapter.GetData();
            cbMaLop.ValueMember = "MaLop";
            cbMaLop.DisplayMember = "MaLop";
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

            lblTongSV.Text = " " + (dgvSinhVien.Rows.Count - 1);

        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            txtMaSV.Text = dgvSinhVien.Rows[dong].Cells["MaSV"].Value.ToString();
            txtTenSV.Text = dgvSinhVien.Rows[dong].Cells["HoTen"].Value.ToString();
            cbGioiTinh.Text = dgvSinhVien.Rows[dong].Cells["GioiTinh"].Value.ToString();
            cbMaLop.Text = dgvSinhVien.Rows[dong].Cells["MaLop"].Value.ToString();

            txtTenSV.SelectionStart = txtTenSV.Text.Length;
            txtMaSV.SelectionStart = txtTenSV.Text.Length;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;
            string ten = txtTenSV.Text;
            string malop = cbMaLop.Text;
            string gioitinh = cbGioiTinh.Text;
            string ngaysinh = dtNgaySinh.Text;

            if (masv == "")
            {
                MessageBox.Show("Vui lòng nhập Mã sinh viên");
                txtMaSV.Focus();
                return;
            }

            if (ten == "")
            {
                MessageBox.Show("Vui lòng nhập Tên sinh viên");
                txtTenSV.Focus();
                return;
            }

            if (malop == "")
            {
                MessageBox.Show("Vui lòng chọn Mã lớp");
                cbMaLop.Focus();
                return;
            }

            if (gioitinh == "")
            {
                MessageBox.Show("Vui lòng chọn Giới tính");
                cbGioiTinh.Focus();
                return;
            }

            var data = svAdapter.GetData();

            foreach (var row in data)
            {
                if (row.MaSV == masv)
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại");
                    return;
                }
            }

            try
            {
                svAdapter.ThemSV(masv, ten, ngaysinh, gioitinh, malop);

                tkAdapter.Insert(masv, "123", "SinhVien", masv);

                MessageBox.Show("Thêm sinh viên thành công");

                dgvSinhVien.DataSource = svAdapter.GetData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;
            string ten = txtTenSV.Text;
            string malop = cbMaLop.Text;
            string gioitinh = cbGioiTinh.Text;
            string ngaysinh = dtNgaySinh.Text;

            if (masv == "")
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa");
                txtMaSV.Focus();
                return;
            }

            if (ten == "")
            {
                MessageBox.Show("Vui lòng nhập Tên sinh viên");
                txtTenSV.Focus();
                return;
            }

            if (malop == "")
            {
                MessageBox.Show("Vui lòng chọn Mã lớp");
                cbMaLop.Focus();
                return;
            }

            if (gioitinh == "")
            {
                MessageBox.Show("Vui lòng chọn Giới tính");
                cbGioiTinh.Focus();
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn sửa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.No)
                return;

            try
            {
                svAdapter.SuaSV(ten, ngaysinh, gioitinh, malop, masv);

                MessageBox.Show("Sửa sinh viên thành công");

                dgvSinhVien.DataSource = svAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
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
                "Bạn có chắc muốn xóa sinh viên?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (r == DialogResult.Yes)
            {
                try
                {
                    hpAdapter.XoaHocPhi(masv);
                    diemAdapter.XoaDiem(masv);
                    tkAdapter.XoaTK(masv);
                    svAdapter.XoaSV(masv);

                    MessageBox.Show("Xóa thành công");

                    dgvSinhVien.DataSource = svAdapter.GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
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

            var data = svAdapter.TimSV(masv);

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sinh viên");
                dgvSinhVien.DataSource = svAdapter.GetData();
            }
            else
            {
                dgvSinhVien.DataSource = data;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgvSinhVien.DataSource = svAdapter.GetData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string malop = cbMaLop.Text;

            var dt = svAdapter.GetData();
            var dv = new System.Data.DataView(dt);

            dv.RowFilter = "MaLop = '" + malop + "'";

            dgvSinhVien.DataSource = dv;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var dt = svAdapter.GetData();
            var dv = new System.Data.DataView(dt);

            dv.RowFilter = "GioiTinh = 'Nam'";

            dgvSinhVien.DataSource = dv;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var dt = svAdapter.GetData();
            var dv = new System.Data.DataView(dt);

            dv.RowFilter = "GioiTinh = 'Nữ'";

            dgvSinhVien.DataSource = dv;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var dt = svAdapter.GetData();
            var dv = new System.Data.DataView(dt);

            dv.RowFilter = "GioiTinh = 'Nam'";

            MessageBox.Show("Số SV Nam: " + dv.Count);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var dt = svAdapter.GetData();
            var dv = new System.Data.DataView(dt);

            dv.RowFilter = "GioiTinh = 'Nữ'";

            MessageBox.Show("Số SV Nữ: " + dv.Count);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string malop = cbMaLop.Text;

            if (malop == "")
            {
                MessageBox.Show("Chọn lớp trước");
                return;
            }

            var dt = svAdapter.GetData();
            var dv = new System.Data.DataView(dt);

            dv.RowFilter = "MaLop = '" + malop + "'";

            MessageBox.Show("Số SV lớp " + malop + ": " + dv.Count);
        }
    }
}