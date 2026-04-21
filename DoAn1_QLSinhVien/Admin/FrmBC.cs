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
using Microsoft.Reporting.WinForms;

namespace DoAnCoSo1.Admin
{
    public partial class FrmBC : Form
    {
        SinhVienTableAdapter svAdapter = new SinhVienTableAdapter();
        InSVTheoLopTableAdapter insvtheolopAdapter = new InSVTheoLopTableAdapter();
        InSVTheoKhoaTableAdapter insvtheokhoaAdapter = new InSVTheoKhoaTableAdapter();
        InDiemTheoSVTableAdapter indiemtheosvAdapter = new InDiemTheoSVTableAdapter();
        KhoaTableAdapter khoaAdapter = new KhoaTableAdapter();
        LopTableAdapter lopAdapter = new LopTableAdapter();
        public FrmBC()
        {
            InitializeComponent();
        }
        private void FrmBC_Load_1(object sender, EventArgs e)
        {
            cbMaKhoa.DataSource = khoaAdapter.GetData();
            cbMaKhoa.DisplayMember = "MaKhoa";
            cbMaKhoa.ValueMember = "TenKhoa";

            cbMaLop.DataSource = lopAdapter.GetData();
            cbMaLop.ValueMember = "MaLop";
            cbMaLop.DisplayMember = "MaLop";

            cbMaSV.DataSource = svAdapter.GetData();
            cbMaSV.ValueMember = "MaSV";
            cbMaSV.DisplayMember = "MaSV";

            cbMaLop.Enabled = false;
            cbMaKhoa.Enabled = false;
            cbMaSV.Enabled = false;
            btnIn.Enabled = false;
            btnInDiem.Enabled = false;
            btnInSVTheoKhoa.Enabled = false;

            rpt.RefreshReport();
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            string malop = cbMaLop.Text;
            DataTable dt = insvtheolopAdapter.InSVTheoLop(malop);

            rpt.LocalReport.ReportEmbeddedResource = "DoAnCoSo1.Admin.rptSVTheoLop.rdlc";
            rpt.LocalReport.DataSources.Clear();
            rpt.LocalReport.DataSources.Add(new ReportDataSource("DsSVTheoLop", dt));

            rpt.RefreshReport();
        }

        private void btnInSVTheoKhoa_Click(object sender, EventArgs e)
        {
            string makhoa = cbMaKhoa.Text;
            DataTable dt = insvtheokhoaAdapter.InSVTheoKhoa(makhoa);

            rpt.LocalReport.ReportEmbeddedResource = "DoAnCoSo1.Admin.rptSVTheoKhoa.rdlc";
            rpt.LocalReport.DataSources.Clear();
            rpt.LocalReport.DataSources.Add(new ReportDataSource("DsInSVTheoKhoa", dt));

            rpt.RefreshReport();
        }
        private void btnInDiem_Click(object sender, EventArgs e)
        {
            string masv = cbMaSV.Text;
            DataTable dt = indiemtheosvAdapter.InDiemTheoSV(masv);

            rpt.LocalReport.ReportEmbeddedResource = "DoAnCoSo1.Admin.rptInDiem.rdlc";
            rpt.LocalReport.DataSources.Clear();
            rpt.LocalReport.DataSources.Add(new ReportDataSource("DsInDiemTheoSV", dt));

            rpt.RefreshReport();
        }
        private void cbChonBC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChonBC.SelectedIndex == 0)
            {
                btnIn.Enabled = true;
                cbMaLop.Enabled = true;

                btnInSVTheoKhoa.Enabled = false;
                btnInDiem.Enabled = false;
                cbMaKhoa.Enabled = false;
                cbMaSV.Enabled = false;
                btnInDiem.Enabled = false;

            }

            if (cbChonBC.SelectedIndex == 1)
            {
                btnInSVTheoKhoa.Enabled = true;
                cbMaKhoa.Enabled = true;

                btnIn.Enabled = false;
                btnInDiem.Enabled = false;
                cbMaLop.Enabled = false;
                cbMaSV.Enabled = false;

            }

            if (cbChonBC.SelectedIndex == 2)
            {
                btnInDiem.Enabled = true;
                cbMaSV.Enabled = true;

                cbMaKhoa.Enabled = false;
                cbMaLop.Enabled = false;
                btnIn.Enabled = false;
                btnInSVTheoKhoa.Enabled = false;

            }
        }
    }
}
