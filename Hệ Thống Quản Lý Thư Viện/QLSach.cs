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
    public partial class QLSach : Form
    {
        string maSach = "";
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");

        public QLSach()
        {
            InitializeComponent();
        }

        private void QLSach_Load(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                dgvSach.AutoGenerateColumns = false;

                DataTable theLoai = new DataTable();
                string theLoaiSql = @"SELECT * FROM THELOAI";
                SqlDataAdapter theLoaiAdapter = new SqlDataAdapter(theLoaiSql, con);
                theLoaiAdapter.Fill(theLoai);
                cboTheLoai.DataSource = theLoai;
                cboTheLoai.DisplayMember = "TenTheLoai"; // Tên cột hiển thị trong ComboBox
                cboTheLoai.ValueMember = "MaTheLoai";    // Tên cột giá trị (Value) của ComboBox

                DataTable tinhTrang = new DataTable();
                string tinhTrangSql = @"SELECT * FROM TINHTRANG";
                SqlDataAdapter tinhTrangAdapter = new SqlDataAdapter(tinhTrangSql, con);
                tinhTrangAdapter.Fill(tinhTrang);
                cboTinhTrang.DataSource = tinhTrang;
                cboTinhTrang.DisplayMember = "TrangThai"; // Tên cột hiển thị trong ComboBox
                cboTinhTrang.ValueMember = "MaTinhTrang";    // Tên cột giá trị (Value) của ComboBox

                // Hiển thị tất cả sách
                string sachSql = @"SELECT S.*, L.TenTheLoai, T.TrangThai
                                    FROM SACH S
                                    JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
                                    JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang";
                SqlDataAdapter sachAdapter = new SqlDataAdapter(sachSql, con);
                DataTable sach = new DataTable();
                sachAdapter.Fill(sach);
                dgvSach.DataSource = sach;


                // Xóa các Binding cũ trước khi thêm Binding mới
                txtMaSach.DataBindings.Clear();
                txtTenSach.DataBindings.Clear();
                txtTacGia.DataBindings.Clear();
                txtNXB.DataBindings.Clear();
                cboTheLoai.DataBindings.Clear();
                txtSoLuong.DataBindings.Clear();
                cboTinhTrang.DataBindings.Clear();

                // Gán các Binding cho các TextBox và ComboBox
                txtMaSach.DataBindings.Add("Text", dgvSach.DataSource, "MaSach", false, DataSourceUpdateMode.Never);
                txtTenSach.DataBindings.Add("Text", dgvSach.DataSource, "TenSach", false, DataSourceUpdateMode.Never);
                txtTacGia.DataBindings.Add("Text", dgvSach.DataSource, "TacGia", false, DataSourceUpdateMode.Never);
                txtNXB.DataBindings.Add("Text", dgvSach.DataSource, "NhaXuatBan", false, DataSourceUpdateMode.Never);
                cboTheLoai.DataBindings.Add("Text", dgvSach.DataSource, "TenTheLoai", false, DataSourceUpdateMode.Never);
                txtSoLuong.DataBindings.Add("Text", dgvSach.DataSource, "SoLuong", false, DataSourceUpdateMode.Never);
                cboTinhTrang.DataBindings.Add("Text", dgvSach.DataSource, "TrangThai", false, DataSourceUpdateMode.Never);
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }

        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtTacGia.Clear();
            cboTheLoai.Text = "";
            txtNXB.Clear();
            txtSoLuong.Clear();
            cboTinhTrang.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra thông tin
                if (string.IsNullOrWhiteSpace(txtMaSach.Text) || string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                    string.IsNullOrWhiteSpace(txtTacGia.Text) || string.IsNullOrWhiteSpace(txtNXB.Text) ||
                    string.IsNullOrWhiteSpace(cboTheLoai.Text) || string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                    string.IsNullOrWhiteSpace(cboTinhTrang.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin trước khi thêm!");
                    return;
                }

                con.Open();

                // Kiểm tra trùng lặp MaSach
                string sqlCheckMaSach = "SELECT COUNT(*) FROM SACH WHERE MaSach = @MaSach";
                SqlCommand cmdCheck = new SqlCommand(sqlCheckMaSach, con);
                cmdCheck.Parameters.AddWithValue("@MaSach", txtMaSach.Text);
                int count = (int)cmdCheck.ExecuteScalar();

                if (count == 0)
                {
                    // Chèn dữ liệu nếu không trùng lặp
                    string sqlInsertSach = @"INSERT INTO SACH (MaSach, TenSach, TacGia, NhaXuatBan, SoLuong, MaTheLoai, MaTinhTrang) 
                                 VALUES (@MaSach, @TenSach, @TacGia, @NhaXuatBan, @SoLuong, @MaTheLoai, @MaTinhTrang)";
                    SqlCommand cmdInsertSach = new SqlCommand(sqlInsertSach, con);

                    cmdInsertSach.Parameters.AddWithValue("@MaSach", txtMaSach.Text);
                    cmdInsertSach.Parameters.AddWithValue("@TenSach", txtTenSach.Text);
                    cmdInsertSach.Parameters.AddWithValue("@TacGia", txtTacGia.Text);
                    cmdInsertSach.Parameters.AddWithValue("@NhaXuatBan", txtNXB.Text);
                    cmdInsertSach.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text);
                    cmdInsertSach.Parameters.AddWithValue("@MaTheLoai", cboTheLoai.SelectedValue);
                    cmdInsertSach.Parameters.AddWithValue("@MaTinhTrang", cboTinhTrang.SelectedValue);

                    cmdInsertSach.ExecuteNonQuery();

                    con.Close();

                    MessageBox.Show("Thêm sách thành công!");
                    QLSach_Load(sender, e); // Reload danh sách
                }
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Lỗi khi thêm sách: " + ex.Message);
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra nếu thông tin không hợp lệ (ví dụ: trường trống)
                if (string.IsNullOrWhiteSpace(txtMaSach.Text) || string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                    string.IsNullOrWhiteSpace(txtTacGia.Text) || string.IsNullOrWhiteSpace(txtNXB.Text) || string.IsNullOrWhiteSpace(cboTheLoai.Text) ||
                    string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(cboTinhTrang.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin trước khi cập nhật!");
                    return;
                }

                // Mở kết nối cơ sở dữ liệu
                con.Open();

                // Cập nhật thông tin sách
                string sqlUpdateSach = @"UPDATE SACH 
                                 SET TenSach = @TenSach, TacGia = @TacGia, NhaXuatBan = @NhaXuatBan, SoLuong = @SoLuong
                                 WHERE MaSach = @MaSach";
                SqlCommand cmdUpdateSach = new SqlCommand(sqlUpdateSach, con);
                cmdUpdateSach.Parameters.AddWithValue("@MaSach", txtMaSach.Text);  // Mã sách cần cập nhật
                cmdUpdateSach.Parameters.AddWithValue("@TenSach", txtTenSach.Text);  // Tên sách
                cmdUpdateSach.Parameters.AddWithValue("@TacGia", txtTacGia.Text);  // Tác giả
                cmdUpdateSach.Parameters.AddWithValue("@NhaXuatBan", txtNXB.Text);  // Nhà xuất bản
                cmdUpdateSach.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text);  // Số lượng
                cmdUpdateSach.Parameters.AddWithValue("@TenTheLoai", cboTheLoai.Text);  // Thể loại
                cmdUpdateSach.Parameters.AddWithValue("@TrangThai", cboTinhTrang.Text);
                cmdUpdateSach.ExecuteNonQuery();  // Thực thi câu lệnh UPDATE

                con.Close();

                // Hiển thị thông báo thành công và tải lại danh sách sách
                MessageBox.Show("Cập nhật thông tin sách thành công!");

                // Tải lại dữ liệu cho DataGridView
                QLSach_Load(sender, e);
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Lỗi khi cập nhật sách: " + ex.Message);
            }


        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Xác nhận xóa
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa sách này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    con.Open();

                    // Xóa sách
                    string sqlDeleteSach = @"DELETE FROM SACH WHERE MaSach = @MaSach";
                    SqlCommand cmdDeleteSach = new SqlCommand(sqlDeleteSach, con);
                    cmdDeleteSach.Parameters.AddWithValue("@MaSach", txtMaSach.Text); // Mã sách cần xóa
                    cmdDeleteSach.ExecuteNonQuery();

                    con.Close();

                    // Tải lại dữ liệu cho DataGridView
                    QLSach_Load(sender, e);
                    MessageBox.Show("Sách đã được xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sách: " + ex.Message);
            }

        }

        private void btnTimKiemSach_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();  // Lấy từ khóa tìm kiếm từ ô txtTimKiem

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm!");
                return;
            }

            try
            {
                con.Open();

                // Sửa lại truy vấn để tìm kiếm trong các trường liên quan đến sách
                string searchSql = @"SELECT S.*, L.TenTheLoai, T.TrangThai
                            FROM SACH S
                            JOIN THELOAI L ON S.MaTheLoai = L.MaTheLoai
                            JOIN TINHTRANG T ON S.MaTinhTrang = T.MaTinhTrang
                            WHERE S.MaSach LIKE @keyword
                            OR S.TenSach LIKE @keyword
                            OR S.TacGia LIKE @keyword
                            OR S.NhaXuatBan LIKE @keyword
                            OR L.TenTheLoai LIKE @keyword
                            OR T.TrangThai LIKE @keyword";

                // Tạo command để thực hiện truy vấn
                SqlCommand cmd = new SqlCommand(searchSql, con);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                // Thực thi truy vấn và lấy kết quả
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable result = new DataTable();
                adapter.Fill(result);

                // Hiển thị kết quả lên DataGridView
                dgvSach.DataSource = result;

                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Lỗi khi tìm kiếm sách: " + ex.Message);
            }

        }
    }
}
