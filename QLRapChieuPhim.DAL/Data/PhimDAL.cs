using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QLRapChieuPhim.DAL.Data
{
    public class PhimDAL
    {
        public List<Phim> GetAll()
        {
            using (var db = new CinemaDbContext())
            {
                return db.Phims.ToList();
            }
        }

        public void Add(Phim p)
        {
            using (var db = new CinemaDbContext())
            {
                db.Phims.Add(p);
                db.SaveChanges();
            }
        }
    }
}
