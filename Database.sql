create database QuanLyNhanKhau
go 
use QuanLyNhanKhau

CREATE TABLE tblPhuong (
    MaPhuong NVARCHAR(10) PRIMARY KEY,
    TenPhuong NVARCHAR(100) NOT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),
    TrangThai BIT DEFAULT 1
);

CREATE TABLE tblToDanPho (
    MaToDanPho NVARCHAR(10) PRIMARY KEY,
    TenToDanPho NVARCHAR(100) NOT NULL,
    MaPhuong NVARCHAR(10) NOT NULL,
    ToTruong NVARCHAR(100),
    SoDienThoai NVARCHAR(15),
    NgayTao DATETIME DEFAULT GETDATE(),
    TrangThai BIT DEFAULT 1,
    FOREIGN KEY (MaPhuong) REFERENCES tblPhuong(MaPhuong)
);

CREATE TABLE tblHoKhau (
    MaHoKhau NVARCHAR(15) PRIMARY KEY,
    SoHoKhau NVARCHAR(20) NOT NULL UNIQUE,
    MaToDanPho NVARCHAR(10) NOT NULL,
    DiaChiThuongTru NVARCHAR(300) NOT NULL,
    ChuHo NVARCHAR(15), -- Mã nhân khẩu của chủ hộ
    NgayLapHoKhau DATE NOT NULL,
    NgayChuyenDen DATE,
    NgayChuyenDi DATE,
    LyDoChuyenDen NVARCHAR(200),
    LyDoChuyenDi NVARCHAR(200),
    TrangThai BIT DEFAULT 1,
    NgayTao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaToDanPho) REFERENCES tblToDanPho(MaToDanPho)
);

CREATE TABLE tblNhanKhau (
    MaNhanKhau NVARCHAR(15) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    NoiSinh NVARCHAR(200),
    DanToc NVARCHAR(50),
    QuocTich NVARCHAR(50) DEFAULT N'Việt Nam',
    
    -- Giấy tờ tùy thân
    CMND NVARCHAR(20),
    NgayCapCMND DATE,
    NgheNghiep NVARCHAR(100),
    MaHoKhau NVARCHAR(15) NOT NULL,
    QuanHeVoiChuHo NVARCHAR(50) NOT NULL,
    TinhTrangCuTru NVARCHAR(20) DEFAULT N'Thường trú',
    SoDienThoai NVARCHAR(15),
    TrangThai BIT DEFAULT 1,
    NgayTao DATETIME DEFAULT GETDATE(),
    NguoiTao NVARCHAR(50),
    
    FOREIGN KEY (MaHoKhau) REFERENCES tblHoKhau(MaHoKhau)
);

ALTER TABLE tblHoKhau 
ADD FOREIGN KEY (ChuHo) REFERENCES tblNhanKhau(MaNhanKhau);

CREATE TABLE tblLichSuThayDoi (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanKhau NVARCHAR(15) NOT NULL,
    LoaiThayDoi NVARCHAR(50) NOT NULL,
    NoiDungThayDoi NVARCHAR(MAX),
    NgayThayDoi DATETIME DEFAULT GETDATE(),
    NguoiThayDoi NVARCHAR(50) NOT NULL,
    FOREIGN KEY (MaNhanKhau) REFERENCES tblNhanKhau(MaNhanKhau)
);

CREATE TABLE tblNhomQuyen (
    MaNhomQuyen NVARCHAR(10) PRIMARY KEY,
    TenNhomQuyen NVARCHAR(100) NOT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),
    TrangThai BIT DEFAULT 1
);

CREATE TABLE tblNguoiDung (
    MaNguoiDung NVARCHAR(20) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(100),
    MaPhuong NVARCHAR(10),
    MaToDanPho NVARCHAR(10),
    SoDienThoai NVARCHAR(15),
    MaNhomQuyen NVARCHAR(10) NOT NULL,
    TrangThai BIT DEFAULT 1,
    NgayTao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaNhomQuyen) REFERENCES tblNhomQuyen(MaNhomQuyen),
    FOREIGN KEY (MaPhuong) REFERENCES tblPhuong(MaPhuong),
    FOREIGN KEY (MaToDanPho) REFERENCES tblToDanPho(MaToDanPho)
);

CREATE TABLE tblChucNang (
    MaChucNang NVARCHAR(20) PRIMARY KEY,
    TenChucNang NVARCHAR(100) NOT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),
    TrangThai BIT DEFAULT 1
);

CREATE TABLE tblPhanQuyen (
    MaNhomQuyen NVARCHAR(10),
    MaChucNang NVARCHAR(20),
    Xem BIT DEFAULT 0,
    Them BIT DEFAULT 0,
    Sua BIT DEFAULT 0,
    Xoa BIT DEFAULT 0,
    InBaoCao BIT DEFAULT 0,
    PRIMARY KEY (MaNhomQuyen, MaChucNang),
    FOREIGN KEY (MaNhomQuyen) REFERENCES tblNhomQuyen(MaNhomQuyen),
    FOREIGN KEY (MaChucNang) REFERENCES tblChucNang(MaChucNang)
);

CREATE TABLE tblNhatKyHeThong (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung NVARCHAR(20) NOT NULL,
    HanhDong NVARCHAR(100) NOT NULL,
    ChucNang NVARCHAR(100) NOT NULL,
    DoiTuong NVARCHAR(100),
    MaDoiTuong NVARCHAR(50),
    ThoiGian DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaNguoiDung) REFERENCES tblNguoiDung(MaNguoiDung)
);


INSERT INTO tblPhuong (MaPhuong, TenPhuong) VALUES
(N'P001', N'Phường 1'),
(N'P002', N'Phường 2'),
(N'P003', N'Phường 3');


INSERT INTO tblToDanPho (MaToDanPho, TenToDanPho, MaPhuong, ToTruong) VALUES
(N'TDP001', N'Tổ 1', N'P001', N'Nguyễn Văn Anh'),
(N'TDP002', N'Tổ 2', N'P001', N'Trần Thị Bình'),
(N'TDP003', N'Tổ 1', N'P002', N'Lê Văn Cao');

INSERT INTO tblNhomQuyen (MaNhomQuyen, TenNhomQuyen) VALUES
(N'ADMIN', N'Quản trị viên'),
(N'CAQUAN', N'Công an quận'),
(N'CSKV', N'Cán bộ CSKV'),
(N'TOTRUONG', N'Tổ trưởng');

INSERT INTO tblChucNang (MaChucNang, TenChucNang) VALUES
(N'QL_NHANKHAU', N'Quản lý nhân khẩu'),
(N'QL_HOKHAU', N'Quản lý hộ khẩu'),
(N'QL_DIABANHANH', N'Quản lý địa bàn hành chính'),
(N'TIM_KIEM', N'Tìm kiếm tra cứu'),
(N'BAO_CAO', N'Báo cáo thống kê'),
(N'QL_NGUOIDUNG', N'Quản lý người dùng'),
(N'PHAN_QUYEN', N'Phân quyền hệ thống');

INSERT INTO tblPhanQuyen (MaNhomQuyen, MaChucNang, Xem, Them, Sua, Xoa, InBaoCao) VALUES
(N'ADMIN', N'QL_NHANKHAU', 1, 1, 1, 1, 1),
(N'ADMIN', N'QL_HOKHAU', 1, 1, 1, 1, 1),
(N'ADMIN', N'QL_DIABANHANH', 1, 1, 1, 1, 1),
(N'ADMIN', N'TIM_KIEM', 1, 0, 0, 0, 1),
(N'ADMIN', N'BAO_CAO', 1, 0, 0, 0, 1),
(N'ADMIN', N'QL_NGUOIDUNG', 1, 1, 1, 1, 0),
(N'ADMIN', N'PHAN_QUYEN', 1, 1, 1, 1, 0);

INSERT INTO tblNguoiDung (MaNguoiDung, TenDangNhap, MatKhau, HoTen, ChucVu, MaNhomQuyen) VALUES
(N'USER001', N'admin', N'admin123', N'Quản trị hệ thống', N'Quản trị viên', N'ADMIN');
select * from tblNguoiDung

INSERT INTO tblHoKhau
(MaHoKhau, SoHoKhau, MaToDanPho, DiaChiThuongTru, ChuHo, NgayLapHoKhau, NgayChuyenDen, NgayChuyenDi, LyDoChuyenDen, LyDoChuyenDi, TrangThai, NgayTao)
VALUES
(N'HK001', N'HK001/2023', N'TDP001', N'12 Nguyễn Huệ',        NULL, '2020-01-10', '2020-01-10', NULL, N'Đăng ký thường trú', NULL, 1, GETDATE()),
(N'HK002', N'HK002/2023', N'TDP001', N'34 Lê Lợi',            NULL, '2019-05-22', '2019-05-22', NULL, N'Chuyển đến mới',      NULL, 1, GETDATE()),
(N'HK003', N'HK003/2023', N'TDP002', N'56 Trần Phú',          NULL, '2018-08-15', '2018-08-15', NULL, N'Đăng ký thường trú', NULL, 1, GETDATE()),
(N'HK004', N'HK004/2023', N'TDP002', N'78 Nguyễn Trãi',       NULL, '2017-03-30', '2017-03-30', NULL, N'Chuyển đến mới',      NULL, 1, GETDATE()),
(N'HK005', N'HK005/2023', N'TDP003', N'90 Lê Duẩn',           NULL, '2021-12-01', '2021-12-01', NULL, N'Đăng ký thường trú', NULL, 1, GETDATE()),
(N'HK006', N'HK006/2023', N'TDP003', N'102 Pasteur',          NULL, '2022-02-20', '2022-02-20', NULL, N'Chuyển đến mới',      NULL, 1, GETDATE()),
(N'HK007', N'HK007/2023', N'TDP001', N'15 Lê Lai',            NULL, '2023-06-12', '2023-06-12', NULL, N'Đăng ký thường trú', NULL, 1, GETDATE()),
(N'HK008', N'HK008/2023', N'TDP002', N'23 Nguyễn Văn Cừ',     NULL, '2020-09-18', '2020-09-18', NULL, N'Chuyển đến mới',      NULL, 1, GETDATE()),
(N'HK009', N'HK009/2023', N'TDP003', N'42 Quang Trung',       NULL, '2016-11-05', '2016-11-05', NULL, N'Đăng ký thường trú', NULL, 1, GETDATE()),
(N'HK010', N'HK010/2023', N'TDP001', N'7 Hai Bà Trưng',       NULL, '2015-04-21', '2015-04-21', NULL, N'Chuyển đến mới',      NULL, 1, GETDATE()),
(N'HK011', N'HK011/2023', N'TDP002', N'21 Điện Biên Phủ',     NULL, '2021-07-14', '2021-07-14', NULL, N'Đăng ký thường trú', NULL, 1, GETDATE()),
(N'HK012', N'HK012/2023', N'TDP003', N'3C Cách Mạng Tháng 8', NULL, '2022-10-09', '2022-10-09', NULL, N'Chuyển đến mới',      NULL, 1, GETDATE());


INSERT INTO tblNhanKhau
(MaNhanKhau, HoTen, NgaySinh, GioiTinh, NoiSinh, DanToc, QuocTich, CMND, NgayCapCMND, NgheNghiep, MaHoKhau, QuanHeVoiChuHo, TinhTrangCuTru, SoDienThoai, TrangThai, NgayTao, NguoiTao)
VALUES
-- Chủ hộ cho HK001..HK012
(N'NK001', N'Trần Văn Minh',     '1980-04-12', N'Nam', N'TP.HCM',        N'Kinh', N'Việt Nam', N'012345678901', '2015-01-10', N'Kỹ sư xây dựng',      N'HK001', N'Chủ hộ',  N'Thường trú', N'0901234567', 1, GETDATE(), N'USER001'),
(N'NK002', N'Nguyễn Văn Hùng',   '1975-12-01', N'Nam', N'Hải Phòng',     N'Kinh', N'Việt Nam', N'012345678902', '2012-05-20', N'Lái xe',              N'HK002', N'Chủ hộ',  N'Thường trú', N'0902234567', 1, GETDATE(), N'USER001'),
(N'NK003', N'Lê Quốc Bảo',       '1988-03-14', N'Nam', N'Đà Nẵng',       N'Kinh', N'Việt Nam', N'012345678903', '2016-03-30', N'Kinh doanh',          N'HK003', N'Chủ hộ',  N'Thường trú', N'0903234567', 1, GETDATE(), N'USER001'),
(N'NK004', N'Phan Thanh Sơn',    '1982-07-07', N'Nam', N'Bình Định',     N'Kinh', N'Việt Nam', N'012345678904', '2014-08-08', N'Bác sĩ',              N'HK004', N'Chủ hộ',  N'Thường trú', N'0904234567', 1, GETDATE(), N'USER001'),
(N'NK005', N'Ngô Minh Tuấn',     '1992-08-21', N'Nam', N'TP.HCM',        N'Kinh', N'Việt Nam', N'012345678905', '2018-02-02', N'Lập trình viên',      N'HK005', N'Chủ hộ',  N'Thường trú', N'0905234567', 1, GETDATE(), N'USER001'),
(N'NK006', N'Đặng Văn Phúc',     '1979-09-09', N'Nam', N'Quảng Nam',     N'Kinh', N'Việt Nam', N'012345678906', '2013-09-09', N'Chủ quán ăn',         N'HK006', N'Chủ hộ',  N'Thường trú', N'0906234567', 1, GETDATE(), N'USER001'),
(N'NK007', N'Huỳnh Tấn Lộc',     '1990-12-28', N'Nam', N'Bình Thuận',    N'Kinh', N'Việt Nam', N'012345678907', '2017-06-12', N'Nhân viên ngân hàng', N'HK007', N'Chủ hộ',  N'Thường trú', N'0907234567', 1, GETDATE(), N'USER001'),
(N'NK008', N'Phạm Đức Thịnh',    '1984-06-06', N'Nam', N'Hà Nội',        N'Kinh', N'Việt Nam', N'012345678908', '2010-11-15', N'Thiết kế nội thất',  N'HK008', N'Chủ hộ',  N'Thường trú', N'0908234567', 1, GETDATE(), N'USER001'),
(N'NK009', N'Vũ Văn Cường',      '1970-05-02', N'Nam', N'Nam Định',      N'Kinh', N'Việt Nam', N'012345678909', '2009-07-07', N'Thợ điện',            N'HK009', N'Chủ hộ',  N'Thường trú', N'0909234567', 1, GETDATE(), N'USER001'),
(N'NK010', N'Đỗ Mạnh Dũng',      '1986-03-22', N'Nam', N'Thái Bình',     N'Kinh', N'Việt Nam', N'012345678910', '2011-04-21', N'Kỹ sư CNTT',          N'HK010', N'Chủ hộ',  N'Thường trú', N'0910234567', 1, GETDATE(), N'USER001'),
(N'NK011', N'Hoàng Văn Long',    '1991-01-15', N'Nam', N'Quảng Ninh',    N'Kinh', N'Việt Nam', N'012345678911', '2019-07-14', N'Nhân viên logistics', N'HK011', N'Chủ hộ',  N'Thường trú', N'0911234567', 1, GETDATE(), N'USER001'),
(N'NK012', N'Lâm Trường Giang',  '1983-10-08', N'Nam', N'Khánh Hòa',     N'Kinh', N'Việt Nam', N'012345678912', '2018-10-09', N'Kiến trúc sư',        N'HK012', N'Chủ hộ',  N'Thường trú', N'0912234567', 1, GETDATE(), N'USER001'),

-- Thêm 3 nhân khẩu bổ sung
(N'NK013', N'Phạm Thị Lan',      '1983-09-03', N'Nữ',  N'Hà Nội',        N'Kinh', N'Việt Nam', N'022345678901', '2016-01-15', N'Giáo viên',           N'HK001', N'Vợ/Chồng', N'Thường trú', N'0913234567', 1, GETDATE(), N'USER001'),
(N'NK014', N'Võ Thị Thu',        '1990-11-30', N'Nữ',  N'Đà Nẵng',       N'Kinh', N'Việt Nam', N'022345678902', '2016-12-01', N'Nhân viên văn phòng', N'HK003', N'Vợ/Chồng', N'Thường trú', N'0914234567', 1, GETDATE(), N'USER001'),
(N'NK015', N'Trần Minh Khoa',    '2010-06-23', N'Nam', N'TP.HCM',        N'Kinh', N'Việt Nam', NULL,            NULL,        N'Học sinh',            N'HK001', N'Con',       N'Thường trú', NULL,           1, GETDATE(), N'USER001');


UPDATE tblHoKhau SET ChuHo = N'NK001' WHERE MaHoKhau = N'HK001';
UPDATE tblHoKhau SET ChuHo = N'NK002' WHERE MaHoKhau = N'HK002';
UPDATE tblHoKhau SET ChuHo = N'NK003' WHERE MaHoKhau = N'HK003';
UPDATE tblHoKhau SET ChuHo = N'NK004' WHERE MaHoKhau = N'HK004';
UPDATE tblHoKhau SET ChuHo = N'NK005' WHERE MaHoKhau = N'HK005';
UPDATE tblHoKhau SET ChuHo = N'NK006' WHERE MaHoKhau = N'HK006';
UPDATE tblHoKhau SET ChuHo = N'NK007' WHERE MaHoKhau = N'HK007';
UPDATE tblHoKhau SET ChuHo = N'NK008' WHERE MaHoKhau = N'HK008';
UPDATE tblHoKhau SET ChuHo = N'NK009' WHERE MaHoKhau = N'HK009';
UPDATE tblHoKhau SET ChuHo = N'NK010' WHERE MaHoKhau = N'HK010';
UPDATE tblHoKhau SET ChuHo = N'NK011' WHERE MaHoKhau = N'HK011';
UPDATE tblHoKhau SET ChuHo = N'NK012' WHERE MaHoKhau = N'HK012';


-- PROCEDUE 
CREATE or alter PROCEDURE sp_ThemNhanKhau
    @MaNhanKhau NVARCHAR(15),
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @MaHoKhau NVARCHAR(15),
    @QuanHeVoiChuHo NVARCHAR(50),
    @CMND NVARCHAR(20) = NULL,
    @NgheNghiep NVARCHAR(100) = NULL,
	@SoDienThoai NVARCHAR(20) = NULL,
    @NguoiTao NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF EXISTS (SELECT 1 FROM tblNhanKhau WHERE MaNhanKhau = @MaNhanKhau)
        BEGIN
            RAISERROR(N'Mã nhân khẩu đã tồn tại!', 16, 1);
            RETURN;
        END
        
        IF NOT EXISTS (SELECT 1 FROM tblHoKhau WHERE MaHoKhau = @MaHoKhau)
        BEGIN
            RAISERROR(N'Mã hộ khẩu không tồn tại!', 16, 1);
            RETURN;
        END

        INSERT INTO tblNhanKhau (
            MaNhanKhau, HoTen, NgaySinh, GioiTinh, MaHoKhau, 
            QuanHeVoiChuHo, CMND, NgheNghiep,SoDienThoai, NguoiTao
        ) VALUES (
            @MaNhanKhau, @HoTen, @NgaySinh, @GioiTinh, @MaHoKhau,
            @QuanHeVoiChuHo, @CMND, @NgheNghiep,@SoDienThoai, @NguoiTao
        );
        
        -- Ghi lịch sử
        INSERT INTO tblLichSuThayDoi (MaNhanKhau, LoaiThayDoi, NoiDungThayDoi, NguoiThayDoi)
        VALUES (@MaNhanKhau, N'Thêm mới', N'Thêm nhân khẩu mới', @NguoiTao);
        
        COMMIT TRANSACTION;
        
        SELECT N'Thêm nhân khẩu thành công!' AS ThongBao;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;

-- SP Tìm kiếm nhân khẩu
CREATE PROCEDURE sp_TimKiemNhanKhau
    @HoTen NVARCHAR(100) = NULL,
    @CMND NVARCHAR(20) = NULL,
    @MaPhuong NVARCHAR(10) = NULL,
    @MaToDanPho NVARCHAR(10) = NULL,
    @PageIndex INT = 1,
    @PageSize INT = 50
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Offset INT = (@PageIndex - 1) * @PageSize;
    
    SELECT 
        nk.MaNhanKhau,
        nk.HoTen,
        nk.NgaySinh,
        nk.GioiTinh,
        nk.CMND,
        nk.NgheNghiep,
        nk.QuanHeVoiChuHo,
        nk.TinhTrangCuTru,
        hk.SoHoKhau,
        hk.DiaChiThuongTru,
        tdp.TenToDanPho,
        p.TenPhuong,
        DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) AS Tuoi
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    WHERE nk.TrangThai = 1
        AND (@HoTen IS NULL OR nk.HoTen LIKE N'%' + @HoTen + '%')
        AND (@CMND IS NULL OR nk.CMND LIKE '%' + @CMND + '%')
        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
    ORDER BY nk.HoTen
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
    
    -- Lấy ra tổng số bản ghi
    SELECT COUNT(*) as TongSoBanGhi
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    WHERE nk.TrangThai = 1
        AND (@HoTen IS NULL OR nk.HoTen LIKE N'%' + @HoTen + '%')
        AND (@CMND IS NULL OR nk.CMND LIKE '%' + @CMND + '%')
        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho);
END;

-- SP báo cáo thống kê theo Phường
CREATE PROCEDURE sp_BaoCaoThongKePhuong
    @MaPhuong NVARCHAR(10) = NULL,
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        p.MaPhuong,
        p.TenPhuong,
        COUNT(nk.MaNhanKhau) AS TongSoNhanKhau,
        SUM(CASE WHEN nk.GioiTinh = N'Nam' THEN 1 ELSE 0 END) AS SoNam,
        SUM(CASE WHEN nk.GioiTinh = N'Nữ' THEN 1 ELSE 0 END) AS SoNu,
        SUM(CASE WHEN DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) < 18 THEN 1 ELSE 0 END) AS SoTreEm,
        SUM(CASE WHEN DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) >= 18 AND DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) < 60 THEN 1 ELSE 0 END) AS SoNguoiLaoDong,
        SUM(CASE WHEN DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) >= 60 THEN 1 ELSE 0 END) AS SoNguoiGia,
        COUNT(DISTINCT hk.MaHoKhau) AS SoHoKhau
    FROM tblPhuong p
    LEFT JOIN tblToDanPho tdp ON p.MaPhuong = tdp.MaPhuong
    LEFT JOIN tblHoKhau hk ON tdp.MaToDanPho = hk.MaToDanPho
    LEFT JOIN tblNhanKhau nk ON hk.MaHoKhau = nk.MaHoKhau AND nk.TrangThai = 1
    WHERE (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@TuNgay IS NULL OR nk.NgayTao >= @TuNgay)
        AND (@DenNgay IS NULL OR nk.NgayTao <= @DenNgay)
    GROUP BY p.MaPhuong, p.TenPhuong
    ORDER BY p.TenPhuong;
END;

-- Viết các index để tăng tốc độ query của dữ liệu 
-- index cho nhân khẩu
CREATE NONCLUSTERED INDEX IX_NhanKhau_HoTen ON tblNhanKhau (HoTen);
CREATE NONCLUSTERED INDEX IX_NhanKhau_CMND ON tblNhanKhau (CMND);
CREATE NONCLUSTERED INDEX IX_NhanKhau_NgaySinh ON tblNhanKhau (NgaySinh);
CREATE NONCLUSTERED INDEX IX_NhanKhau_MaHoKhau ON tblNhanKhau (MaHoKhau);

-- Index cho hộ khẩu
CREATE NONCLUSTERED INDEX IX_HoKhau_SoHoKhau ON tblHoKhau (SoHoKhau);
CREATE NONCLUSTERED INDEX IX_HoKhau_MaToDanPho ON tblHoKhau (MaToDanPho);

-- Index cho lịch sử
CREATE NONCLUSTERED INDEX IX_LichSu_MaNhanKhau ON tblLichSuThayDoi (MaNhanKhau, NgayThayDoi);

-- SP xác thực đăng nhập
CREATE PROCEDURE sp_DangNhap
    @TenDangNhap NVARCHAR(50),
    @MatKhau NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT nd.MaNguoiDung, nd.HoTen, nd.ChucVu, nq.MaNhomQuyen, nq.TenNhomQuyen, 
           nd.MaPhuong, nd.MaToDanPho
    FROM tblNguoiDung nd
    INNER JOIN tblNhomQuyen nq ON nd.MaNhomQuyen = nq.MaNhomQuyen
    WHERE nd.TenDangNhap = @TenDangNhap 
      AND nd.MatKhau = @MatKhau
      AND nd.TrangThai = 1;
END;

-- SP lấy quyền của người dùng
CREATE PROCEDURE sp_LayQuyenNguoiDung
    @MaNhomQuyen NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT pq.MaChucNang, cn.TenChucNang, 
           pq.Xem, pq.Them, pq.Sua, pq.Xoa, pq.InBaoCao
    FROM tblPhanQuyen pq
    INNER JOIN tblChucNang cn ON pq.MaChucNang = cn.MaChucNang
    WHERE pq.MaNhomQuyen = @MaNhomQuyen;
END;

-- SP cập nhật thông tin nhân khẩu
CREATE PROCEDURE sp_CapNhatNhanKhau
    @MaNhanKhau NVARCHAR(15),
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @NoiSinh NVARCHAR(200) = NULL,
    @DanToc NVARCHAR(50) = NULL,
    @QuocTich NVARCHAR(50) = NULL,
    @CMND NVARCHAR(20) = NULL,
    @NgayCapCMND DATE = NULL,
    @NgheNghiep NVARCHAR(100) = NULL,
    @MaHoKhau NVARCHAR(15),
    @QuanHeVoiChuHo NVARCHAR(50),
    @TinhTrangCuTru NVARCHAR(20) = N'Thường trú',
    @SoDienThoai NVARCHAR(15) = NULL,
    @NguoiThayDoi NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @OldInfo NVARCHAR(MAX);
        DECLARE @NewInfo NVARCHAR(MAX);
        
        -- Lấy thông tin cũ
        SELECT @OldInfo = N'Họ tên: ' + HoTen + 
                          N', Ngày sinh: ' + CONVERT(NVARCHAR, NgaySinh, 103) +
                          N', CMND: ' + ISNULL(CMND, N'') +
                          N', Quan hệ với chủ hộ: ' + QuanHeVoiChuHo
        FROM tblNhanKhau
        WHERE MaNhanKhau = @MaNhanKhau;
        
        -- Set thông tin mới
        SET @NewInfo = N'Họ tên: ' + @HoTen + 
                      N', Ngày sinh: ' + CONVERT(NVARCHAR, @NgaySinh, 103) +
                      N', CMND: ' + ISNULL(@CMND, N'') +
                      N', Quan hệ với chủ hộ: ' + @QuanHeVoiChuHo;
        
        -- Cập nhật nhân khẩu
        UPDATE tblNhanKhau
        SET HoTen = @HoTen,
            NgaySinh = @NgaySinh,
            GioiTinh = @GioiTinh,
            NoiSinh = @NoiSinh,
            DanToc = @DanToc,
            QuocTich = @QuocTich,
            CMND = @CMND,
            NgayCapCMND = @NgayCapCMND,
            NgheNghiep = @NgheNghiep,
            MaHoKhau = @MaHoKhau,
            QuanHeVoiChuHo = @QuanHeVoiChuHo,
            TinhTrangCuTru = @TinhTrangCuTru,
            SoDienThoai = @SoDienThoai
        WHERE MaNhanKhau = @MaNhanKhau;
        
        -- Ghi lịch sử thay đổi
        INSERT INTO tblLichSuThayDoi (MaNhanKhau, LoaiThayDoi, NoiDungThayDoi, NguoiThayDoi)
        VALUES (@MaNhanKhau, N'Cập nhật thông tin', N'Thông tin cũ: ' + @OldInfo + N'; Thông tin mới: ' + @NewInfo, @NguoiThayDoi);
        
        COMMIT TRANSACTION;
        
        SELECT N'Cập nhật thông tin nhân khẩu thành công!' AS ThongBao;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;

-- SP thêm hộ khẩu mới
CREATE PROCEDURE sp_ThemHoKhau
    @MaHoKhau NVARCHAR(15),
    @SoHoKhau NVARCHAR(20),
    @MaToDanPho NVARCHAR(10),
    @DiaChiThuongTru NVARCHAR(300),
    @NgayLapHoKhau DATE,
    @NgayChuyenDen DATE = NULL,
    @LyDoChuyenDen NVARCHAR(200) = NULL,
    @NguoiTao NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF EXISTS (SELECT 1 FROM tblHoKhau WHERE MaHoKhau = @MaHoKhau)
        BEGIN
            RAISERROR(N'Mã hộ khẩu đã tồn tại!', 16, 1);
            RETURN;
        END
        
        IF EXISTS (SELECT 1 FROM tblHoKhau WHERE SoHoKhau = @SoHoKhau AND TrangThai = 1)
        BEGIN
            RAISERROR(N'Số hộ khẩu đã tồn tại!', 16, 1);
            RETURN;
        END
        
        IF NOT EXISTS (SELECT 1 FROM tblToDanPho WHERE MaToDanPho = @MaToDanPho)
        BEGIN
            RAISERROR(N'Mã tổ dân phố không tồn tại!', 16, 1);
            RETURN;
        END
        
        INSERT INTO tblHoKhau (
            MaHoKhau, SoHoKhau, MaToDanPho, DiaChiThuongTru,
            NgayLapHoKhau, NgayChuyenDen, LyDoChuyenDen
        ) VALUES (
            @MaHoKhau, @SoHoKhau, @MaToDanPho, @DiaChiThuongTru,
            @NgayLapHoKhau, @NgayChuyenDen, @LyDoChuyenDen
        );
        
        -- Ghi log hệ thống
        INSERT INTO tblNhatKyHeThong (MaNguoiDung, HanhDong, ChucNang, DoiTuong, MaDoiTuong)
        VALUES (@NguoiTao, N'Thêm mới', N'Quản lý hộ khẩu', N'Hộ khẩu', @MaHoKhau);
        
        COMMIT TRANSACTION;
        
        SELECT N'Thêm hộ khẩu thành công!' AS ThongBao;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;

-- SP lấy chi tiết hộ khẩu và các thành viên
CREATE PROCEDURE sp_ChiTietHoKhau
    @MaHoKhau NVARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Lấy thông tin hộ khẩu
    SELECT 
        hk.MaHoKhau,
        hk.SoHoKhau,
        hk.DiaChiThuongTru,
        hk.NgayLapHoKhau,
        hk.NgayChuyenDen,
        hk.NgayChuyenDi,
        hk.LyDoChuyenDen,
        hk.LyDoChuyenDi,
        tdp.MaToDanPho,
        tdp.TenToDanPho,
        p.MaPhuong,
        p.TenPhuong,
        ch.HoTen AS TenChuHo
    FROM tblHoKhau hk
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    LEFT JOIN tblNhanKhau ch ON hk.ChuHo = ch.MaNhanKhau
    WHERE hk.MaHoKhau = @MaHoKhau;
    
    -- Lấy danh sách thành viên trong hộ
    SELECT 
        nk.MaNhanKhau,
        nk.HoTen,
        nk.NgaySinh,
        nk.GioiTinh,
        nk.CMND,
        nk.NgheNghiep,
        nk.QuanHeVoiChuHo,
        nk.TinhTrangCuTru,
        nk.SoDienThoai,
        DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) AS Tuoi,
        CASE WHEN nk.MaNhanKhau = hk.ChuHo THEN 1 ELSE 0 END AS LaChuHo
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    WHERE nk.MaHoKhau = @MaHoKhau AND nk.TrangThai = 1
    ORDER BY LaChuHo DESC, nk.HoTen;
END;

-- SP thống kê nhân khẩu theo độ tuổi và giới tính
CREATE PROCEDURE sp_ThongKeNhanKhauTheoDoTuoiGioiTinh
    @MaPhuong NVARCHAR(10) = NULL,
    @MaToDanPho NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT
        'Tổng số' AS NhomDoTuoi,
        COUNT(CASE WHEN nk.GioiTinh = N'Nam' THEN 1 END) AS Nam,
        COUNT(CASE WHEN nk.GioiTinh = N'Nữ' THEN 1 END) AS Nu,
        COUNT(*) AS Tong
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    WHERE nk.TrangThai = 1
        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
    
    UNION ALL
    
    SELECT
        N'0-5 tuổi' AS NhomDoTuoi,
        COUNT(CASE WHEN nk.GioiTinh = N'Nam' THEN 1 END) AS Nam,
        COUNT(CASE WHEN nk.GioiTinh = N'Nữ' THEN 1 END) AS Nu,
        COUNT(*) AS Tong
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    WHERE nk.TrangThai = 1
        AND DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) BETWEEN 0 AND 5
        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
    
    UNION ALL
    
    SELECT
        N'6-17 tuổi' AS NhomDoTuoi,
        COUNT(CASE WHEN nk.GioiTinh = N'Nam' THEN 1 END) AS Nam,
        COUNT(CASE WHEN nk.GioiTinh = N'Nữ' THEN 1 END) AS Nu,
        COUNT(*) AS Tong
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    WHERE nk.TrangThai = 1
        AND DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) BETWEEN 6 AND 17
        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
    
    UNION ALL
    
    SELECT
        N'18-30 tuổi' AS NhomDoTuoi,
        COUNT(CASE WHEN nk.GioiTinh = N'Nam' THEN 1 END) AS Nam,
        COUNT(CASE WHEN nk.GioiTinh = N'Nữ' THEN 1 END) AS Nu,
        COUNT(*) AS Tong
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    WHERE nk.TrangThai = 1
        AND DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) BETWEEN 18 AND 30
        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
    
    UNION ALL
    
    SELECT
        N'31-60 tuổi' AS NhomDoTuoi,
        COUNT(CASE WHEN nk.GioiTinh = N'Nam' THEN 1 END) AS Nam,
        COUNT(CASE WHEN nk.GioiTinh = N'Nữ' THEN 1 END) AS Nu,
        COUNT(*) AS Tong
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    WHERE nk.TrangThai = 1
        AND DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) BETWEEN 31 AND 60
        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
    
    UNION ALL
    
    SELECT
        N'Trên 60 tuổi' AS NhomDoTuoi,
        COUNT(CASE WHEN nk.GioiTinh = N'Nam' THEN 1 END) AS Nam,
        COUNT(CASE WHEN nk.GioiTinh = N'Nữ' THEN 1 END) AS Nu,
        COUNT(*) AS Tong
    FROM tblNhanKhau nk
    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
    WHERE nk.TrangThai = 1
        AND DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) > 60
        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho);
END;