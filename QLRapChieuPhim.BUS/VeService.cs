using QLRapChieuPhim.DAL.Data;
using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLRapChieuPhim.BUS
{
    public class VeService
    {
        public List<Ve> LayTatCaVe()
        {
            using (var db = new CinemaDbContext())
            {
                return db.Ves.ToList();
            }
        }

        // ====== THÊM VÉ ======
        public void ThemVe(Ve ve)
        {
            if (ve == null)
                throw new Exception("Vé không hợp lệ");

            using (var db = new CinemaDbContext())
            {
                db.Ves.Add(ve);
                db.SaveChanges();
            }
        }

        // ====== XÓA VÉ ======
        public void XoaVe(int maVe)
        {
            using (var db = new CinemaDbContext())
            {
                var ve = db.Ves.Find(maVe);
                if (ve == null)
                    throw new Exception("Không tìm thấy vé");

                db.Ves.Remove(ve);
                db.SaveChanges();
            }
        }
    }
}
