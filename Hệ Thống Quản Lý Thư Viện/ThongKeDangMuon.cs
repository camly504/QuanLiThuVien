using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Aspose.Words;
using Aspose.Words.Tables;

namespace Hệ_Thống_Quản_Lý_Thư_Viện
{
    public partial class frmThongKeDangMuon : Form
    {
        string maDM = "";
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");
        public frmThongKeDangMuon()
        {
            InitializeComponent();
        }

        private void frmThongKeDangMuon_Load(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                dgvDangMuon.AutoGenerateColumns = false;

                // Hiển thị tất cả độc giả
                string dangMuonSql = @"
                            SELECT DOCGIA.HoTen, SACH.TenSach, PHIEUMUON.NgayMuon, PHIEUMUON.NgayPhaiTra
                            FROM PHIEUMUON
                            INNER JOIN DOCGIA ON PHIEUMUON.MaDocGia = DOCGIA.MaDocGia
                            INNER JOIN SACH ON PHIEUMUON.MaSach = SACH.MaSach";
                SqlDataAdapter dangMuonAdapter = new SqlDataAdapter(dangMuonSql, con);
                DataTable dangMuon = new DataTable();
                dangMuonAdapter.Fill(dangMuon);
                dgvDangMuon.DataSource = dangMuon;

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
                SELECT PHIEUMUON.*, DOCGIA.HoTen, SACH.TenSach 
                FROM PHIEUMUON
                INNER JOIN DOCGIA ON PHIEUMUON.MaDocGia = DOCGIA.MaDocGia
                INNER JOIN SACH ON PHIEUMUON.MaSach = SACH.MaSach
                WHERE DOCGIA.HoTen LIKE @keyword";
                }
                else if (rdTenSach.Checked)
                {
                    searchQuery = @"
                SELECT PHIEUMUON.*, DOCGIA.HoTen, SACH.TenSach 
                FROM PHIEUMUON
                INNER JOIN DOCGIA ON PHIEUMUON.MaDocGia = DOCGIA.MaDocGia
                INNER JOIN SACH ON PHIEUMUON.MaSach = SACH.MaSach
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
                dgvDangMuon.DataSource = searchResult;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }
    }
}
