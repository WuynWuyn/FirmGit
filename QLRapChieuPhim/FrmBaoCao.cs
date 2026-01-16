using OfficeOpenXml;
using QLRapChieuPhim.DAL.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace QLRapChieuPhim
{
    public partial class FrmBaoCao : Form
    {
        public FrmBaoCao()
        {
            InitializeComponent();
        }

        private void FrmBaoCao_Load(object sender, EventArgs e)
        {
            cboThang.Items.Clear();
            cboNam.Items.Clear();

            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i);

            cboThang.SelectedItem = DateTime.Now.Month;

            for (int i = 2023; i <= 2026; i++)
                cboNam.Items.Add(i);

            cboNam.SelectedItem = DateTime.Now.Year;

            LoadFormBaoCao();
        }
        private void LoadFormBaoCao()
        {
            if (cboThang.SelectedItem == null || cboNam.SelectedItem == null)
                return;

            int thang = (int)cboThang.SelectedItem;
            int nam = (int)cboNam.SelectedItem;

            using (var db = new CinemaDbContext())
            {
                var result = db.Ves
                    .Include(v => v.SuatChieu)
                    .Include(v => v.SuatChieu.Phim)
                    .Where(v => v.SuatChieu.NgayChieu.Month == thang
                             && v.SuatChieu.NgayChieu.Year == nam)
                    .GroupBy(v => v.SuatChieu.MaPhim)
                    .Select(g => new
                    {
                        TenPhim = g.FirstOrDefault().SuatChieu.Phim.TenPhim,
                        SoVe = g.Count(),
                        DoanhThu = g.Sum(v => v.GiaVeThucTe)
                    })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                dgvBaoCao.DataSource = result;

                // ===== VẼ BIỂU ĐỒ =====
                chartDoanhThu.Series.Clear();
                var series = chartDoanhThu.Series.Add("DoanhThu");
                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true;

                foreach (var item in result)
                {
                    series.Points.AddXY(item.TenPhim, item.DoanhThu);
                }
            }
        }
            
        private DataTable LoadBaoCao(int thang, int nam)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("TenPhim", typeof(string));
            dt.Columns.Add("SoVe", typeof(int));
            dt.Columns.Add("DoanhThu", typeof(decimal));

            using (var db = new CinemaDbContext())
            {
                var list = db.SuatChieus
                             .Where(sc => sc.NgayChieu.Month == thang && sc.NgayChieu.Year == nam)
                             .ToList(); // load về C# để xử lý MySQL không hỗ trợ Month/Year trong LINQ

                var result = list
                    .GroupJoin(db.Ves,
                               sc => sc.MaSuat,
                               v => v.MaSuat,
                               (sc, veGroup) => new { sc, VeGroup = veGroup })
                    .GroupBy(x => x.sc.MaPhim)
                    .Select(g => new
                    {
                        TenPhim = db.Phims.FirstOrDefault(p => p.MaPhim == g.Key).TenPhim,
                        SoVe = g.Sum(x => x.VeGroup.Count()),
                        DoanhThu = g.Sum(x => x.VeGroup.Count()) // assuming Ve has GiaVe column
                    }).ToList();

                foreach (var item in result)
                {
                    dt.Rows.Add(item.TenPhim, item.SoVe, item.DoanhThu);
                }
            }

            return dt;
        }
        public static DataTable LINQToDataTable<T>(IEnumerable<T> varlist)
        {
            DataTable dtReturn = new DataTable();

            // column names
            PropertyInfo[] oProps = null;

            if (varlist == null) return dtReturn;

            foreach (T rec in varlist)
            {
                if (oProps == null)
                {
                    oProps = ((Type)rec.GetType()).GetProperties();
                    foreach (PropertyInfo pi in oProps)
                    {
                        Type colType = pi.PropertyType;

                        if ((colType.IsGenericType) && (colType.GetGenericTypeDefinition() == typeof(Nullable<>)))
                            colType = colType.GetGenericArguments()[0];

                        dtReturn.Columns.Add(new DataColumn(pi.Name, colType));
                    }
                }

                DataRow dr = dtReturn.NewRow();
                foreach (PropertyInfo pi in oProps)
                {
                    dr[pi.Name] = pi.GetValue(rec, null) ?? DBNull.Value;
                }
                dtReturn.Rows.Add(dr);
            }
            return dtReturn;
        }
        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadFormBaoCao();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files|*.xlsx";
                saveFileDialog.FileName = "BaoCao.xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                FileInfo fileInfo = new FileInfo(saveFileDialog.FileName);

                // 🔹 Set license **trước khi tạo ExcelPackage**
                OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(fileInfo))
                {
                    var ws = package.Workbook.Worksheets.Add("BaoCao");

                    DataTable dt = (DataTable)dgvBaoCao.DataSource;

                    for (int col = 0; col < dt.Columns.Count; col++)
                    {
                        ws.Cells[1, col + 1].Value = dt.Columns[col].ColumnName;
                        ws.Cells[1, col + 1].Style.Font.Bold = true;
                    }

                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        for (int col = 0; col < dt.Columns.Count; col++)
                        {
                            ws.Cells[row + 2, col + 1].Value = dt.Rows[row][col];
                        }
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    package.Save();
                }

                MessageBox.Show("Xuất Excel thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
