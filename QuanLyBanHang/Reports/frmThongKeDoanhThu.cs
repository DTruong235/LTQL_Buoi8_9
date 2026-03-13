using Microsoft.Reporting.WinForms;
using QuanLyBanHang.Data;

namespace QuanLyBanHang.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {

        QLBHDbContext context = new QLBHDbContext();
        QLBHDataSet.DanhSach_CTHDDataTable danhSach_CTHDDataTable = new QLBHDataSet.DanhSach_CTHDDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            var danhSach_CTHD = context.HoaDon_ChiTiet.Select(r => new DanhSachHoaDon_ChiTiet
            {
                ID = r.ID,
                HoaDonID = r.HoaDonID,
                SanPhamID = r.SanPhamID,
                TenSanPham = r.SanPham.TenSanPham,
                SoLuongBan = r.SoLuongBan,
                DonGiaBan = r.DonGiaBan,
                ThanhTien = r.SoLuongBan * r.DonGiaBan
            }).ToList();
            danhSach_CTHDDataTable.Clear();
            foreach (var row in danhSach_CTHD)
            {
                danhSach_CTHDDataTable.AddDanhSach_CTHDRow(
                    row.ID,
                    row.HoaDonID,
                    row.SanPhamID,
                    row.TenSanPham,
                    row.SoLuongBan,
                    row.DonGiaBan,
                    row.ThanhTien);
            }
            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSach_CTHD";
            reportDataSource.Value = danhSach_CTHDDataTable;
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(reportDataSource);
            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;
            reportViewer.RefreshReport();
        }
    }
}
