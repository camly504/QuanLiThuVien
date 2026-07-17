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
    public partial class frmGiaoDienThuThu : Form
    {
        public frmGiaoDienThuThu()
        {
            InitializeComponent();
        }
        private Form currentfrmGiaoDien;
        private void OpenfrmGiaoDienThuThu(Form giaoDien)
        {
            if (currentfrmGiaoDien != null)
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

        private void btnQLDocGia_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmQLDocGia());
        }



        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnQLPhieuMuon_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmQLPhieuMuon());
        }


        private void btnQLPhieuTra_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmQLPhieuTra());
        }


        private void btnTKDangMuon_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmThongKeDangMuon());
        }

        private void btnTKDaTra_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmThongKeDaTra());
        }

        private void mnuChucNangThongKeDangMuon_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmThongKeDangMuon());
        }

        private void mnuChucNangThongKeDaTra_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmThongKeDaTra());
        }

        private void mnuChucNangQLDocGia_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmQLDocGia());
        }

        private void mnuChucNangQLPhieuMuon_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmQLPhieuMuon());

        }

        private void mnuChucNangQLPhieuTra_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new frmQLPhieuTra());

        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnQLSach_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new QLSach());
        }

        private void mnuChucNangQLSach_Click(object sender, EventArgs e)
        {
            OpenfrmGiaoDienThuThu(new QLSach());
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
