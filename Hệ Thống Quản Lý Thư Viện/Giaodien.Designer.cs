namespace Hệ_Thống_Quản_Lý_Thư_Viện
{
    partial class frmGiaoDienDocGia
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGiaoDienDocGia));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChucNangTimKiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChucNangDoiMK = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChucNangHoSo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChucNangSachDangMuon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChucNangLSMuon = new System.Windows.Forms.ToolStripMenuItem();
            this.đăngXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnLichSuMuon = new System.Windows.Forms.Button();
            this.btnSachDangMuon = new System.Windows.Forms.Button();
            this.btnDoiMK = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnHoSo = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.mnuThoat});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1107, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuChucNangTimKiem,
            this.mnuChucNangDoiMK,
            this.mnuChucNangHoSo,
            this.mnuChucNangSachDangMuon,
            this.mnuChucNangLSMuon,
            this.đăngXuấtToolStripMenuItem});
            this.toolStripMenuItem2.Image = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources._1486564398_menu2_81519;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(113, 24);
            this.toolStripMenuItem2.Text = "Chức năng";
            // 
            // mnuChucNangTimKiem
            // 
            this.mnuChucNangTimKiem.Image = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.web_magnifier_look_magnifying_seo_glass_find_search_icon_262503;
            this.mnuChucNangTimKiem.Name = "mnuChucNangTimKiem";
            this.mnuChucNangTimKiem.Size = new System.Drawing.Size(204, 26);
            this.mnuChucNangTimKiem.Text = "Tìm kiếm";
            this.mnuChucNangTimKiem.Click += new System.EventHandler(this.mnuChucNangTimKiem_Click);
            // 
            // mnuChucNangDoiMK
            // 
            this.mnuChucNangDoiMK.Image = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.internet_lock_locked_padlock_password_secure_security_icon_127078;
            this.mnuChucNangDoiMK.Name = "mnuChucNangDoiMK";
            this.mnuChucNangDoiMK.Size = new System.Drawing.Size(204, 26);
            this.mnuChucNangDoiMK.Text = "Đổi mật khẩu";
            this.mnuChucNangDoiMK.Click += new System.EventHandler(this.mnuChucNangDoiMK_Click);
            // 
            // mnuChucNangHoSo
            // 
            this.mnuChucNangHoSo.Image = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.id_card_person_identity_business_icon_175918;
            this.mnuChucNangHoSo.Name = "mnuChucNangHoSo";
            this.mnuChucNangHoSo.Size = new System.Drawing.Size(204, 26);
            this.mnuChucNangHoSo.Text = "Hồ sơ";
            this.mnuChucNangHoSo.Click += new System.EventHandler(this.mnuChucNangHoSo_Click);
            // 
            // mnuChucNangSachDangMuon
            // 
            this.mnuChucNangSachDangMuon.Image = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.book_8_icon_icons_com_49252;
            this.mnuChucNangSachDangMuon.Name = "mnuChucNangSachDangMuon";
            this.mnuChucNangSachDangMuon.Size = new System.Drawing.Size(204, 26);
            this.mnuChucNangSachDangMuon.Text = "Sách đang mượn";
            this.mnuChucNangSachDangMuon.Click += new System.EventHandler(this.mnuChucNangSachDangMuon_Click);
            // 
            // mnuChucNangLSMuon
            // 
            this.mnuChucNangLSMuon.Image = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.stack_books_magnifier_icon_icons_com_49236;
            this.mnuChucNangLSMuon.Name = "mnuChucNangLSMuon";
            this.mnuChucNangLSMuon.Size = new System.Drawing.Size(204, 26);
            this.mnuChucNangLSMuon.Text = "Lịch sử mượn";
            this.mnuChucNangLSMuon.Click += new System.EventHandler(this.mnuChucNangLSMuon_Click);
            // 
            // đăngXuấtToolStripMenuItem
            // 
            this.đăngXuấtToolStripMenuItem.Image = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.user_account_off_door_arrow_leave_ui_exit_logout_icon_210826;
            this.đăngXuấtToolStripMenuItem.Name = "đăngXuấtToolStripMenuItem";
            this.đăngXuấtToolStripMenuItem.Size = new System.Drawing.Size(204, 26);
            this.đăngXuấtToolStripMenuItem.Text = "Đăng xuất";
            this.đăngXuấtToolStripMenuItem.Click += new System.EventHandler(this.đăngXuấtToolStripMenuItem_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Image = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.user_account_off_door_arrow_leave_ui_exit_logout_icon_210826;
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(81, 24);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.tải_xuống_2;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(184, 28);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(923, 615);
            this.panel2.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::Hệ_Thống_Quản_Lý_Thư_Viện.Properties.Resources.tải_xuống1;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 28);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(184, 615);
            this.panel1.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.btnDangXuat);
            this.groupBox1.Controls.Add(this.btnThoat);
            this.groupBox1.Controls.Add(this.btnLichSuMuon);
            this.groupBox1.Controls.Add(this.btnSachDangMuon);
            this.groupBox1.Controls.Add(this.btnDoiMK);
            this.groupBox1.Controls.Add(this.btnTimKiem);
            this.groupBox1.Controls.Add(this.btnHoSo);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(184, 615);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chức năng";
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDangXuat.ForeColor = System.Drawing.Color.Black;
            this.btnDangXuat.Location = new System.Drawing.Point(3, 516);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(178, 48);
            this.btnDangXuat.TabIndex = 4;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnThoat.ForeColor = System.Drawing.Color.Black;
            this.btnThoat.Location = new System.Drawing.Point(3, 564);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(178, 48);
            this.btnThoat.TabIndex = 1;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnLichSuMuon
            // 
            this.btnLichSuMuon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLichSuMuon.ForeColor = System.Drawing.Color.Black;
            this.btnLichSuMuon.Location = new System.Drawing.Point(3, 212);
            this.btnLichSuMuon.Name = "btnLichSuMuon";
            this.btnLichSuMuon.Size = new System.Drawing.Size(178, 48);
            this.btnLichSuMuon.TabIndex = 1;
            this.btnLichSuMuon.Text = "Lịch Sử Mượn";
            this.btnLichSuMuon.UseVisualStyleBackColor = true;
            this.btnLichSuMuon.Click += new System.EventHandler(this.btnLichSuMuon_Click);
            // 
            // btnSachDangMuon
            // 
            this.btnSachDangMuon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSachDangMuon.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSachDangMuon.ForeColor = System.Drawing.Color.Black;
            this.btnSachDangMuon.Location = new System.Drawing.Point(3, 164);
            this.btnSachDangMuon.Name = "btnSachDangMuon";
            this.btnSachDangMuon.Size = new System.Drawing.Size(178, 48);
            this.btnSachDangMuon.TabIndex = 1;
            this.btnSachDangMuon.Text = "Sách Đang Mượn";
            this.btnSachDangMuon.UseVisualStyleBackColor = true;
            this.btnSachDangMuon.Click += new System.EventHandler(this.btnSachDangMuon_Click);
            // 
            // btnDoiMK
            // 
            this.btnDoiMK.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDoiMK.ForeColor = System.Drawing.Color.Black;
            this.btnDoiMK.Location = new System.Drawing.Point(3, 116);
            this.btnDoiMK.Name = "btnDoiMK";
            this.btnDoiMK.Size = new System.Drawing.Size(178, 48);
            this.btnDoiMK.TabIndex = 1;
            this.btnDoiMK.Text = "Đổi Mật Khẩu";
            this.btnDoiMK.UseVisualStyleBackColor = true;
            this.btnDoiMK.Click += new System.EventHandler(this.btnDoiMK_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTimKiem.ForeColor = System.Drawing.Color.Black;
            this.btnTimKiem.Location = new System.Drawing.Point(3, 68);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(178, 48);
            this.btnTimKiem.TabIndex = 1;
            this.btnTimKiem.Text = "Tìm Kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnHoSo
            // 
            this.btnHoSo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHoSo.ForeColor = System.Drawing.Color.Black;
            this.btnHoSo.Location = new System.Drawing.Point(3, 23);
            this.btnHoSo.Name = "btnHoSo";
            this.btnHoSo.Size = new System.Drawing.Size(178, 45);
            this.btnHoSo.TabIndex = 0;
            this.btnHoSo.Text = "Hồ Sơ";
            this.btnHoSo.UseVisualStyleBackColor = true;
            this.btnHoSo.Click += new System.EventHandler(this.btnHoSo_Click);
            // 
            // frmGiaoDienDocGia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 643);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmGiaoDienDocGia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phần mềm quản lý thư viện";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnLichSuMuon;
        private System.Windows.Forms.Button btnSachDangMuon;
        private System.Windows.Forms.Button btnDoiMK;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHoSo;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNangTimKiem;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNangDoiMK;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNangHoSo;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNangSachDangMuon;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNangLSMuon;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.ToolStripMenuItem đăngXuấtToolStripMenuItem;
    }
}