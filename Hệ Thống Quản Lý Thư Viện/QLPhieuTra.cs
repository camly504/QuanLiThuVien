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
    public partial class frmQLPhieuTra : Form
    {
        string maPT = "";
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");
        public frmQLPhieuTra()
        {
            InitializeComponent();
        }

        private void frmQLPhieuTra_Load(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                // Cấu hình DataGridView
                dgvPhieuTra.AutoGenerateColumns = false;

                // Truy vấn để lấy dữ liệu từ PHIEUTRA và SACH
                string phieuTraSql = @"
                SELECT  PHIEUTRA.MaPhieu,
                        PHIEUTRA.MaDocGia, 
                        DOCGIA.HoTen,
                        PHIEUTRA.MaSach,
                        SACH.TenSach,
                        PHIEUTRA.NgayMuon,
                        PHIEUTRA.NgayTra 
                FROM PHIEUTRA
                    INNER JOIN DOCGIA ON PHIEUTRA.MaDocGia = DOCGIA.MaDocGia
                    INNER JOIN SACH ON PHIEUTRA.MaSach = SACH.MaSach";

                SqlDataAdapter phieuTraAdapter = new SqlDataAdapter(phieuTraSql, con);
                DataTable phieuTra = new DataTable();
                phieuTraAdapter.Fill(phieuTra);

                // Gán dữ liệu vào DataGridView
                dgvPhieuTra.DataSource = phieuTra;

                // Đảm bảo DataGridView hiển thị cột TenSach
                if (!dgvPhieuTra.Columns.Contains("TenSach"))
                {
                    DataGridViewTextBoxColumn tenSachColumn = new DataGridViewTextBoxColumn();
                    tenSachColumn.DataPropertyName = "TenSach";
                    tenSachColumn.HeaderText = "Tên Sách";
                    tenSachColumn.Name = "TenSach";
                    dgvPhieuTra.Columns.Add(tenSachColumn);
                }

                // Đảm bảo DataGridView hiển thị cột HoTen
                if (!dgvPhieuTra.Columns.Contains("HoTen"))
                {
                    DataGridViewTextBoxColumn hoTenColumn = new DataGridViewTextBoxColumn();
                    hoTenColumn.DataPropertyName = "HoTen";
                    hoTenColumn.HeaderText = "Họ tên";
                    hoTenColumn.Name = "HoTen";
                    dgvPhieuTra.Columns.Add(hoTenColumn);
                }

                // Xóa các Binding cũ trước khi thêm Binding mới
                txtMaPhieuTra.DataBindings.Clear();
                txtMaDocGia.DataBindings.Clear();
                txtMaSach.DataBindings.Clear();
                dateNgayMuon.DataBindings.Clear();
                dateNgayTra.DataBindings.Clear();

                // Gán Binding cho các TextBox và DateTimePicker
                txtMaPhieuTra.DataBindings.Add("Text", dgvPhieuTra.DataSource, "MaPhieu", false, DataSourceUpdateMode.Never);
                txtMaDocGia.DataBindings.Add("Text", dgvPhieuTra.DataSource, "MaDocGia", false, DataSourceUpdateMode.Never);
                txtMaSach.DataBindings.Add("Text", dgvPhieuTra.DataSource, "MaSach", false, DataSourceUpdateMode.Never);
                dateNgayMuon.DataBindings.Add("Text", dgvPhieuTra.DataSource, "NgayMuon", false, DataSourceUpdateMode.Never);
                dateNgayTra.DataBindings.Add("Text", dgvPhieuTra.DataSource, "NgayTra", false, DataSourceUpdateMode.Never);

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            txtMaPhieuTra.Clear();
            txtMaDocGia.Clear();
            txtMaSach.Clear();
            dateNgayTra.Value = DateTime.Now;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra thông tin
                if (string.IsNullOrWhiteSpace(txtMaPhieuTra.Text) || string.IsNullOrWhiteSpace(txtMaDocGia.Text) ||
                    string.IsNullOrWhiteSpace(txtMaSach.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin trước khi thêm!");
                    return;
                }

                con.Open();

                // Kiểm tra trùng lặp MaPhieu
                string sqlCheckMaPhieu = "SELECT COUNT(*) FROM PHIEUTRA WHERE MaPhieu = @MaPhieu";
                SqlCommand cmdCheck = new SqlCommand(sqlCheckMaPhieu, con);
                cmdCheck.Parameters.AddWithValue("@MaPhieu", txtMaPhieuTra.Text);
                int count = (int)cmdCheck.ExecuteScalar();

                if (count == 0)
                {
                    // Chèn dữ liệu nếu không trùng lặp
                    string sqlInsertPhieuTra = @"INSERT INTO PHIEUTRA (MaPhieu, MaDocGia, MaSach, NgayMuon, NgayTra) 
                                          VALUES (@MaPhieu, @MaDocGia, @MaSach, @NgayMuon, @NgayTra)";
                    SqlCommand cmdInsertPhieuTra = new SqlCommand(sqlInsertPhieuTra, con);

                    cmdInsertPhieuTra.Parameters.AddWithValue("@MaPhieu", txtMaPhieuTra.Text);
                    cmdInsertPhieuTra.Parameters.AddWithValue("@MaDocGia", txtMaDocGia.Text);
                    cmdInsertPhieuTra.Parameters.AddWithValue("@MaSach", txtMaSach.Text);
                    cmdInsertPhieuTra.Parameters.AddWithValue("@NgayMuon", dateNgayMuon.Value);
                    cmdInsertPhieuTra.Parameters.AddWithValue("@NgayTra", dateNgayTra.Value);

                    cmdInsertPhieuTra.ExecuteNonQuery();

                    MessageBox.Show("Thêm phiếu trả thành công!");
                    con.Close();

                    // Tải lại danh sách phiếu trả
                    frmQLPhieuTra_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("Mã phiếu trả đã tồn tại. Vui lòng kiểm tra lại!");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Lỗi khi thêm phiếu trả: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                // Câu lệnh SQL để sửa phiếu trả
                string updateQuery = @"UPDATE PHIEUTRA 
                               SET MaDocGia = @MaDocGia, MaSach = @MaSach, NgayMuon = @NgayMuon, NgayTra = @NgayTra
                               WHERE MaPhieu = @MaPhieu";
                SqlCommand cmd = new SqlCommand(updateQuery, con);

                // Add parameters
                cmd.Parameters.AddWithValue("@MaPhieu", txtMaPhieuTra.Text.Trim());
                cmd.Parameters.AddWithValue("@MaDocGia", txtMaDocGia.Text.Trim());
                cmd.Parameters.AddWithValue("@MaSach", txtMaSach.Text.Trim());
                cmd.Parameters.AddWithValue("@NgayMuon", dateNgayMuon.Value);  // Assuming this should be a different date
                cmd.Parameters.AddWithValue("@NgayTra", dateNgayTra.Value);  // The return date

                // Execute the query
                cmd.ExecuteNonQuery();

                MessageBox.Show("Sửa phiếu trả thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa phiếu trả: " + ex.Message);
            }
            finally
            {
                // Close the connection
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }

                // Tải lại dữ liệu
                frmQLPhieuTra_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                // Câu lệnh SQL để xóa phiếu trả
                string deleteQuery = @"DELETE FROM PHIEUTRA WHERE MaPhieu = @MaPhieu";
                SqlCommand cmd = new SqlCommand(deleteQuery, con);
                cmd.Parameters.AddWithValue("@MaPhieu", txtMaPhieuTra.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Xóa phiếu trả thành công!");
                con.Close();

                // Tải lại dữ liệu
                frmQLPhieuTra_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa phiếu trả: " + ex.Message);
            }
        }

        private void btnTimKiemPhieuTra_Click(object sender, EventArgs e)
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

                // Câu truy vấn tìm kiếm (kết hợp PHIEUTRA, SACH và DOCGIA để lấy HoTen và NgayMuon)
                string searchQuery = @"
SELECT PHIEUTRA.MaPhieu, PHIEUTRA.MaDocGia, DOCGIA.HoTen, PHIEUTRA.MaSach, SACH.TenSach, 
       PHIEUTRA.NgayMuon, PHIEUTRA.NgayTra
FROM PHIEUTRA
INNER JOIN SACH ON PHIEUTRA.MaSach = SACH.MaSach
INNER JOIN DOCGIA ON PHIEUTRA.MaDocGia = DOCGIA.MaDocGia
WHERE PHIEUTRA.MaPhieu LIKE @keyword 
   OR PHIEUTRA.MaDocGia LIKE @keyword 
   OR PHIEUTRA.MaSach LIKE @keyword 
   OR SACH.TenSach LIKE @keyword
   OR DOCGIA.HoTen LIKE @keyword";  // Thêm điều kiện tìm kiếm theo HoTen và NgayMuon

                SqlCommand cmd = new SqlCommand(searchQuery, con);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                SqlDataAdapter searchAdapter = new SqlDataAdapter(cmd);
                DataTable searchResult = new DataTable();
                searchAdapter.Fill(searchResult);

                // Gán kết quả vào DataGridView
                dgvPhieuTra.DataSource = searchResult;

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
    SELECT PHIEUTRA.MaPhieu, PHIEUTRA.MaDocGia, DOCGIA.HoTen, PHIEUTRA.MaSach, SACH.TenSach, 
           PHIEUTRA.NgayMuon, PHIEUTRA.NgayTra
    FROM PHIEUTRA
    INNER JOIN SACH ON PHIEUTRA.MaSach = SACH.MaSach
    INNER JOIN DOCGIA ON PHIEUTRA.MaDocGia = DOCGIA.MaDocGia
    WHERE PHIEUTRA.MaSach LIKE @keyword";
                }
                else if (rdMaDocGia.Checked)
                {
                    searchQuery = @"
    SELECT PHIEUTRA.MaPhieu, PHIEUTRA.MaDocGia, DOCGIA.HoTen, PHIEUTRA.MaSach, SACH.TenSach, 
           PHIEUTRA.NgayMuon, PHIEUTRA.NgayTra
    FROM PHIEUTRA
    INNER JOIN SACH ON PHIEUTRA.MaSach = SACH.MaSach
    INNER JOIN DOCGIA ON PHIEUTRA.MaDocGia = DOCGIA.MaDocGia
    WHERE PHIEUTRA.MaDocGia LIKE @keyword";
                }
                else if (rdNgayTra.Checked)
                {
                    searchQuery = @"
    SELECT PHIEUTRA.MaPhieu, PHIEUTRA.MaDocGia, DOCGIA.HoTen, PHIEUTRA.MaSach, SACH.TenSach, 
           PHIEUTRA.NgayMuon, PHIEUTRA.NgayTra
    FROM PHIEUTRA
    INNER JOIN SACH ON PHIEUTRA.MaSach = SACH.MaSach
    INNER JOIN DOCGIA ON PHIEUTRA.MaDocGia = DOCGIA.MaDocGia
    WHERE CONVERT(VARCHAR, PHIEUTRA.NgayTra, 105) LIKE @keyword"; // So sánh ngày dưới dạng chuỗi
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
                dgvPhieuTra.DataSource = searchResult;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }
    }
}
