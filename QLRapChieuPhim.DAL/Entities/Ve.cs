using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QLRapChieuPhim.DAL.Entities
{
    [Table("Ve")]
    public class Ve
    {
        [Key]
        public int MaVe { get; set; }

        public int MaSuat { get; set; }
        public int MaGhe { get; set; }
        public string TenKhachHang { get; set; }
        public string SDT { get; set; }
        public DateTime NgayBan { get; set; }

        // 💵 Giá niêm yết
        public decimal GiaVe { get; set; }

        // 💰 Giá thực tế sau phụ thu / giảm giá
        public decimal GiaVeThucTe { get; set; }

        public string TrangThai { get; set; }
        public string PhuongThucThanhToan { get; set; }

        // 🔑 FK loại giá
        

        // ====== Navigation ======
        [ForeignKey("MaSuat")]
        public virtual SuatChieu SuatChieu { get; set; }
        [ForeignKey("MaGhe")]
        public virtual Ghe Ghe { get; set; }

        
    }
}
