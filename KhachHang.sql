CREATE DATABASE QL_NHASACH
GO

use QL_NHASACH


create table NhaSanXuat
(
	MaNSX  nvarchar(10) primary key,
	TenNSX nvarchar(10),
)
create table Loai
(
	MaLoai nvarchar(20) primary key,
	TenLoai nvarchar(50),
)
create table SanPham
(
	MaSP nvarchar(10) primary key,
	TenSP nvarchar(30),
	MaLoai nvarchar(20) foreign key references Loai(MaLoai),
	MaNSX nvarchar(10) foreign key references NhaSanXuat(MaNSX),
	Gia int,
	GhiChu nvarchar(50),
	Hinh nvarchar(20),
)

create table ChiTiet
(
	MaHD nvarchar(10) primary key,
	MaSP nvarchar(10) foreign key references SanPham(MaSP),
	SoLuong int,
)

create table KhachHang
(
	MaKhachHang nvarchar(20) primary key,
	TenKhachHang nvarchar(20),
	SDT float,
	MatKhau nvarchar(20),
)
create table HoaDon
(
	MaHoaDon nvarchar(20) primary key,
	NgayTao datetime,
	MaKhachHang nvarchar(20) foreign key references KhachHang(MaKhachHang),
)

ALTER TABLE NhaSanXuat
alter COLUMN TenNSX nvarchar(50)
-- Nhà sản xuất
INSERT INTO NhaSanXuat VALUES ('NSX01', N'NXB Kim Đồng')
INSERT INTO NhaSanXuat VALUES ('NSX02', N'NXB Giáo Dục')
INSERT INTO NhaSanXuat VALUES ('NSX03', N'NXB Trẻ')

-- Loại sách
INSERT INTO Loai VALUES ('L01', N'Truyện thiếu nhi')
INSERT INTO Loai VALUES ('L02', N'Sách giáo khoa')
INSERT INTO Loai VALUES ('L03', N'Tiểu thuyết')

-- Sản phẩm (Sách)
INSERT INTO SanPham VALUES ('SP01', N'Doraemon tập 1', 'L01', 'NSX01', 20000, N'Truyện tranh Nhật Bản', 'doraemon1.jpg')
INSERT INTO SanPham VALUES ('SP02', N'Tiếng Việt lớp 1', 'L02', 'NSX02', 15000, N'SGK Tiếng Việt', 'tv1.jpg')
INSERT INTO SanPham VALUES ('SP03', N'Cho tôi xin một vé đi tuổi thơ', 'L03', 'NSX03', 50000, N'Tác giả Nguyễn Nhật Ánh', 've_tuoi_tho.jpg')

-- Khách hàng
INSERT INTO KhachHang VALUES ('KH01', N'Nguyễn Văn A', '0912345678', '123456')
INSERT INTO KhachHang VALUES ('KH02', N'Trần Thị B', '0987654321', 'abcdef')

-- Hóa đơn
INSERT INTO HoaDon VALUES ('HD01', GETDATE(), 'KH01')
INSERT INTO HoaDon VALUES ('HD02', GETDATE(), 'KH02')

-- Chi tiết hóa đơn
INSERT INTO ChiTiet VALUES ('HD01', 'SP01', 2)
INSERT INTO ChiTiet VALUES ('HD01', 'SP02', 1)
INSERT INTO ChiTiet VALUES ('HD02', 'SP03', 1)