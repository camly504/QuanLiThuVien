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
    public partial class frmThongKeDaTra : Form
    {
        string maDT = "";
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");
        public frmThongKeDaTra()
        {
            InitializeComponent();
        }

        private void frmThongKeDaTra_Load(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                dgvDaTra.AutoGenerateColumns = false;

                // Hiển thị tất cả độc giả
                string daTraSql = @"
                    SELECT DOCGIA.HoTen, SACH.TenSach, PHIEUTRA.NgayMuon, PHIEUTRA.NgayTra
                    FROM PHIEUTRA
                    INNER JOIN DOCGIA ON PHIEUTRA.MaDocGia = DOCGIA.MaDocGia
                    INNER JOIN SACH ON PHIEUTRA.MaSach = SACH.MaSach";

                SqlDataAdapter daTraAdapter = new SqlDataAdapter(daTraSql, con);
                DataTable daTra = new DataTable();
                daTraAdapter.Fill(daTra);
                dgvDaTra.DataSource = daTra;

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

                if (rdHoTen.Checked)
                {
                    searchQuery = @"
                SELECT PHIEUTRA.*, DOCGIA.HoTen, SACH.TenSach 
                FROM PHIEUTRA
                INNER JOIN DOCGIA ON PHIEUTRA.MaDocGia = DOCGIA.MaDocGia
                INNER JOIN SACH ON PHIEUTRA.MaSach = SACH.MaSach
                WHERE DOCGIA.HoTen LIKE @keyword";
                }
                else if (rdTenSach.Checked)
                {
                    searchQuery = @"
                SELECT PHIEUTRA.*, DOCGIA.HoTen, SACH.TenSach 
                FROM PHIEUTRA
                INNER JOIN DOCGIA ON PHIEUTRA.MaDocGia = DOCGIA.MaDocGia
                INNER JOIN SACH ON PHIEUTRA.MaSach = SACH.MaSach
                WHERE SACH.TenSach LIKE @keyword";
                }
                else
                {
                    con.Close();
                    return;
                }

                // Thực hiện tìm kiếm với truy vấn SQL tương ứng
                SqlCommand cmd = new SqlCommand(searchQuery, con);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter searchAdapter = new SqlDataAdapter(cmd);
                DataTable searchResult = new DataTable();
                searchAdapter.Fill(searchResult);

                // Gán kết quả vào DataGridView
                dgvDaTra.DataSource = searchResult;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }
    }
}
