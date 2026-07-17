using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hệ_Thống_Quản_Lý_Thư_Viện
{
    public partial class frmGiaoDienDocGia : Form
    {
        public frmGiaoDienDocGia()
        {
            InitializeComponent();
        }
        private Form currentfrmGiaoDien;
        private void OpenfrmGiaoDienDocGia(Form giaoDien)
        {
            if(currentfrmGiaoDien != null)
            {
                currentfrmGiaoDien.Close();
            }
            currentfrmGiaoDien = giaoDien;
            giaoDien.TopLevel = false;
            giaoDien.FormBorderStyle = FormBorderStyle.None;
            giaoDien.Dock = DockStyle.Fill;
            panel2.Controls.Add(giaoDien);
            panel2.Tag = giaoDien;
            giaoDien.BringToFront();
            giaoDien.Show();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmTimKiem());
        }

        private void btnHoSo_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmHoSo());
        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmDoiMatKhau());
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSachDangMuon_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmSachDangMuon());
        }

        private void btnLichSuMuon_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmLichSuMuon());
        }

        private void mnuChucNangTimKiem_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmTimKiem());
        }

        private void mnuChucNangDoiMK_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmDoiMatKhau());
        }

        private void mnuChucNangHoSo_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmHoSo());
        }

        private void mnuChucNangSachDangMuon_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmSachDangMuon());
        }

        private void mnuChucNangLSMuon_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienDocGia(new frmLichSuMuon());
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmDangNhap frmDangNhap = new frmDangNhap();
            frmDangNhap.ShowDialog();
            this.Close();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmDangNhap frmDangNhap = new frmDangNhap();
            frmDangNhap.ShowDialog();
            this.Close();
        }
    }
}
