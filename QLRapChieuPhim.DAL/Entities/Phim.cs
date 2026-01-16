using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QLRapChieuPhim.DAL.Entities
{
    [Table("Phim")]
    public class Phim
    {
        [Key]
        public int MaPhim { get; set; }

        public string TenPhim { get; set; }
        public string TheLoai { get; set; }
        public int ThoiLuong { get; set; }
        public string MoTa { get; set; }
        public DateTime NgayKhoiChieu { get; set; }

        // Quan hệ 1 phim – nhiều suất chiếu
        public DateTime? NgayKetThuc { get; set; }
        public virtual ICollection<SuatChieu> SuatChieus { get; set; }
        public virtual ICollection<DanhGiaPhim> DanhGiaPhims { get; set; }
    }
}
