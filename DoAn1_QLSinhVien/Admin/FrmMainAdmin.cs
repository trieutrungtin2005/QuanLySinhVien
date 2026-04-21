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
    public partial class FrmMainAdmin : Form
    {
        public FrmMainAdmin()
        {
            InitializeComponent();
            btnSinhVien.Click += btnSinhVien_Click;
            btnDashboard.Click += btnDashboard_Click;
            btnLop.Click += btnLop_Click;
            btnKhoa.Click += btnKhoa_Click;
            btnMonHoc.Click += btnMonHoc_Click;
            btnDiem.Click += btnDiem_Click;
            btnHocPhi.Click += btnHocPhi_Click;
            btnTKB.Click += btnTKB_Click;
        }

        private void OpenForm(Form form)
        {
            panelContent.Controls.Clear();

            form.TopLevel = false;
            form.Dock = DockStyle.Fill;

            panelContent.Controls.Add(form);

            form.Show();
        }
        private void FrmMainAdmin_Load(object sender, EventArgs e)
        {
            OpenForm(new FrmTongQuan());
        }

        private void btnSinhVien_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmQLSV());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmTongQuan());
        }

        private void btnLop_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmQLL());
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmQLK());
        }

        private void btnMonHoc_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmQLMH());
        }

        private void btnDiem_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmQLD());
        }

        private void btnHocPhi_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmQLHP());
        }

        private void btnTKB_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmTKB());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin f = new FormLogin();
            f.Show();
            this.Hide();
        }

        private void btnInBC_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmBC());
        }
    }
}
