using QLRapChieuPhim.DAL.Data;
using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;

namespace QLRapChieuPhim.BLL
{
    public class SuatChieuService
    {
        public List<SuatChieu> LayTatCaLichChieu()
        {
            using (var db = new CinemaDbContext())
            {
                return db.SuatChieus
                         .Include(sc => sc.Phim)
                         .Include(sc => sc.PhongChieu)
                         .ToList();
            }
        }

        // ====== THÊM SUẤT CHIẾU ======
        public void ThemSuatChieu(SuatChieu sc)
        {
            if (sc == null)
                throw new Exception("Suất chiếu không hợp lệ");

            using (var db = new CinemaDbContext())
            {
                db.SuatChieus.Add(sc);
                db.SaveChanges();
            }
        }

        // ====== SỬA SUẤT CHIẾU ======
        public void SuaSuatChieu(SuatChieu sc)
        {
            using (var db = new CinemaDbContext())
            {
                var suat = db.SuatChieus.Find(sc.MaSuat);
                if (suat == null)
                    throw new Exception("Không tìm thấy suất chiếu");

                suat.MaPhim = sc.MaPhim;
                suat.MaPhong = sc.MaPhong;
                suat.GioBatDau = sc.GioBatDau;
                suat.GiaVe = sc.GiaVe;

                db.SaveChanges();
            }
        }

        // ====== XÓA SUẤT CHIẾU ======
        public void XoaSuatChieu(int maSuat)
        {
            using (var db = new CinemaDbContext())
            {
                var sc = db.SuatChieus.Find(maSuat);
                if (sc == null)
                    throw new Exception("Không tìm thấy suất chiếu");

                db.SuatChieus.Remove(sc);
                db.SaveChanges();
            }
        }

        // ====== TRANSACTION: THÊM SUẤT CHIẾU + TẠO VÉ ======
        public void ThemSuatChieuVaVe(SuatChieu sc)
        {
            using (var db = new CinemaDbContext())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    db.SuatChieus.Add(sc);
                    db.SaveChanges();

                    var dsGhe = db.Ghes
                                  .Where(g => g.MaPhong == sc.MaPhong)
                                  .ToList();

                    foreach (var ghe in dsGhe)
                    {
                        db.Ves.Add(new Ve
                        {
                            MaSuat = sc.MaSuat,
                            MaGhe = ghe.MaGhe,
                            TrangThai = "Trống"
                        });
                    }

                    db.SaveChanges();
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

    }
}
