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
using static Hệ_Thống_Quản_Lý_Thư_Viện.frmDangNhap;

namespace Hệ_Thống_Quản_Lý_Thư_Viện
{
    public partial class frmDoiMatKhau : Form
    {
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {

        }

        private void btnChapNhan_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra các trường nhập liệu
                if (string.IsNullOrEmpty(txtMKCu.Text) || string.IsNullOrEmpty(txtMKMoi.Text) || string.IsNullOrEmpty(txtXacNhanMK.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtMKMoi.Text != txtXacNhanMK.Text)
                {
                    MessageBox.Show("Mật khẩu mới và mật khẩu nhập lại không khớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Mở kết nối cơ sở dữ liệu
                con.Open();

                // Lấy mã độc giả từ phiên đăng nhập
                string maDocGia = UserSession.MaDocGia;

                if (string.IsNullOrEmpty(maDocGia))
                {
                    MessageBox.Show("Không xác định được mã độc giả, vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra mật khẩu cũ có chính xác hay không
                string checkPasswordQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE MaDocGia = @MaDocGia AND MatKhau = @MatKhauCu";
                SqlCommand checkPasswordCmd = new SqlCommand(checkPasswordQuery, con);
                checkPasswordCmd.Parameters.AddWithValue("@MaDocGia", maDocGia);
                checkPasswordCmd.Parameters.AddWithValue("@MatKhauCu", txtMKCu.Text);

                int count = (int)checkPasswordCmd.ExecuteScalar();
                if (count == 0)
                {
                    MessageBox.Show("Mật khẩu cũ không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật mật khẩu mới
                string updatePasswordQuery = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE MaDocGia = @MaDocGia";
                SqlCommand updatePasswordCmd = new SqlCommand(updatePasswordQuery, con);
                updatePasswordCmd.Parameters.AddWithValue("@MatKhauMoi", txtMKMoi.Text);
                updatePasswordCmd.Parameters.AddWithValue("@MaDocGia", maDocGia);

                int rowsAffected = updatePasswordCmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Xóa nội dung các ô nhập liệu
                    txtMKCu.Clear();
                    txtMKMoi.Clear();
                    txtXacNhanMK.Clear();
                }
                else
                {
                    MessageBox.Show("Đổi mật khẩu không thành công. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Đảm bảo kết nối luôn được đóng
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.txtMKCu.Clear();
            this.txtMKMoi.Clear();
            this.txtXacNhanMK.Clear();
        }
    }
}
