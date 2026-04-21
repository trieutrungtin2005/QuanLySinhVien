using System;
using System.Windows.Forms;

namespace DoAnCoSo1.SinhVien
{
    public partial class FrmMainSV : Form
    {
        string masv;   // biến toàn form

        public FrmMainSV(string msv)
        {
            InitializeComponent();
            masv = msv;
        }

        private void FrmMainSV_Load(object sender, EventArgs e)
        {
            FrmTongQuanSV f = new FrmTongQuanSV(masv);
            OpenForm(f);      
        }

        void OpenForm(Form f)
        {
            panelContent.Controls.Clear();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            panelContent.Controls.Add(f);
            f.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FrmTongQuanSV f = new FrmTongQuanSV(masv);
            OpenForm(f);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin f = new FormLogin();
            f.Show();
            this.Hide();
        }

        private void btnThongTin_Click(object sender, EventArgs e)
        {
            FrmTTSV frmTTSV = new FrmTTSV(masv);
            OpenForm(frmTTSV);
        }

        private void btnDiem_Click(object sender, EventArgs e)
        {
            FrmXemDiem f = new FrmXemDiem(masv);
            OpenForm(f);
        }

        private void btnHocPhi_Click(object sender, EventArgs e)
        {
            FrmHP f = new FrmHP(masv);
            OpenForm(f);
        }

        private void btnTKB_Click(object sender, EventArgs e)
        {
            FrmTKB f = new FrmTKB(masv);
            OpenForm(f);
        }
    }
}