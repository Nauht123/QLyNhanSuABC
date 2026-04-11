using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLyNhanSuABC.Migrations
{
    public partial class Them_SP_Va_Trigger : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ==========================================
            // PHẦN 1: CÁC STORED PROCEDURES
            // ==========================================

            // 1. Kiểm tra đăng nhập
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_KiemTraDangNhap
                    @TenDangNhap NVARCHAR(50),
                    @MatKhau NVARCHAR(100)
                AS
                BEGIN
                    SELECT MaTK, TenDangNhap, Role, MaNV 
                    FROM TaiKhoans 
                    WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau;
                END;
            ");

            // 2. Lấy thống kê Dashboard
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_LayThongKeDashboard
                AS
                BEGIN
                    SELECT 
                        (SELECT COUNT(*) FROM NhanViens) AS TongNhanVien,
                        (SELECT COUNT(*) FROM PhongBans) AS TongPhongBan,
                        (SELECT COUNT(*) FROM ChucVus) AS TongChucVu,
                        (SELECT COUNT(*) FROM HopDongs WHERE TrangThai = N'Đang hiệu lực') AS HopDongHieuLuc;
                END;
            ");

            // 3. Thống kê nhân viên theo phòng ban
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_ThongKeNhanVienTheoPhongBan
                AS
                BEGIN
                    SELECT pb.MaPB, pb.TenPB, COUNT(nv.MaNV) AS SoNhanVien
                    FROM PhongBans pb
                    LEFT JOIN NhanViens nv ON pb.MaPB = nv.MaPB
                    GROUP BY pb.MaPB, pb.TenPB;
                END;
            ");

            // 4. Cập nhật số công thủ công
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_CapNhatSoCong
                    @MaCC INT,
                    @GioVao DATETIME,
                    @GioRa DATETIME
                AS
                BEGIN
                    DECLARE @SoGio FLOAT;
                    SET @SoGio = DATEDIFF(MINUTE, @GioVao, @GioRa) / 60.0;

                    UPDATE ChamCongs
                    SET GioVao = @GioVao,
                        GioRa = @GioRa,
                        SoGioLam = @SoGio,
                        SoCong = CASE WHEN @SoGio >= 8 THEN 1 ELSE ROUND(@SoGio/8, 2) END,
                        GhiChu = N'Cập nhật thủ công bởi Quản lý'
                    WHERE MaCC = @MaCC;
                END;
            ");

            // 5. Quét hợp đồng hết hạn
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_QuetHopDongHetHan
                AS
                BEGIN
                    UPDATE HopDongs
                    SET TrangThai = N'Đã hết hạn',
                        NgayCapNhat = GETDATE(),
                        NguoiCapNhat = N'System'
                    WHERE NgayKetThuc < CAST(GETDATE() AS DATE) 
                      AND TrangThai = N'Đang hiệu lực';
                END;
            ");

            // 6. Đổi mật khẩu
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_DoiMatKhau
                    @MaTK INT,
                    @MatKhauMoi NVARCHAR(100)
                AS
                BEGIN
                    UPDATE TaiKhoans
                    SET MatKhau = @MatKhauMoi
                    WHERE MaTK = @MaTK;
                END;
            ");

            // 7. Lấy lịch sử lương
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_LayLichSuLuong
                    @MaNV INT,
                    @Nam INT
                AS
                BEGIN
                    SELECT MaL, Thang, Nam, LuongCoBan, PhuCap, KhauTru, TongLuong
                    FROM Luongs
                    WHERE MaNV = @MaNV AND Nam = @Nam
                    ORDER BY Thang DESC;
                END;
            ");

            // 8. Chấm dứt và khóa tài khoản (Đã thêm TRY...CATCH TRAN để an toàn)
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_ChamDutVaKhoaTaiKhoan
                    @MaHD INT,
                    @LyDo NVARCHAR(MAX),
                    @NguoiThucHien NVARCHAR(100)
                AS
                BEGIN
                    BEGIN TRY
                        BEGIN TRAN;
                        
                        DECLARE @MaNV INT;
                        SELECT @MaNV = MaNV FROM HopDongs WHERE MaHD = @MaHD;

                        -- 1. Chấm dứt hợp đồng
                        UPDATE HopDongs
                        SET TrangThai = N'Đã chấm dứt',
                            NgayKetThuc = GETDATE(),
                            GhiChu = @LyDo,
                            NguoiCapNhat = @NguoiThucHien,
                            NgayCapNhat = GETDATE()
                        WHERE MaHD = @MaHD;

                        -- 2. Đổi mật khẩu tài khoản thành chuỗi ngẫu nhiên để vô hiệu hóa
                        UPDATE TaiKhoans
                        SET MatKhau = CAST(NEWID() AS NVARCHAR(100))
                        WHERE MaNV = @MaNV;

                        COMMIT TRAN;
                    END TRY
                    BEGIN CATCH
                        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
                        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
                        RAISERROR(@ErrMsg, 16, 1);
                    END CATCH
                END;
            ");

            // ==========================================
            // PHẦN 2: CÁC TRIGGERS
            // ==========================================

            // 9. Trigger: Kiểm tra tuổi nhân viên
            migrationBuilder.Sql(@"
                CREATE TRIGGER trg_KiemTraTuoiNhanVien
                ON NhanViens
                AFTER INSERT, UPDATE
                AS
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM inserted 
                        WHERE DATEDIFF(YEAR, NgaySinh, GETDATE()) < 18
                    )
                    BEGIN
                        RAISERROR(N'Lỗi: Nhân viên phải từ đủ 18 tuổi trở lên!', 16, 1);
                        ROLLBACK TRANSACTION;
                    END
                END;
            ");

            // 10. Trigger: Kiểm tra ngày hợp đồng
            migrationBuilder.Sql(@"
                CREATE TRIGGER trg_KiemTraNgayHopDong
                ON HopDongs
                AFTER INSERT, UPDATE
                AS
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM inserted 
                        WHERE NgayKetThuc IS NOT NULL AND NgayKetThuc <= NgayBatDau
                    )
                    BEGIN
                        RAISERROR(N'Lỗi: Ngày kết thúc hợp đồng phải lớn hơn ngày bắt đầu!', 16, 1);
                        ROLLBACK TRANSACTION;
                    END
                END;
            ");

            // 11. Trigger: Tự động tính giờ và công
            migrationBuilder.Sql(@"
                CREATE TRIGGER trg_TinhGioVaCong
                ON ChamCongs
                AFTER UPDATE
                AS
                BEGIN
                    IF UPDATE(GioRa)
                    BEGIN
                        UPDATE cc
                        SET 
                            SoGioLam = ROUND(DATEDIFF(MINUTE, i.GioVao, i.GioRa) / 60.0, 2),
                            SoCong = CASE
                                        WHEN (DATEDIFF(MINUTE, i.GioVao, i.GioRa) / 60.0) >= 8 THEN 1
                                        ELSE ROUND((DATEDIFF(MINUTE, i.GioVao, i.GioRa) / 60.0) / 8.0, 2)
                                     END
                        FROM ChamCongs cc
                        JOIN inserted i ON cc.MaCC = i.MaCC
                        WHERE i.GioRa IS NOT NULL AND i.GioVao IS NOT NULL;
                    END
                END;
            ");

            // 12. Trigger: Ngăn xóa phòng ban
            migrationBuilder.Sql(@"
                CREATE TRIGGER trg_NganXoaPhongBan
                ON PhongBans
                INSTEAD OF DELETE
                AS
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM NhanViens nv 
                        JOIN deleted d ON nv.MaPB = d.MaPB
                    )
                    BEGIN
                        RAISERROR(N'Không thể xóa phòng ban đang có nhân viên trực thuộc!', 16, 1);
                        RETURN;
                    END

                    DELETE FROM PhongBans WHERE MaPB IN (SELECT MaPB FROM deleted);
                END;
            ");
            // 13. Trigger: Kiểm tra định dạng số điện thoại
            migrationBuilder.Sql(@"
    CREATE TRIGGER trg_KiemTraSoDienThoai
    ON NhanViens
    AFTER INSERT, UPDATE
    AS
    BEGIN
        IF UPDATE(SDT)
        BEGIN
            IF EXISTS (
                SELECT 1 FROM inserted 
                WHERE SDT IS NOT NULL 
                  AND (
                      LEN(SDT) <> 10 
                      OR SDT NOT LIKE '0%' 
                      OR SDT LIKE '%[^0-9]%'
                  )
            )
            BEGIN
                RAISERROR(N'Lỗi: Số điện thoại không hợp lệ! Phải có đúng 10 chữ số, bắt đầu bằng số 0 và không chứa chữ cái.', 16, 1);
                ROLLBACK TRANSACTION;
            END
        END
    END;
");
            // ========================FUNCTION==================
            // 14. Tạo Function: Tính tổng số công của nhân viên trong tháng
            migrationBuilder.Sql(@"
    CREATE FUNCTION fn_TinhTongSoCong (@MaNV INT, @Thang INT, @Nam INT)
    RETURNS FLOAT
    AS
    BEGIN
        DECLARE @TongCong FLOAT;
        
        SELECT @TongCong = ISNULL(SUM(SoCong), 0)
        FROM ChamCongs
        WHERE MaNV = @MaNV 
          AND MONTH(NgayCham) = @Thang 
          AND YEAR(NgayCham) = @Nam;
          
        RETURN @TongCong;
    END;
            ");
            // ========================VIEW==================
            // 15. Tạo View: Xem danh sách lương chi tiết kèm thông tin phòng ban
            migrationBuilder.Sql(@"
    CREATE VIEW v_ChiTietLuongNhanVien AS
    SELECT 
        nv.MaNV, 
        nv.HoTen, 
        pb.TenPB AS PhongBan, 
        cv.TenCV AS ChucVu,
        l.Thang, 
        l.Nam, 
        l.LuongCoBan, 
        l.TongLuong
    FROM NhanViens nv
    JOIN PhongBans pb ON nv.MaPB = pb.MaPB
    JOIN ChucVus cv ON nv.MaCV = cv.MaCV
    JOIN Luongs l ON nv.MaNV = l.MaNV;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Hàm Down() dùng để xóa (Rollback) toàn bộ Procedure và Trigger nếu bạn muốn hoàn tác Migration này

            // Xóa Triggers
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_KiemTraTuoiNhanVien;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_KiemTraNgayHopDong;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_TinhGioVaCong;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_NganXoaPhongBan;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS trg_KiemTraSoDienThoai;");

            // Xóa Procedures
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_KiemTraDangNhap;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_LayThongKeDashboard;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_ThongKeNhanVienTheoPhongBan;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_CapNhatSoCong;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_QuetHopDongHetHan;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_DoiMatKhau;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_LayLichSuLuong;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_ChamDutVaKhoaTaiKhoan;");

            // Xóa Function
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS fn_TinhTongSoCong;");
            // Xóa View
            migrationBuilder.Sql("DROP VIEW IF EXISTS v_ChiTietLuongNhanVien;");
        }
    }
}