using System;
using System.Linq;
using System.Windows.Forms;
using QLRapChieuPhim.DAL.Data;
using QLRapChieuPhim;
using OfficeOpenXml;
namespace QLRapChieuPhim
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmDangNhap());
            //Application.Run(new FrmMain());
           // Application.Run(new FrmVe());
            //Application.Run(new FrmSuatChieu());
            //Application.Run(new FrmBaoCao());
            //Application.Run(new FrmPhongChieu());
            //Application.Run(new FrmPhim());
        }
    }
}
