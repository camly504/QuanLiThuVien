using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hệ_Thống_Quản_Lý_Thư_Viện
{
    public partial class frmQLDocGia : Form
    {
        string maDG = "";
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");

        public frmQLDocGia()
        {
            InitializeComponent();
        }

        private void frmQLDocGia_Load(object sender, EventArgs e)
        {
            try
            {
                // Mở kết nối
                con.Open();

                dgvDocGia.AutoGenerateColumns = false;

                // Hiển thị tất cả độc giả
                string docGiaSql = @"SELECT * FROM DOCGIA";
                SqlDataAdapter docGiaAdapter = new SqlDataAdapter(docGiaSql, con);
                DataTable docGia = new DataTable();
                docGiaAdapter.Fill(docGia);
                dgvDocGia.DataSource = docGia;

                // Xóa các Binding cũ trước khi thêm Binding mới
                txtMaDG.DataBindings.Clear();
                txtHoTen.DataBindings.Clear();
                txtDiaChi.DataBindings.Clear();
                txtSdt.DataBindings.Clear();
                txtEmail.DataBindings.Clear();

                // Gán các Binding cho các TextBox và ComboBox
                txtMaDG.DataBindings.Add("Text", dgvDocGia.DataSource, "MaDocGia", false, DataSourceUpdateMode.Never);
                txtHoTen.DataBindings.Add("Text", dgvDocGia.DataSource, "HoTen", false, DataSourceUpdateMode.Never);
                txtDiaChi.DataBindings.Add("Text", dgvDocGia.DataSource, "DiaChi", false, DataSourceUpdateMode.Never);
                txtSdt.DataBindings.Add("Text", dgvDocGia.DataSource, "SoDienThoai", false, DataSourceUpdateMode.Never);
                txtEmail.DataBindings.Add("Text", dgvDocGia.DataSource, "Email", false, DataSourceUpdateMode.Never);

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
            dgvDocGia.SelectionChanged += dgvDocGia_SelectionChanged;
        }



        private void dgvDocGia_SelectionChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn không
            if (dgvDocGia.SelectedRows.Count > 0)
            {
                // Lấy giá trị của cột "GioiTinh" từ dòng được chọn
                string gioiTinh = dgvDocGia.SelectedRows[0].Cells["GioiTinh"].Value.ToString();

                // Cập nhật radio button dựa trên giá trị giới tính
                if (gioiTinh == "Nam")
                {
                    rdNam.Checked = true;
                    rdNu.Checked = false;
                }
                else if (gioiTinh == "Nữ")
                {
                    rdNam.Checked = false;
                    rdNu.Checked = true;
                }
            }
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra nếu thông tin không hợp lệ (ví dụ: trường trống)
                if (string.IsNullOrWhiteSpace(txtMaDG.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                    string.IsNullOrWhiteSpace(txtDiaChi.Text) || string.IsNullOrWhiteSpace(txtSdt.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin trước khi thêm!");
                    return;
                }

                con.Open();

                // Tạo mã tài khoản duy nhất bằng GUID (Đảm bảo rằng mã không NULL)
                string maTaiKhoan = Guid.NewGuid().ToString("N").Substring(0, 10);

                // Kiểm tra mã tài khoản đã tồn tại chưa
                string checkMaTaiKhoanSql = @"SELECT COUNT(*) FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan";
                SqlCommand cmdCheckMaTaiKhoan = new SqlCommand(checkMaTaiKhoanSql, con);
                cmdCheckMaTaiKhoan.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                int count = Convert.ToInt32(cmdCheckMaTaiKhoan.ExecuteScalar());

                // Nếu mã tài khoản đã tồn tại, tạo lại mã tài khoản
                while (count > 0)
                {
                    maTaiKhoan = Guid.NewGuid().ToString("N").Substring(0, 10);
                    count = Convert.ToInt32(cmdCheckMaTaiKhoan.ExecuteScalar());
                }


                // Thêm độc giả vào bảng DOCGIA
                string sqlInsertDG = @"INSERT INTO DOCGIA (MaDocGia, HoTen, GioiTinh, NamSinh, DiaChi, SoDienThoai, Email) 
                               VALUES (@MaDocGia, @HoTen, @GioiTinh, @NamSinh, @DiaChi, @SoDienThoai, @Email)";
                SqlCommand cmdInsertDG = new SqlCommand(sqlInsertDG, con);
                cmdInsertDG.Parameters.AddWithValue("@MaDocGia", txtMaDG.Text);
                cmdInsertDG.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmdInsertDG.Parameters.AddWithValue("@GioiTinh", rdNam.Checked ? "Nam" : "Nữ"); // Lấy giá trị từ RadioButton
                cmdInsertDG.Parameters.AddWithValue("@NamSinh", dtNamSinh.Value); // Lấy giá trị từ DateTimePicker
                cmdInsertDG.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmdInsertDG.Parameters.AddWithValue("@SoDienThoai", txtSdt.Text);
                cmdInsertDG.Parameters.AddWithValue("@Email", txtEmail.Text);

                cmdInsertDG.ExecuteNonQuery();

                con.Close();

                // Reload lại dữ liệu
                frmQLDocGia_Load(sender, e);
                MessageBox.Show("Thêm độc giả thành công!");
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Lỗi khi thêm độc giả: " + ex.Message);
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                // Cập nhật thông tin độc giả
                string sqlUpdateDG = @"UPDATE DOCGIA 
                                       SET HoTen = @HoTen, GioiTinh = @GioiTinh, NamSinh = @NamSinh, DiaChi = @DiaChi, SoDienThoai = @SoDienThoai, Email = @Email
                                       WHERE MaDocGia = @MaDocGia";
                SqlCommand cmdUpdateDG = new SqlCommand(sqlUpdateDG, con);
                cmdUpdateDG.Parameters.AddWithValue("@MaDocGia", txtMaDG.Text);
                cmdUpdateDG.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmdUpdateDG.Parameters.AddWithValue("@GioiTinh", rdNam.Checked ? "Nam" : "Nữ"); // Lấy giá trị từ RadioButton
                cmdUpdateDG.Parameters.AddWithValue("@NamSinh", dtNamSinh.Value); // Lấy giá trị từ DateTimePicker
                cmdUpdateDG.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmdUpdateDG.Parameters.AddWithValue("@SoDienThoai", txtSdt.Text);
                cmdUpdateDG.Parameters.AddWithValue("@Email", txtEmail.Text);

                cmdUpdateDG.ExecuteNonQuery();

                con.Close();

                // Reload lại dữ liệu
                frmQLDocGia_Load(sender, e);
                MessageBox.Show("Cập nhật thông tin thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Xác nhận xóa
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa độc giả này?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    con.Open();

                    // Xóa độc giả
                    string sqlDeleteDG = @"DELETE FROM DOCGIA WHERE MaDocGia = @MaDocGia";
                    SqlCommand cmdDeleteDG = new SqlCommand(sqlDeleteDG, con);
                    cmdDeleteDG.Parameters.AddWithValue("@MaDocGia", txtMaDG.Text);
                    cmdDeleteDG.ExecuteNonQuery();

                    // Xóa tài khoản
                    string sqlDeleteTK = @"DELETE FROM TaiKhoan WHERE MaTaiKhoan = (SELECT MaTaiKhoan FROM DOCGIA WHERE MaDocGia = @MaDocGia)";
                    SqlCommand cmdDeleteTK = new SqlCommand(sqlDeleteTK, con);
                    cmdDeleteTK.Parameters.AddWithValue("@MaDocGia", txtMaDG.Text);
                    cmdDeleteTK.ExecuteNonQuery();

                    con.Close();

                    frmQLDocGia_Load(sender, e);
                    MessageBox.Show("Độc giả đã được xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa độc giả: " + ex.Message);
            }
        }

        private void btnTimKiemDG_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy giá trị văn bản từ txtTim và loại bỏ khoảng trắng thừa
                string searchKeyword = txtTimKiem.Text.Trim();

                // Kiểm tra nếu từ khóa tìm kiếm không rỗng
                if (!string.IsNullOrEmpty(searchKeyword))
                {
                    con.Open();

                    // Tạo câu truy vấn SQL để tìm kiếm độc giả theo các tiêu chí
                    string query = @"
            SELECT * 
            FROM DOCGIA
            WHERE (MaDocGia COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Search)
                OR (HoTen COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Search)
                OR (DiaChi COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Search)
                OR (SoDienThoai COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Search)
                OR (Email COLLATE SQL_Latin1_General_CP1_CI_AI LIKE @Search)";

                    // Thực thi truy vấn tìm kiếm
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Search", "%" + searchKeyword + "%");

                        // Dùng SqlDataAdapter để lấy dữ liệu vào DataTable
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable data = new DataTable();
                        adapter.Fill(data);

                        // Hiển thị kết quả vào DataGridView
                        dgvDocGia.DataSource = data;

                        // Xóa các Binding trước khi thêm Binding mới
                        txtMaDG.DataBindings.Clear();
                        txtHoTen.DataBindings.Clear();
                        txtDiaChi.DataBindings.Clear();
                        txtSdt.DataBindings.Clear();
                        txtEmail.DataBindings.Clear();

                        // Gán Binding cho các TextBox và ComboBox
                        txtMaDG.DataBindings.Add("Text", dgvDocGia.DataSource, "MaDocGia", false, DataSourceUpdateMode.Never);
                        txtHoTen.DataBindings.Add("Text", dgvDocGia.DataSource, "HoTen", false, DataSourceUpdateMode.Never);
                        txtDiaChi.DataBindings.Add("Text", dgvDocGia.DataSource, "DiaChi", false, DataSourceUpdateMode.Never);
                        txtSdt.DataBindings.Add("Text", dgvDocGia.DataSource, "SoDienThoai", false, DataSourceUpdateMode.Never);
                        txtEmail.DataBindings.Add("Text", dgvDocGia.DataSource, "Email", false, DataSourceUpdateMode.Never);
                    }

                    con.Close();
                }
                else
                {
                    // Nếu không có từ khóa tìm kiếm, tải lại danh sách độc giả
                    frmQLDocGia_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            txtMaDG.Clear();
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSdt.Clear();
            txtEmail.Clear();
        }
    }
}
