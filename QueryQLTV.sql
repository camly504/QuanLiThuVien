-- Drop database nếu tồn tại
--DROP DATABASE QLTV

-- Tạo database
CREATE DATABASE QuanLiTV;
GO
USE QuanLiTV
GO

-- Tạo bảng DOCGIA
CREATE TABLE DOCGIA
(
	MaDocGia NVARCHAR(10) PRIMARY KEY,
	TenDangNhap NVARCHAR(30),
	HoTen NVARCHAR(30),
	GioiTinh NVARCHAR(5),
	NamSinh DATETIME,
	DiaChi NVARCHAR(100),
	SoDienThoai Char(10),
	MaTaiKhoan NVARCHAR(10),
)

-- Tạo bảng SACH
CREATE TABLE SACH
(
	MaSach NVARCHAR(10) PRIMARY KEY,
	TenSach NVARCHAR(50),
	TacGia NVARCHAR(30),
	NhaXuatBan NVARCHAR(50),
	SoLuong INT,
	MaTheLoai NVARCHAR(50),
	MaTinhTrang NVARCHAR(50)
)

-- Tạo bảng PHIEUMUON
CREATE TABLE PHIEUMUON
(
	MaPhieu NVARCHAR(10) PRIMARY KEY,
	MaDocGia NVARCHAR(10),
	MaSach NVARCHAR(10),
	NgayMuon DATETIME,
	NgayPhaiTra DATETIME
)

-- Tạo bảng PHIEUTRA
CREATE TABLE PHIEUTRA
(
	MaPhieu NVARCHAR(10) PRIMARY KEY,
	MaDocGia NVARCHAR(10),
	MaSach NVARCHAR(10),
	NgayTra DATETIME
)

-- Tạo bảng TaiKhoan
CREATE TABLE TaiKhoan
(
	MaTaiKhoan NVARCHAR(10) PRIMARY KEY,
	TenDangNhap NVARCHAR(50),
	MatKhau NVARCHAR(30),
	Email NVARCHAR(50)
)

-- Tạo bảng THELOAI
CREATE TABLE THELOAI
(
	MaTheLoai NVARCHAR(50) PRIMARY KEY,
	TenTheLoai NVARCHAR(50)
)

-- Tạo bảng TINHTRANG
CREATE TABLE TINHTRANG
(
	MaTinhTrang NVARCHAR(50) PRIMARY KEY,
	TrangThai NVARCHAR(50)
)

-- Ràng buộc khóa ngoại giữa DOCGIA và TaiKhoan
ALTER TABLE DOCGIA ADD CONSTRAINT FK_DOCGIA_TAIKHOAN FOREIGN KEY (MaTaiKhoan) REFERENCES TaiKhoan(MaTaiKhoan);

-- Ràng buộc khóa ngoại giữa PHIEUMUON và các bảng khác
ALTER TABLE PHIEUMUON ADD
	CONSTRAINT FK_PHIEUMUON_DOCGIA FOREIGN KEY (MaDocGia) REFERENCES DOCGIA(MaDocGia),
	CONSTRAINT FK_PHIEUMUON_SACH FOREIGN KEY (MaSach) REFERENCES SACH(MaSach);

-- Ràng buộc khóa ngoại giữa PHIEUTRA và các bảng khác
ALTER TABLE PHIEUTRA ADD
	CONSTRAINT FK_PHIEUTRA_DOCGIA FOREIGN KEY (MaDocGia) REFERENCES DOCGIA(MaDocGia),
	CONSTRAINT FK_PHIEUTRA_SACH FOREIGN KEY (MaSach) REFERENCES SACH(MaSach);

-- Ràng buộc khóa ngoại giữa SACH và THELOAI, TINHTRANG
ALTER TABLE SACH ADD
	CONSTRAINT FK_SACH_THELOAI FOREIGN KEY (MaTheLoai) REFERENCES THELOAI(MaTheLoai),
	CONSTRAINT FK_SACH_TINHTRANG FOREIGN KEY (MaTinhTrang) REFERENCES TINHTRANG(MaTinhTrang);

-- Thêm dữ liệu vào bảng TaiKhoan
INSERT INTO TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, Email)
VALUES 
('TK01', 'user1', 'password1', 'user1@example.com'),
('TK02', 'user2', 'password2', 'user2@example.com'),
('TK03', 'user3', 'password3', 'user3@example.com'),
('TK04', 'user4', 'password4', 'user4@example.com');

-- Thêm dữ liệu vào bảng THELOAI
INSERT INTO THELOAI (MaTheLoai, TenTheLoai)
VALUES 
('TL01', N'Tiểu thuyết'),
('TL02', N'Khoa học'),
('TL03', N'Lịch sử'),
('TL04', N'Văn học');

-- Thêm dữ liệu vào bảng TINHTRANG
INSERT INTO TINHTRANG (MaTinhTrang, TrangThai)
VALUES 
('TT01', N'Còn mới'),
('TT02', N'Hư hỏng nhẹ'),
('TT03', N'Hư hỏng nặng'),
('TT04', N'Đã thanh lý');



-- Thêm dữ liệu vào bảng DOCGIA
INSERT INTO DOCGIA (MaDocGia, TenDangNhap, HoTen, GioiTinh, NamSinh, DiaChi, SoDienThoai, MaTaiKhoan)
VALUES 
('DG01', 'user1', N'Nguyễn Văn A', 'Nam', '1995-01-01', N'Hà Nội', '0912345678', 'TK01'),
('DG02', 'user2', N'Trần Thị B', N'Nữ', '1998-05-15', N'TP.HCM', '0987654321', 'TK02'),
('DG03', 'user3', N'Lê Văn C', 'Nam', '2000-08-20', N'Đà Nẵng', '0978123456', 'TK03'),
('DG04', 'user4', N'Phạm Thị D', N'Nữ', '1997-12-10', N'Cần Thơ', '0902345678', 'TK04');

-- Thêm dữ liệu vào bảng SACH
INSERT INTO SACH (MaSach, TenSach, TacGia, NhaXuatBan, SoLuong, MaTheLoai, MaTinhTrang)
VALUES 
('S01', N'Lập trình C++', N'Nguyễn Văn Khoa', N'NXB Giáo dục', 10, 'TL02', 'TT01'),
('S02', N'Lịch sử Việt Nam', N'Phạm Ngọc Anh', N'NXB Trẻ', 5, 'TL03', 'TT02'),
('S03', N'Văn học Trung Quốc', N'Trần Văn Đạt', N'NXB Văn học', 8, 'TL04', 'TT01'),
('S04', N'Công nghệ AI', N'Nguyễn Thanh Sơn', N'NXB Khoa học', 12, 'TL02', 'TT03');

-- Thêm dữ liệu vào bảng PHIEUMUON
INSERT INTO PHIEUMUON (MaPhieu, MaDocGia, MaSach, NgayMuon, NgayPhaiTra)
VALUES 
('PM01', 'DG01', 'S01', '2024-12-01', '2024-12-15'),
('PM02', 'DG02', 'S02', '2024-12-02', '2024-12-16'),
('PM03', 'DG03', 'S03', '2024-12-03', '2024-12-17'),
('PM04', 'DG04', 'S04', '2024-12-04', '2024-12-18');

-- Thêm dữ liệu vào bảng PHIEUTRA
INSERT INTO PHIEUTRA (MaPhieu, MaDocGia, MaSach, NgayTra)
VALUES 
('PT01', 'DG01', 'S01', '2024-12-10'),
('PT02', 'DG02', 'S02', '2024-12-11'),
('PT03', 'DG03', 'S03', '2024-12-12'),
('PT04', 'DG04', 'S04', '2024-12-13');

-- Hiển thị toàn bộ dữ liệu từ tất cả các bảng
SELECT * FROM TaiKhoan;
SELECT * FROM DOCGIA;
SELECT * FROM SACH;
SELECT * FROM PHIEUMUON;
SELECT * FROM PHIEUTRA;
SELECT * FROM THELOAI;
SELECT * FROM TINHTRANG;




