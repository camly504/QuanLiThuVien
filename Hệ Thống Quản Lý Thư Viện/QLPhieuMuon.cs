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
    public partial class frmQLPhieuMuon : Form
    {
        string maPM = "";
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");
        public frmQLPhieuMuon()
        {
            InitializeComponent();
        }

        private void frmQLPhieuMuon_Load(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                dgvPhieuMuon.AutoGenerateColumns = false;

                // Hiển thị tất cả phiếu mượn với tên độc giả
                string phieuMuonSql = @"
            SELECT PHIEUMUON.MaPhieu, 
                   PHIEUMUON.MaDocGia, 
                   DOCGIA.HoTen, 
                   PHIEUMUON.MaSach,
                   Sach.TenSach,
                   PHIEUMUON.NgayMuon, 
                   PHIEUMUON.NgayPhaiTra
            FROM PHIEUMUON
            INNER JOIN SACH ON PHIEUMUON.MaSach = SACH.MaSach
            INNER JOIN DOCGIA ON PHIEUMUON.MaDocGia = DOCGIA.MaDocGia";
                SqlDataAdapter phieuMuonAdapter = new SqlDataAdapter(phieuMuonSql, con);
                DataTable phieuMuon = new DataTable();
                phieuMuonAdapter.Fill(phieuMuon);
                dgvPhieuMuon.DataSource = phieuMuon;

                // Xóa các Binding cũ trước khi thêm Binding mới
                txtMaPhieuMuon.DataBindings.Clear();
                txtMaDGPhieuMuon.DataBindings.Clear();
                txtMaSachPhieuMuon.DataBindings.Clear();
                dateTimePickerNgayMuon.DataBindings.Clear();
                dateTimePickerNgayPhaiTra.DataBindings.Clear();

                // Gán các Binding cho các TextBox và ComboBox
                txtMaPhieuMuon.DataBindings.Add("Text", dgvPhieuMuon.DataSource, "MaPhieu", false, DataSourceUpdateMode.Never);
                txtMaDGPhieuMuon.DataBindings.Add("Text", dgvPhieuMuon.DataSource, "MaDocGia", false, DataSourceUpdateMode.Never);
                txtMaSachPhieuMuon.DataBindings.Add("Text", dgvPhieuMuon.DataSource, "MaSach", false, DataSourceUpdateMode.Never);
                dateTimePickerNgayMuon.DataBindings.Add("Text", dgvPhieuMuon.DataSource, "NgayMuon", false, DataSourceUpdateMode.Never);
                dateTimePickerNgayPhaiTra.DataBindings.Add("Text", dgvPhieuMuon.DataSource, "NgayPhaiTra", false, DataSourceUpdateMode.Never);

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }

        }

        private void btnTimKiemPhieuMuon_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                // Lấy từ khóa tìm kiếm từ TextBox
                string keyword = txtTimKiem.Text.Trim();
                if (string.IsNullOrEmpty(keyword))
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.");
                    return;
                }

                // Câu truy vấn tìm kiếm, bao gồm tìm theo tên độc giả và tên sách
                string searchQuery = @"
        SELECT PHIEUMUON.MaPhieu, 
               PHIEUMUON.MaDocGia, 
               DOCGIA.HoTen, 
               PHIEUMUON.MaSach, 
               SACH.TenSach,  -- Thêm TenSach vào SELECT
               PHIEUMUON.NgayMuon, 
               PHIEUMUON.NgayPhaiTra
        FROM PHIEUMUON
        INNER JOIN DOCGIA ON PHIEUMUON.MaDocGia = DOCGIA.MaDocGia
        INNER JOIN SACH ON PHIEUMUON.MaSach = SACH.MaSach -- Thêm INNER JOIN với bảng SACH
        WHERE DOCGIA.HoTen LIKE @keyword 
              OR PHIEUMUON.MaPhieu LIKE @keyword 
              OR PHIEUMUON.MaDocGia LIKE @keyword 
              OR PHIEUMUON.MaSach LIKE @keyword
              OR SACH.TenSach LIKE @keyword";  // Thêm điều kiện tìm theo TenSach

                SqlCommand cmd = new SqlCommand(searchQuery, con);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter searchAdapter = new SqlDataAdapter(cmd);
                DataTable searchResult = new DataTable();
                searchAdapter.Fill(searchResult);

                // Gán kết quả vào DataGridView
                dgvPhieuMuon.DataSource = searchResult;

                if (searchResult.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả nào phù hợp.");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            txtMaPhieuMuon.Clear();
            txtMaDGPhieuMuon.Clear();
            txtMaSachPhieuMuon.Clear();
            dateTimePickerNgayMuon.Value = DateTime.Now;
            dateTimePickerNgayPhaiTra.Value = DateTime.Now;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra thông tin
                if (string.IsNullOrWhiteSpace(txtMaPhieuMuon.Text) || string.IsNullOrWhiteSpace(txtMaDGPhieuMuon.Text) ||
                    string.IsNullOrWhiteSpace(txtMaSachPhieuMuon.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin trước khi thêm!");
                    return;
                }

                con.Open();

                // Kiểm tra trùng lặp MaPhieu
                string sqlCheckMaPhieu = "SELECT COUNT(*) FROM PHIEUMUON WHERE MaPhieu = @MaPhieu";
                SqlCommand cmdCheck = new SqlCommand(sqlCheckMaPhieu, con);
                cmdCheck.Parameters.AddWithValue("@MaPhieu", txtMaPhieuMuon.Text);
                int count = (int)cmdCheck.ExecuteScalar();

                if (count == 0)
                {
                    // Chèn dữ liệu nếu không trùng lặp
                    string sqlInsertPhieuMuon = @"INSERT INTO PHIEUMUON (MaPhieu, MaDocGia, MaSach, NgayMuon, NgayPhaiTra) 
                                          VALUES (@MaPhieu, @MaDocGia, @MaSach, @NgayMuon, @NgayPhaiTra)";
                    SqlCommand cmdInsertPhieuMuon = new SqlCommand(sqlInsertPhieuMuon, con);

                    cmdInsertPhieuMuon.Parameters.AddWithValue("@MaPhieu", txtMaPhieuMuon.Text);
                    cmdInsertPhieuMuon.Parameters.AddWithValue("@MaDocGia", txtMaDGPhieuMuon.Text);
                    cmdInsertPhieuMuon.Parameters.AddWithValue("@MaSach", txtMaSachPhieuMuon.Text);
                    cmdInsertPhieuMuon.Parameters.AddWithValue("@NgayMuon", dateTimePickerNgayMuon.Value);
                    cmdInsertPhieuMuon.Parameters.AddWithValue("@NgayPhaiTra", dateTimePickerNgayPhaiTra.Value);

                    cmdInsertPhieuMuon.ExecuteNonQuery();

                    MessageBox.Show("Thêm phiếu mượn thành công!");
                    con.Close();

                    // Tải lại danh sách phiếu mượn
                    frmQLPhieuMuon_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("Mã phiếu mượn đã tồn tại. Vui lòng kiểm tra lại!");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Lỗi khi thêm phiếu mượn: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                // Câu lệnh SQL để xóa phiếu mượn
                string deleteQuery = @"DELETE FROM PHIEUMUON WHERE MaPhieu = @MaPhieu";
                SqlCommand cmd = new SqlCommand(deleteQuery, con);
                cmd.Parameters.AddWithValue("@MaPhieu", txtMaPhieuMuon.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Xóa phiếu mượn thành công!");
                con.Close();

                // Tải lại dữ liệu
                frmQLPhieuMuon_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa phiếu mượn: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                // Câu lệnh SQL để sửa phiếu mượn
                string updateQuery = @"UPDATE PHIEUMUON 
                                       SET MaDocGia = @MaDocGia, MaSach = @MaSach, NgayMuon = @NgayMuon, NgayPhaiTra = @NgayPhaiTra
                                       WHERE MaPhieu = @MaPhieu";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@MaPhieu", txtMaPhieuMuon.Text.Trim());
                cmd.Parameters.AddWithValue("@MaDocGia", txtMaDGPhieuMuon.Text.Trim());
                cmd.Parameters.AddWithValue("@MaSach", txtMaSachPhieuMuon.Text.Trim());
                cmd.Parameters.AddWithValue("@NgayMuon", dateTimePickerNgayMuon.Value);
                cmd.Parameters.AddWithValue("@NgayPhaiTra", dateTimePickerNgayPhaiTra.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Sửa phiếu mượn thành công!");
                con.Close();

                // Tải lại dữ liệu
                frmQLPhieuMuon_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa phiếu mượn: " + ex.Message);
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
                SELECT PHIEUMUON.MaPhieu, 
                       PHIEUMUON.MaDocGia, 
                       DOCGIA.HoTen, 
                       PHIEUMUON.MaSach, 
                       SACH.TenSach,  -- Thêm trường TenSach vào câu truy vấn
                       PHIEUMUON.NgayMuon, 
                       PHIEUMUON.NgayPhaiTra
                FROM PHIEUMUON
                INNER JOIN SACH ON PHIEUMUON.MaSach = SACH.MaSach
                INNER JOIN DOCGIA ON PHIEUMUON.MaDocGia = DOCGIA.MaDocGia
                WHERE PHIEUMUON.MaSach LIKE @keyword";
                }
                else if (rdMaDocGia.Checked)
                {
                    searchQuery = @"
                SELECT PHIEUMUON.MaPhieu, 
                       PHIEUMUON.MaDocGia, 
                       DOCGIA.HoTen, 
                       PHIEUMUON.MaSach, 
                       SACH.TenSach,  -- Thêm trường TenSach vào câu truy vấn
                       PHIEUMUON.NgayMuon, 
                       PHIEUMUON.NgayPhaiTra
                FROM PHIEUMUON
                INNER JOIN SACH ON PHIEUMUON.MaSach = SACH.MaSach
                INNER JOIN DOCGIA ON PHIEUMUON.MaDocGia = DOCGIA.MaDocGia
                WHERE PHIEUMUON.MaDocGia LIKE @keyword";
                }
                else if (rdNgayMuon.Checked)
                {
                    searchQuery = @"
                SELECT PHIEUMUON.MaPhieu, 
                       PHIEUMUON.MaDocGia, 
                       DOCGIA.HoTen, 
                       PHIEUMUON.MaSach, 
                       SACH.TenSach,  -- Thêm trường TenSach vào câu truy vấn
                       PHIEUMUON.NgayMuon, 
                       PHIEUMUON.NgayPhaiTra
                FROM PHIEUMUON
                INNER JOIN SACH ON PHIEUMUON.MaSach = SACH.MaSach
                INNER JOIN DOCGIA ON PHIEUMUON.MaDocGia = DOCGIA.MaDocGia
                WHERE CONVERT(DATE, PHIEUMUON.NgayMuon) LIKE @keyword";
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
                dgvPhieuMuon.DataSource = searchResult;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }
    }
}
