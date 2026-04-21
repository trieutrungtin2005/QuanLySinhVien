using DoAnCoSo1.Admin;
using DoAnCoSo1.SinhVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnCoSo1
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        public class DB
        {
            public static SqlConnection conn = new SqlConnection(
                @"Data Source=.;Initial Catalog=QLSinhVien;Integrated Security=True");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            DB.conn.Open();

            string sql = "SELECT * FROM TaiKhoan WHERE TenDangNhap=@user AND MatKhau=@pass";

            SqlCommand cmd = new SqlCommand(sql, DB.conn);
            cmd.Parameters.AddWithValue("@user", txtUsername.Text);
            cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string vaitro = reader["VaiTro"].ToString();
                string masv = reader["MaSV"]?.ToString();

                reader.Close();
                DB.conn.Close();

                // ===== PHÂN QUYỀN =====
                if (vaitro == "Admin")
                {
                    FrmMainAdmin f = new FrmMainAdmin();
                    f.Show();
                    this.Hide();
                }
                else if (vaitro == "SinhVien")
                {
                    FrmMainSV f = new FrmMainSV(masv);
                    f.Show();
                    this.Hide();
                }
            }
            else
            {
                reader.Close();
                DB.conn.Close();
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
            }
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}
