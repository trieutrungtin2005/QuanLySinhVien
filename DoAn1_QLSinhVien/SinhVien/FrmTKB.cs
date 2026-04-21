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
    public partial class FrmTKB : Form
    {
        SVXemTKBTableAdapter tkbAdapter = new SVXemTKBTableAdapter();
        string masv;
        public FrmTKB(string msv)
        {
            InitializeComponent();
            masv = msv;
        }

        private void FrmTKB_Load_1(object sender, EventArgs e)
        {
            dgvTKB.DataSource = tkbAdapter.SVXemTKB(masv);
        }
    }
}
