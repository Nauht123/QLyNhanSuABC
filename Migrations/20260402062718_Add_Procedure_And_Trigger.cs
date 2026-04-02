using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLyNhanSuABC.Migrations
{
    /// <inheritdoc />
    public partial class Add_Procedure_And_Trigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    CREATE PROCEDURE sp_TinhLuongThang
        @Thang INT,
        @Nam INT,
        @LuongCoBan DECIMAL(18,2) = 5000000
    AS
    BEGIN
        -- Xóa lương cũ của tháng/nam đang tính để cập nhật lại
        DELETE FROM Luongs WHERE Thang = @Thang AND Nam = @Nam;

        INSERT INTO Luongs (MaNV, Thang, Nam, LuongCoBan, PhuCap, KhauTru, TongLuong)
        SELECT 
            nv.MaNV,
            @Thang,
            @Nam,
            @LuongCoBan,
            0 as PhuCap,
            0 as KhauTru,
            -- Tính lương dựa trên tổng công trong tháng
            CAST((@LuongCoBan * ISNULL(SUM(cc.SoCong), 0) / 26) AS DECIMAL(18,2)) as TongLuong
        FROM NhanViens nv
        LEFT JOIN ChamCongs cc ON nv.MaNV = cc.MaNV 
            AND MONTH(cc.NgayCham) = @Thang AND YEAR(cc.NgayCham) = @Nam
        -- Ở ĐÂY CHỈ DÙNG 1 DẤU NHÁY ĐƠN:
        WHERE EXISTS (SELECT 1 FROM HopDongs hd WHERE hd.MaNV = nv.MaNV AND hd.TrangThai = N'Đang hiệu lực')
        GROUP BY nv.MaNV;
    END");

            migrationBuilder.Sql(@"
    CREATE PROCEDURE sp_ThemNhanVienMoi
        @HoTen NVARCHAR(100),
        @Email NVARCHAR(100),
        @SDT NVARCHAR(20),
        @MaPB INT,
        @MaCV INT,
        @TenDangNhap NVARCHAR(50),
        @MatKhau NVARCHAR(100)
    AS
    BEGIN
        DECLARE @NewMaNV INT;
        
        -- 1. Thêm nhân viên (Sửa dấu nháy ở N'Nam')
        INSERT INTO NhanViens (HoTen, Email, SDT, MaPB, MaCV, NgaySinh, GioiTinh)
        VALUES (@HoTen, @Email, @SDT, @MaPB, @MaCV, GETDATE(), N'Nam');
        
        SET @NewMaNV = SCOPE_IDENTITY();
        
        -- 2. Thêm tài khoản mặc định (Sửa dấu nháy ở N'NhanVien')
        INSERT INTO TaiKhoans (TenDangNhap, MatKhau, Role, MaNV)
        VALUES (@TenDangNhap, @MatKhau, N'NhanVien', @NewMaNV);
    END");
            // Chèn Trigger
            migrationBuilder.Sql(@"
    IF OBJECT_ID('ChamCongs', 'U') IS NOT NULL
    BEGIN
        EXEC('
            CREATE TRIGGER trg_CapNhatGioRa
            ON ChamCongs
            INSTEAD OF INSERT
            AS
            BEGIN
                DECLARE @MaNV INT, @Ngay DATETIME, @Gio DATETIME;
                SELECT @MaNV = MaNV, @Ngay = NgayCham, @Gio = GioVao FROM inserted;

                -- Kiểm tra nếu đã có bản ghi trong ngày đó (so sánh ngày)
                IF EXISTS (SELECT 1 FROM ChamCongs WHERE MaNV = @MaNV AND CAST(NgayCham AS DATE) = CAST(@Ngay AS DATE))
                BEGIN
                    UPDATE ChamCongs 
                    SET GioRa = @Gio,
                        SoGioLam = DATEDIFF(MINUTE, GioVao, @Gio) / 60.0,
                        SoCong = CASE WHEN DATEDIFF(MINUTE, GioVao, @Gio) >= 420 THEN 1 ELSE 0.1 END,
                        TrangThai = N''Có mặt''
                    WHERE MaNV = @MaNV AND CAST(NgayCham AS DATE) = CAST(@Ngay AS DATE);
                END
                ELSE
                BEGIN
                    -- Lần đầu chấm công trong ngày
                    INSERT INTO ChamCongs (MaNV, NgayCham, GioVao, TrangThai, SoCong, SoGioLam)
                    VALUES (@MaNV, @Ngay, @Gio, N''Có mặt'', 0, 0);
                END
            END
        ')
    END");
            migrationBuilder.Sql(@"
    IF OBJECT_ID('NhanViens', 'U') IS NOT NULL
    BEGIN
        EXEC('
            CREATE TRIGGER trg_KiemTraXoaNhanVien
            ON NhanViens
            FOR DELETE
            AS
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM HopDongs hd
                    JOIN deleted d ON hd.MaNV = d.MaNV
                    WHERE hd.TrangThai = N''Đang hiệu lực''
                )
                BEGIN
                    RAISERROR(N''Không thể xóa nhân viên đang có hợp đồng hiệu lực!'', 16, 1);
                    ROLLBACK TRANSACTION;
                END
            END
        ')
    END");
        }
        

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
