using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.NetworkInformation;
using System.Text;

namespace QLRapChieuPhim.DAL.Entities
{

    [Table("Ghe")]
    public class Ghe
    {
        [Key]
        public int MaGhe { get; set; }         // Khóa chính
        public int MaPhong { get; set; }       // Khóa ngoại phòng
        public string TenGhe { get; set; }
        public string LoaiGhe { get; set; }
        public bool DaBan { get; set; }
        public virtual PhongChieu Phong { get; set; }
    }
}
