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
    public partial class frmLichSuMuon : Form
    {
        private SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");

        public frmLichSuMuon()
        {
            InitializeComponent();
        }

        private void frmLichSuMuon_Load(object sender, EventArgs e)
        {
            try
            {
                // Lấy mã độc giả từ UserSession
                string maDocGia = UserSession.MaDocGia;

                if (string.IsNullOrEmpty(maDocGia))
                {
                    MessageBox.Show("Không có mã độc giả, vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Sử dụng using để đảm bảo kết nối được đóng đúng cách
                using (SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True"))
                {
                    con.Open();
                    dgvLichSuMuon.AutoGenerateColumns = false;

                    // Truy vấn để lấy lịch sử mượn sách (Ngày trả nhỏ hơn ngày hiện tại)
                    string lichSuMuonSql = @"
                    SELECT S.MaSach, S.TenSach, S.TacGia, S.NhaXuatBan, L.TenTheLoai, PM.NgayMuon, PM.NgayTra
                    FROM SACH S
                    JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
                    JOIN PHIEUTRA PM ON S.MaSach = PM.MaSach
                    WHERE PM.MaDocGia = @MaDocGia AND PM.NgayTra < GETDATE()";

                    // Sử dụng SqlDataAdapter để lấy dữ liệu từ SQL Server
                    SqlDataAdapter lichSuMuonAdapter = new SqlDataAdapter(lichSuMuonSql, con);
                    lichSuMuonAdapter.SelectCommand.Parameters.AddWithValue("@MaDocGia", maDocGia);

                    DataTable lichSuMuon = new DataTable();
                    lichSuMuonAdapter.Fill(lichSuMuon);

                    // Gán dữ liệu vào DataGridView
                    dgvLichSuMuon.DataSource = lichSuMuon;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử mượn sách: " + ex.Message);
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Lấy từ khóa tìm kiếm từ TextBox
                string keyword = txtTimKiem.Text.Trim();

                // Nếu từ khóa tìm kiếm trống, không tìm kiếm
                if (string.IsNullOrEmpty(keyword))
                {
                    MessageBox.Show("Vui lòng nhập tên sách cần tìm.");
                    return;
                }

                // Sử dụng using để đảm bảo kết nối được đóng đúng cách
                using (SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True"))
                {
                    con.Open();

                    // Cập nhật câu lệnh SQL để tìm kiếm theo tên sách
                    string searchQuery = @"
                SELECT S.*, L.TenTheLoai, T.TrangThai
                FROM SACH S
                JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
                JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang
                JOIN PHIEUMUON PM ON S.MaSach = PM.MaSach
                WHERE PM.MaDocGia = @MaDocGia AND S.TenSach LIKE @keyword";

                    // Tạo đối tượng SqlCommand và thêm tham số tìm kiếm
                    SqlCommand cmd = new SqlCommand(searchQuery, con);
                    cmd.Parameters.AddWithValue("@MaDocGia", UserSession.MaDocGia);
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    // Sử dụng SqlDataAdapter để lấy dữ liệu
                    SqlDataAdapter searchAdapter = new SqlDataAdapter(cmd);
                    DataTable searchResult = new DataTable();
                    searchAdapter.Fill(searchResult);

                    // Gán kết quả vào DataGridView
                    dgvLichSuMuon.DataSource = searchResult;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }
    }
}
