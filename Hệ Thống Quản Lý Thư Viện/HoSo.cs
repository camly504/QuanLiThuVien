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
    public partial class frmHoSo : Form
    {
        string maHS = "";
        SqlConnection con = new SqlConnection(@"Server=LAPTOP-ULVS2U8R\SQLEXPRESS;Database=QLTV;Integrated Security=True");
        public frmHoSo()
        {
            InitializeComponent();
        }

        private void frmHoSo_Load(object sender, EventArgs e)
        {
            try
            {
                // Lấy MaDocGia từ UserSession thay vì khai báo thủ công
                string maDocGia = UserSession.MaDocGia; // Lấy MaDocGia của người dùng đăng nhập

                // Kiểm tra nếu MaDocGia chưa được gán (trường hợp lỗi trong quá trình đăng nhập)
                if (string.IsNullOrEmpty(maDocGia))
                {
                    MessageBox.Show("Không có mã độc giả, vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Mở kết nối
                con.Open();

                dgvHoSo.AutoGenerateColumns = false;

                // Lấy thông tin chỉ của độc giả hiện tại
                string hoSoSql = @"SELECT * FROM DOCGIA WHERE MaDocGia = @MaDocGia";
                SqlDataAdapter hoSoAdapter = new SqlDataAdapter(hoSoSql, con);
                hoSoAdapter.SelectCommand.Parameters.AddWithValue("@MaDocGia", maDocGia);
                DataTable hoSo = new DataTable();
                hoSoAdapter.Fill(hoSo);
                dgvHoSo.DataSource = hoSo;

                // Xóa các Binding cũ trước khi thêm Binding mới
                txtMaDG.DataBindings.Clear();
                txtHoTen.DataBindings.Clear();
                txtDiaChi.DataBindings.Clear();
                txtSdt.DataBindings.Clear();
                txtEmail.DataBindings.Clear();

                // Gán các Binding cho các TextBox và ComboBox
                txtMaDG.DataBindings.Add("Text", dgvHoSo.DataSource, "MaDocGia", false, DataSourceUpdateMode.Never);
                txtHoTen.DataBindings.Add("Text", dgvHoSo.DataSource, "HoTen", false, DataSourceUpdateMode.Never);
                txtDiaChi.DataBindings.Add("Text", dgvHoSo.DataSource, "DiaChi", false, DataSourceUpdateMode.Never);
                txtSdt.DataBindings.Add("Text", dgvHoSo.DataSource, "SoDienThoai", false, DataSourceUpdateMode.Never);
                txtEmail.DataBindings.Add("Text", dgvHoSo.DataSource, "Email", false, DataSourceUpdateMode.Never);

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }
        private void dgvDocGia_SelectionChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào được chọn không
            if (dgvHoSo.SelectedRows.Count > 0)
            {
                // Lấy giá trị của cột "GioiTinh" từ dòng được chọn
                string gioiTinh = dgvHoSo.SelectedRows[0].Cells["GioiTinh"].Value.ToString();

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

        private void btnThayDoi_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                // Cập nhật thông tin độc giả chỉ cho người dùng hiện tại
                string sqlUpdateDG = @"UPDATE DOCGIA 
                               SET HoTen = @HoTen, GioiTinh = @GioiTinh, NamSinh = @NamSinh, DiaChi = @DiaChi, SoDienThoai = @SoDienThoai, Email = @Email
                               WHERE MaDocGia = @MaDocGia";
                SqlCommand cmdUpdateDG = new SqlCommand(sqlUpdateDG, con);

                // Thay vì txtMaDG.Text, sử dụng UserSession.MaDocGia
                cmdUpdateDG.Parameters.AddWithValue("@MaDocGia", UserSession.MaDocGia);
                cmdUpdateDG.Parameters.AddWithValue("@HoTen", txtHoTen.Text);
                cmdUpdateDG.Parameters.AddWithValue("@GioiTinh", rdNam.Checked ? "Nam" : "Nữ"); // Lấy giá trị từ RadioButton
                cmdUpdateDG.Parameters.AddWithValue("@NamSinh", dtNamSinh.Value); // Lấy giá trị từ DateTimePicker
                cmdUpdateDG.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmdUpdateDG.Parameters.AddWithValue("@SoDienThoai", txtSdt.Text);
                cmdUpdateDG.Parameters.AddWithValue("@Email", txtEmail.Text);

                cmdUpdateDG.ExecuteNonQuery();

                con.Close();

                // Reload lại dữ liệu
                frmHoSo_Load(sender, e);
                MessageBox.Show("Cập nhật thông tin thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
        }
    }
}
