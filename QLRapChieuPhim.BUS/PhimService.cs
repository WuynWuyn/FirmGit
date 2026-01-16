using QLRapChieuPhim.DAL.Data;
using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLRapChieuPhim.BLL
{
    public class PhimService
    {
        private CinemaDbContext db;
      
        public PhimService()
        {
            db = new CinemaDbContext(); // tạo DbContext
        }
       
        // Lấy danh sách phim, có thể lọc theo từ khóa và thể loại
        public List<Phim> LayTatCaPhim(string tuKhoa = "", string theLoai = null)
        {
            using (var db = new CinemaDbContext())
            {
                var query = db.Phims.AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                    query = query.Where(p => p.TenPhim.Contains(tuKhoa));

                if (!string.IsNullOrWhiteSpace(theLoai))
                    query = query.Where(p => p.TheLoai == theLoai);

                return query.ToList();
            }
        }
       
        public void ThemPhim(Phim phim)
        {
            // 1. Validate nghiệp vụ
            if (string.IsNullOrWhiteSpace(phim.TenPhim))
                throw new Exception("Tên phim không được để trống");

            if (phim.ThoiLuong <= 0)
                throw new Exception("Thời lượng phải > 0");

            using (var db = new CinemaDbContext())
            {
                if (db.Phims.Any(p => p.TenPhim == phim.TenPhim))
                    throw new Exception("Tên phim đã tồn tại");

                db.Phims.Add(phim);
                db.SaveChanges();
            }
        }

        // Sửa phim với nghiệp vụ kiểm tra
        public void SuaPhim(Phim phim)
        {
            using (var db = new CinemaDbContext())
            {
                var p = db.Phims.Find(phim.MaPhim);
                if (p == null)
                    throw new Exception("Không tìm thấy phim");

                p.TenPhim = phim.TenPhim;
                p.TheLoai = phim.TheLoai;
                p.ThoiLuong = phim.ThoiLuong;
                p.MoTa = phim.MoTa;
                p.NgayKhoiChieu = phim.NgayKhoiChieu;
                p.NgayKetThuc = phim.NgayKetThuc;

                db.SaveChanges();
            }
        }

        // Xóa phim với nghiệp vụ: không xóa phim đang chiếu
        // ====== Thêm phim ======
        public void Add(Phim p)
        {
            using (var db = new CinemaDbContext())
            {
                db.Phims.Add(p);
                db.SaveChanges();
            }
        }

        // ====== Cập nhật phim ======
        public void Update(Phim p)
        {
            using (var db = new CinemaDbContext())
            {
                var phim = db.Phims.Find(p.MaPhim);
                if (phim != null)
                {
                    phim.TenPhim = p.TenPhim;
                    phim.TheLoai = p.TheLoai;
                    phim.ThoiLuong = p.ThoiLuong;
                    phim.NgayKhoiChieu = p.NgayKhoiChieu;
                    phim.NgayKetThuc = p.NgayKetThuc;
                    phim.MoTa = p.MoTa;

                    db.SaveChanges();
                }
            }
        }

        // ====== Xóa phim ======
        public void XoaPhim(int maPhim)
        {
            using (var db = new CinemaDbContext())
            {
                var phim = db.Phims.Find(maPhim);
                if (phim != null)
                {
                    db.Phims.Remove(phim);
                    db.SaveChanges();
                }
            }
        }
        public int DemPhimDangChieu()
        {
            using (var db = new CinemaDbContext())
            {
                return db.Phims.Count(p =>
                    !p.NgayKetThuc.HasValue || p.NgayKetThuc >= DateTime.Now);
            }
        }
    }
}
