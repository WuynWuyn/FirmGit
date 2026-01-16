using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyRapChieuPhim.DAL.Entities
{
    [Table("KhachHang")]
    public class KhachHang
    {
        [Key]
        public int MaKH { get; set; }

        public string TenKH { get; set; }
        public string DienThoai { get; set; }
        public string Email { get; set; }

        // 1 khách hàng – nhiều vé
        public virtual ICollection<Ve> Ves { get; set; }
        public virtual ICollection<DanhGiaPhim> DanhGiaPhims { get; set; }
    }
}
