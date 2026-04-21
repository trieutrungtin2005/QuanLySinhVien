using DoAnCoSo1.DuLieuTableAdapters;
using System;
using System.Data;
using System.Windows.Forms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmTKB : Form
    {
        ThoiKhoaBieuTableAdapter tkbAdapter = new ThoiKhoaBieuTableAdapter();
        LopTableAdapter lopAdapter = new LopTableAdapter();
        MonHocTableAdapter monAdapter = new MonHocTableAdapter();

        public FrmTKB()
        {
            InitializeComponent();
        }

        private void FrmTKB_Load_1(object sender, EventArgs e)
        {
            dgv.DataSource = tkbAdapter.GetData();

            cbMaLop.DataSource = lopAdapter.GetData();
            cbMaLop.DisplayMember = "MaLop";
            cbMaLop.ValueMember = "MaLop";

            cbMaMon.DataSource = monAdapter.GetData();
            cbMaMon.DisplayMember = "MaMon";
            cbMaMon.ValueMember = "MaMon";
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int dong = e.RowIndex;

            txtMaTKB.Text = dgv.Rows[dong].Cells["MaTKB"].Value.ToString();
            cbMaLop.Text = dgv.Rows[dong].Cells["MaLop"].Value.ToString();
            cbMaMon.Text = dgv.Rows[dong].Cells["MaMon"].Value.ToString();
            cbThu.Text = dgv.Rows[dong].Cells["Thu"].Value.ToString();
            cbTiet.Text = dgv.Rows[dong].Cells["Tiet"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string matkb = txtMaTKB.Text;
            string malop = cbMaLop.Text;
            string mamon = cbMaMon.Text;
            string thu = cbThu.Text;
            string tiet = cbTiet.Text;

            if (matkb == "")
            {
                MessageBox.Show("Vui lòng nhập mã TKB");
                return;
            }

            try
            {
                tkbAdapter.Insert(malop, mamon, thu, tiet);

                MessageBox.Show("Thêm TKB thành công");

                dgv.DataSource = tkbAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string matkb = txtMaTKB.Text;
            string malop = cbMaLop.Text;
            string mamon = cbMaMon.Text;
            string thu = cbThu.Text;
            string tiet = cbTiet.Text;

            DialogResult r = MessageBox.Show(
                "Bạn có chắc muốn sửa?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (r == DialogResult.No)
                return;

            try
            {
                tkbAdapter.SuaTKB(malop, mamon, thu, tiet, Convert.ToInt32(matkb));

                MessageBox.Show("Sửa thành công");

                dgv.DataSource = tkbAdapter.GetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string matkb = txtMaTKB.Text;

            if (matkb == "")
            {
                MessageBox.Show("Vui lòng chọn TKB cần xóa");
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
                    tkbAdapter.XoaTKB(Convert.ToInt32(matkb));

                    MessageBox.Show("Xóa thành công");

                    dgv.DataSource = tkbAdapter.GetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi " + ex.Message);
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string matkb = txtMaTKB.Text;

            if (matkb == "")
            {
                MessageBox.Show("Vui lòng nhập mã TKB cần tìm");
                return;
            }

            var data = tkbAdapter.TimTKB(Convert.ToInt32(matkb));

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy");
                dgv.DataSource = tkbAdapter.GetData();
            }
            else
            {
                dgv.DataSource = data;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgv.DataSource = tkbAdapter.GetData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string malop = cbMaLop.Text;

            var dt = tkbAdapter.GetData();
            var dv = new DataView(dt);

            dv.RowFilter = "MaLop = '" + malop + "'";

            dgv.DataSource = dv;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string thu = cbThu.Text;

            var dt = tkbAdapter.GetData();
            var dv = new DataView(dt);

            dv.RowFilter = "Thu = '" + thu + "'";

            dgv.DataSource = dv;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string tiet = cbTiet.Text;

            var dt = tkbAdapter.GetData();
            var dv = new DataView(dt);

            dv.RowFilter = "Tiet = '" + tiet + "'";

            dgv.DataSource = dv;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string malop = cbMaLop.Text;
            string thu = cbThu.Text;
            string tiet = cbTiet.Text;

            var dt = tkbAdapter.GetData();
            var dv = new DataView(dt);

            dv.RowFilter =
                "MaLop = '" + malop +
                "' AND Thu = '" + thu +
                "' AND Tiet = '" + tiet + "'";

            if (dv.Count > 0)
                MessageBox.Show("Lớp này đã có lịch học");
            else
                MessageBox.Show("Không trùng lịch");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string malop = cbMaLop.Text;

            var dt = tkbAdapter.GetData();
            var dv = new DataView(dt);

            dv.RowFilter = "MaLop = '" + malop + "'";

            MessageBox.Show("Số buổi học của lớp " + malop + ": " + dv.Count);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string mamon = cbMaMon.Text;

            if (mamon == "")
            {
                MessageBox.Show("Chọn môn học");
                return;
            }

            var dt = tkbAdapter.GetData();
            var dv = new DataView(dt);

            dv.RowFilter = "MaMon = '" + mamon + "'";

            if (dv.Count == 0)
                MessageBox.Show("Môn này chưa có lịch học");
            else
                dgv.DataSource = dv;
        }
    }
}