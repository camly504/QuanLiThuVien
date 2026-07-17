using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hệ_Thống_Quản_Lý_Thư_Viện
{
    public partial class frmDangNhap : Form
    {
       

        public frmDangNhap()
        {
            InitializeComponent();
        }
        private void DangNhap_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = Connection.GetSqlConnection())
                {
                    con.Open();
                    MessageBox.Show("Kết nối SQL Server thành công!");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thể kết nối SQL Server!\n\n" + ex.Message,
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
        public static class UserSession
        {
            public static string MaDocGia { get; set; }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tentk = txtTenTaiKhoan.Text;
            string matkhau = txtMatKhau.Text;

            if (string.IsNullOrWhiteSpace(tentk))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(matkhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string vaiTro;
            string maDocGia = string.Empty; // Khai báo biến mã độc giả

            if (KiemTraTaiKhoan(tentk, matkhau, out vaiTro, out maDocGia)) // Thêm out maDocGia vào phương thức kiểm tra tài khoản
            {
                if (vaiTro == "Admin") // Vai trò Admin
                {
                    MessageBox.Show("Đăng nhập thành công với quyền Thủ thư!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UserSession.MaDocGia = maDocGia; // Lưu mã độc giả vào UserSession
                    this.Hide();
                    frmGiaoDienThuThu frmThuThu = new frmGiaoDienThuThu();
                    frmThuThu.ShowDialog();
                    this.Close();
                }
                else if (vaiTro == "User") // Vai trò User
                {
                    MessageBox.Show("Đăng nhập thành công với quyền Độc giả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UserSession.MaDocGia = maDocGia; // Lưu mã độc giả vào UserSession
                    this.Hide();
                    frmGiaoDienDocGia frmDocGia = new frmGiaoDienDocGia();
                    frmDocGia.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Vai trò không xác định, vui lòng thử lại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Tên tài khoản hoặc mật khẩu không chính xác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // Đặt placeholder ban đầu
            txtTenTaiKhoan.Text = "Tên đăng nhập";
            txtMatKhau.Text = "Mật khẩu";

            // Gắn sự kiện Enter và Leave cho TextBox
            txtTenTaiKhoan.Enter += Txt_Enter;
            txtTenTaiKhoan.Leave += Txt_Leave;

            txtMatKhau.Enter += Txt_Enter;
            txtMatKhau.Leave += Txt_Leave;
        }

        private bool KiemTraTaiKhoan(string tenDangNhap, string matKhau, out string vaiTro, out string maDocGia)
        {
            bool isValid = false;
            vaiTro = string.Empty;
            maDocGia = string.Empty;

            try
            {
                using (SqlConnection con = Connection.GetSqlConnection())
                {
                    con.Open();
                    string sqlQuery = "SELECT VaiTro, MaDocGia FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                        cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                vaiTro = reader["VaiTro"].ToString();
                                maDocGia = reader["MaDocGia"].ToString(); // Lấy mã độc giả
                                isValid = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isValid;
        }




        private void Txt_Enter(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && (textBox.Text == "Tên đăng nhập" || textBox.Text == "Mật khẩu"))
            {
                textBox.Text = string.Empty;
            }
        }

        private void Txt_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null && string.IsNullOrEmpty(textBox.Text))
            {
                if (textBox == txtTenTaiKhoan)
                {
                    textBox.Text = "Tên đăng nhập";
                }
                else if (textBox == txtMatKhau)
                {
                    textBox.Text = "Mật khẩu";
                }
            }
        }
    }
}
