using QLRapChieuPhim.DAL.Data;
using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLRapChieuPhim.BLL
{
    public class PhongService
    {
        public List<PhongChieu> LayTatCaPhong()
        {
            using (var db = new CinemaDbContext())
            {
                return db.PhongChieux.ToList();
            }
        }

        // ====== THÊM PHÒNG ======
        public void ThemPhong(PhongChieu phong)
        {
            if (phong == null)
                throw new Exception("Phòng không hợp lệ");

            if (string.IsNullOrWhiteSpace(phong.TenPhong))
                throw new Exception("Tên phòng không được để trống");

            using (var db = new CinemaDbContext())
            {
                if (db.PhongChieux.Any(p => p.TenPhong == phong.TenPhong))
                    throw new Exception("Tên phòng đã tồn tại");

                db.PhongChieux.Add(phong);
                db.SaveChanges();
            }
        }

        // ====== SỬA PHÒNG ======
        public void SuaPhong(PhongChieu phong)
        {
            using (var db = new CinemaDbContext())
            {
                var p = db.PhongChieux.Find(phong.MaPhong);
                if (p == null)
                    throw new Exception("Không tìm thấy phòng");

                if (string.IsNullOrWhiteSpace(phong.TenPhong))
                    throw new Exception("Tên phòng không được để trống");

                // Kiểm tra trùng tên (trừ chính nó)
                if (db.PhongChieux.Any(x => x.TenPhong == phong.TenPhong && x.MaPhong != phong.MaPhong))
                    throw new Exception("Tên phòng đã tồn tại");

                p.TenPhong = phong.TenPhong;
                db.SaveChanges();
            }
        }

        // ====== XÓA PHÒNG ======
        public void XoaPhong(int maPhong)
        {
            using (var db = new CinemaDbContext())
            {
                var p = db.PhongChieux.Find(maPhong);
                if (p == null)
                    throw new Exception("Không tìm thấy phòng");

                db.PhongChieux.Remove(p);
                db.SaveChanges();
            }
        }
    }
}
