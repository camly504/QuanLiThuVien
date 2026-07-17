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

namespace Hệ_Thống_Quản_Lý_Thư_Viện
{
    public partial class frmTimKiem : Form
    {
        string maCheck = "";
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");
        public frmTimKiem()
        {
            InitializeComponent();
        }

        private void frmTimKiem_Load(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();
                dgvCheck.AutoGenerateColumns = false;

                // Hiển thị tất cả sách
                string sachSql = @"SELECT S.*, L.TenTheLoai, T.TrangThai
                                    FROM SACH S
                                    JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
                                    JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang";
                SqlDataAdapter sachAdapter = new SqlDataAdapter(sachSql, con);
                DataTable sach = new DataTable();
                sachAdapter.Fill(sach);
                dgvCheck.DataSource = sach;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                // Lấy từ khóa tìm kiếm từ TextBox
                string keyword = txtTimKiem.Text.Trim();

                // Kiểm tra tiêu chí tìm kiếm dựa trên RadioButton được chọn
                string searchQuery = "";

                if (rdMaSach.Checked)
                {
                    searchQuery = @"
            SELECT S.*, T.TrangThai, L.TenTheLoai
            FROM SACH S
            INNER JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
            INNER JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang
            WHERE S.MaSach LIKE @keyword";
                }
                else if (rdTenSach.Checked)
                {
                    searchQuery = @"
            SELECT S.*, T.TrangThai, L.TenTheLoai
            FROM SACH S
            INNER JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
            INNER JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang
            WHERE S.TenSach LIKE @keyword";
                }
                else if (rdTheLoai.Checked)
                {
                    searchQuery = @"
            SELECT S.*, T.TrangThai, L.TenTheLoai
            FROM SACH S
            INNER JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
            INNER JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang
            WHERE L.TenTheLoai LIKE @keyword";
                }
                else if (rdTacGia.Checked)
                {
                    searchQuery = @"
            SELECT S.*, T.TrangThai, L.TenTheLoai
            FROM SACH S
            INNER JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
            INNER JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang
            WHERE S.TacGia LIKE @keyword";
                }
                else if (rdTinhTrang.Checked)
                {
                    searchQuery = @"
            SELECT S.*, T.TrangThai, L.TenTheLoai
            FROM SACH S
            INNER JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
            INNER JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang
            WHERE T.TrangThai LIKE @keyword";
                }
                else if (rdNXB.Checked)
                {
                    searchQuery = @"
            SELECT S.*, T.TrangThai, L.TenTheLoai
            FROM SACH S
            INNER JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
            INNER JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang
            WHERE S.NhaXuatBan LIKE @keyword";
                }
                else
                {
                    con.Close();
                    return; // Nếu không chọn tiêu chí tìm kiếm nào thì thoát
                }

                // Thực hiện tìm kiếm với truy vấn SQL tương ứng
                SqlCommand cmd = new SqlCommand(searchQuery, con);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter searchAdapter = new SqlDataAdapter(cmd);
                DataTable searchResult = new DataTable();
                searchAdapter.Fill(searchResult);

                // Gán kết quả vào DataGridView
                dgvCheck.DataSource = searchResult;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
            finally
            {
                con.Close(); // Đảm bảo kết nối được đóng
            }
        }
    }
}
