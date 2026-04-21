using DoAnCoSo1.DuLieuTableAdapters;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmQLD : Form
    {
        DiemTableAdapter diemAdapter = new DiemTableAdapter();

        public FrmQLD()
        {
            InitializeComponent();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            txtMaSV.Text = dgv.Rows[dong].Cells["MaSV"].Value.ToString();
            cbMaMon.Text = dgv.Rows[dong].Cells["MaMon"].Value.ToString();
            txtDiemQT.Text = dgv.Rows[dong].Cells["DiemQT"].Value.ToString();
            txtDiemThi.Text = dgv.Rows[dong].Cells["DiemThi"].Value.ToString();
        }
        private void FrmQLD_Load_1(object sender, EventArgs e)
        {
            dgv.DataSource = diemAdapter.GetData();
            dgv.CellClick += dgv_CellClick;
            cbMaMon.DataSource = diemAdapter.GetData();
            cbMaMon.DisplayMember = "MaMon";
            cbMaMon.ValueMember = "MaMon";
        }
        private double TinhDTB()
        {
            double qt = Convert.ToDouble(txtDiemQT.Text);
            double thi = Convert.ToDouble(txtDiemThi.Text);

            return (qt + thi) / 2;
        }

        private string XepLoai(double dtb)
        {
            if (dtb >= 8) return "Giỏi";
            if (dtb >= 6.5) return "Khá";
            if (dtb >= 5) return "Trung bình";
            return "Yếu";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;
            string mamon = cbMaMon.Text;
            string diemqt = txtDiemQT.Text;
            string diemthi = txtDiemThi.Text;

            if (masv == "" || mamon == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            try
            {
                diemAdapter.Insert(masv, mamon, Convert.ToDouble(diemqt), Convert.ToDouble(diemthi));

                MessageBox.Show("Thêm điểm thành công");

                dgv.DataSource = diemAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;
            string mamon = cbMaMon.Text;
            string diemqt = txtDiemQT.Text;
            string diemthi = txtDiemThi.Text;

            if (masv == "" || mamon == "")
            {
                MessageBox.Show("Vui lòng chọn dữ liệu cần sửa");
                return;
            }

            try
            {
                diemAdapter.SuaDiem(mamon,Convert.ToDouble(diemqt), Convert.ToDouble(diemthi), masv);

                MessageBox.Show("Sửa điểm thành công");

                dgv.DataSource = diemAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;
            string mamon = cbMaMon.Text;

            if (masv == "" || mamon == "")
            {
                MessageBox.Show("Vui lòng chọn dữ liệu cần xóa");
                return;
            }

            DialogResult r = MessageBox.Show(
                "Bạn có chắc muốn xóa điểm này?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (r == DialogResult.Yes)
            {
                try
                {
                    diemAdapter.XoaDiem(masv);

                    MessageBox.Show("Xóa thành công");

                    dgv.DataSource = diemAdapter.GetData();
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

            var data = diemAdapter.TimDiem(masv);

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy");
                dgv.DataSource = diemAdapter.GetData();
            }
            else
            {
                dgv.DataSource = data;
            }
        }

        private void btnDiemTB_Click(object sender, EventArgs e)
        {
            double dtb = TinhDTB();

            MessageBox.Show(
                "Điểm trung bình: " + dtb.ToString("0.00") +
                "\nXếp loại: " + XepLoai(dtb),
                "Kết quả"
            );
        }
        private void btnXepHang_Click(object sender, EventArgs e)
        {
            DataTable dt = diemAdapter.GetData();

            var xepHang = dt.AsEnumerable()
                .GroupBy(r => r["MaSV"].ToString())
                .Select(g => new
                {
                    MaSV = g.Key,
                    DTB = g.Average(r =>
                        Convert.ToDouble(r["DiemQT"]) * 0.4 +
                        Convert.ToDouble(r["DiemThi"]) * 0.6)
                })
                .OrderByDescending(x => x.DTB)
                .Select((x, index) => new
                {
                    Hang = index + 1,
                    MaSV = x.MaSV,
                    DiemTB = x.DTB
                })
                .Take(5)
                .ToList();

            dgv.DataSource = xepHang;
        }

        private void btnTop5Thap_Click(object sender, EventArgs e)
        {
            DataTable dt = diemAdapter.GetData();

            var top5Thap = dt.AsEnumerable()
                .GroupBy(r => r["MaSV"].ToString())
                .Select(g => new
                {
                    MaSV = g.Key,
                    DTB = g.Average(r =>
                        Convert.ToDouble(r["DiemQT"]) * 0.4 +
                        Convert.ToDouble(r["DiemThi"]) * 0.6)
                })
                .OrderBy(x => x.DTB)
                .Select((x, index) => new
                {
                    Hang = index + 1,
                    MaSV = x.MaSV,
                    DiemTB = x.DTB
                })
                .Take(5) 
                .ToList();

            dgv.DataSource = top5Thap;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dgv.DataSource = diemAdapter.GetData();
        }
    }
}