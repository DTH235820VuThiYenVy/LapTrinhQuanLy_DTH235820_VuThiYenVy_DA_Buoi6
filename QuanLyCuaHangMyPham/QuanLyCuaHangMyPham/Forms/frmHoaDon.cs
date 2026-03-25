using ClosedXML.Excel;
using QuanLyCuaHangMyPham.Data;
using QuanLyCuaHangMyPham.TienIch;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace QuanLyCuaHangMyPham.Forms
{
    public partial class frmHoaDon : Form
    {
        private QLCHMPDbContext _context = new QLCHMPDbContext();
        private CoGianGiaoDien _hoTroCoGianForm;
        private string _maHD = "";
        public frmHoaDon()
        {
            InitializeComponent();
            _hoTroCoGianForm = new CoGianGiaoDien(this);
        }
        private void TaiDuLieuLenBang()
        {
            _context = new QLCHMPDbContext();
            dgvDSHoaDon.AutoGenerateColumns = false;

            var hd = _context.HoaDon.Select(r => new DanhSachHoaDon
            {
                MaHD = r.MaHD,
                HoTenNV = r.NhanVien.HoTenNV,
                HoTenKH = r.KhachHang.HoTenKH,
                NgayLap = r.NgayLap,
                GhiChu = r.GhiChu,
                PT_ThanhToan = r.PT_ThanhToan,
                GiamGia = r.GiamGia,
                TongTien = (double?)r.TongTien, // Lấy trực tiếp từ cột TongTien bảng HoaDon 
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            //Đổ vào bảng
            dgvDSHoaDon.DataSource = hd;
        }


        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            TaiDuLieuLenBang();
        }

        private void btnLapHD_Click(object sender, EventArgs e)
        {

            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                TaiDuLieuLenBang();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maHD))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn từ danh sách!", "Thông báo");
                return;
            }
            // Truyền mã hóa đơn cần sửa sang form chi tiết
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(_maHD))
            {
                chiTiet.ShowDialog();
            }

            TaiDuLieuLenBang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maHD))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa từ danh sách!", "Thông báo");
                return;
            }

            DialogResult dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa hóa đơn {_maHD}?\nHành động này sẽ trả lại số lượng sản phẩm vào kho.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    var hd = _context.HoaDon.Find(_maHD);
                    if (hd != null)
                    {
                        // Lấy danh sách chi tiết để hoàn trả tồn kho
                        var listChiTiet = _context.ChiTietHD.Where(ct => ct.MaHD == _maHD).ToList();

                        foreach (var ct in listChiTiet)
                        {
                            // Tìm sản phẩm tương ứng trong kho
                            var sp = _context.SanPham.Find(ct.MaSP);
                            if (sp != null)
                            {
                                sp.SLTon += ct.SoLuong; // Cộng trả lại số lượng khách đã mua vào kho
                            }
                        }

                        // Xóa các chi tiết hóa đơn (Phải xóa chi tiết trước để tránh lỗi khóa ngoại)
                        _context.ChiTietHD.RemoveRange(listChiTiet);

                        // Xóa hóa đơn chính
                        _context.HoaDon.Remove(hd);

                        // Lưu xuống Database
                        _context.SaveChanges();

                        MessageBox.Show("Xóa hóa đơn và hoàn kho thành công!", "Thông báo");

                        // Reset lại biến tạm và nạp lại bảng
                        _maHD = "";
                        TaiDuLieuLenBang();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thực hiện xóa: " + ex.Message, "Lỗi Database");
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDSHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu bấm vào dòng tiêu đề (e.RowIndex < 0) thì bỏ qua
            if (e.RowIndex < 0) return;

            // Kiểm tra nếu bấm đúng vào cột "Xem chi tiết"
            if (dgvDSHoaDon.Columns[e.ColumnIndex].Name == "XemChiTiet")
            {
                var cellValue = dgvDSHoaDon.Rows[e.RowIndex].Cells["MaHD"].Value;

                if (cellValue != null)
                {
                    string maHD = cellValue.ToString();
                    using (frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet(maHD))
                    {
                        frm.ShowDialog();

                        //_Sau khi đóng form chi tiết, nạp lại bảng để cập nhật dữ liệu mới (nếu có sửa)
                        TaiDuLieuLenBang();
                    }
                }
            }
        }

        private void dgvDSHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Bấm vào tiêu đề thì bỏ qua

            // Lấy giá trị của ô thuộc cột "MaHD" ở dòng vừa bấm
            var value = dgvDSHoaDon.Rows[e.RowIndex].Cells["MaHD"].Value;
            if (value != null)
            {
                _maHD = value.ToString(); // Gán vào biến dùng chung của Form
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu Hóa đơn ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "BaoCao_HoaDon_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        // --- SHEET 1: HOADON (Đầy đủ các cột trong Model HoaDon) ---
                        var dsHD = _context.HoaDon.Select(h => new
                        {
                            h.MaHD,
                            h.MaNV,
                            TenNhanVien = h.NhanVien.HoTenNV,
                            h.MaKH,
                            TenKhachHang = h.KhachHang.HoTenKH,
                            h.NgayLap,
                            h.TongTien,
                            h.GiamGia,
                            h.DiemDaDung,  // Cột ẩn
                            h.DiemCongThem, // Cột ẩn
                            h.PT_ThanhToan,
                            h.GhiChu
                        }).ToList();

                        var wsHD = wb.Worksheets.Add("HoaDon");
                        wsHD.Cell(1, 1).InsertTable(dsHD);

                        // --- SHEET 2: HOADON_CHITIET (Đầy đủ các cột trong Model HoaDon_ChiTiet) ---
                        var dsCT = _context.ChiTietHD.Select(ct => new
                        {
                            ct.MaHD,
                            ct.MaSP,
                            TenSanPham = ct.SanPham.TenSP,
                            ct.SoLuong,
                            ct.GiaBan,
                            ct.ThanhTien
                        }).ToList();

                        var wsCT = wb.Worksheets.Add("HoaDon_ChiTiet");
                        wsCT.Cell(1, 1).InsertTable(dsCT);

                        // Căn chỉnh độ rộng và định dạng tiêu đề cho cả 2 sheet
                        foreach (var ws in wb.Worksheets)
                        {
                            ws.Columns().AdjustToContents();
                            var header = ws.Row(1);
                            header.Style.Font.Bold = true;
                            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#2980b9");
                            header.Style.Font.FontColor = XLColor.White;
                        }

                        wb.SaveAs(saveFileDialog.FileName);
                    }
                    MessageBox.Show("Xuất báo cáo 2 sheet đầy đủ thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message);
                }
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Tập tin Excel|*.xlsx;*.xls" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                int countHD = 0, countCT = 0;
                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(ofd.FileName))
                    {
                        // 1. NHẬP SHEET HOADON TRƯỚC
                        var wsHD = workbook.Worksheet("HoaDon");
                        var rowsHD = wsHD.RowsUsed().Skip(1);
                        foreach (var row in rowsHD)
                        {
                            _context = new QLCHMPDbContext(); // Làm mới để tránh lỗi tracking
                            string maHD = row.Cell(1).GetFormattedString().Trim();

                            // Nếu mã hóa đơn chưa tồn tại thì mới thêm
                            if (!_context.HoaDon.Any(h => h.MaHD == maHD))
                            {
                                HoaDon hd = new HoaDon
                                {
                                    MaHD = maHD,
                                    MaNV = row.Cell(2).GetFormattedString().Trim(),
                                    MaKH = row.Cell(4).GetFormattedString().Trim(),
                                    NgayLap = row.Cell(6).GetDateTime(),
                                    TongTien = (decimal)row.Cell(7).GetDouble(),
                                    GiamGia = (decimal)row.Cell(8).GetDouble(),
                                    DiemDaDung = (int)row.Cell(9).GetDouble(),
                                    DiemCongThem = (int)row.Cell(10).GetDouble(),
                                    PT_ThanhToan = row.Cell(11).GetFormattedString().Trim(),
                                    GhiChu = row.Cell(12).GetFormattedString().Trim()
                                };
                                _context.HoaDon.Add(hd);
                                _context.SaveChanges();
                                countHD++;
                            }
                        }

                        // 2. NHẬP SHEET HOADON_CHITIET SAU
                        var wsCT = workbook.Worksheet("HoaDon_ChiTiet");
                        var rowsCT = wsCT.RowsUsed().Skip(1);
                        foreach (var row in rowsCT)
                        {
                            _context = new QLCHMPDbContext();
                            string maHD = row.Cell(1).GetFormattedString().Trim();
                            string maSP = row.Cell(2).GetFormattedString().Trim();

                            // Kiểm tra xem dòng chi tiết này đã tồn tại chưa để tránh trùng khóa chính
                            bool daCo = _context.ChiTietHD.Any(ct => ct.MaHD == maHD && ct.MaSP == maSP);
                            if (!daCo)
                            {
                                HoaDon_ChiTiet ct = new HoaDon_ChiTiet
                                {
                                    MaHD = maHD,
                                    MaSP = maSP,
                                    SoLuong = (int)row.Cell(4).GetDouble(),
                                    GiaBan = (decimal)row.Cell(5).GetDouble(),
                                    ThanhTien = (decimal)row.Cell(6).GetDouble()
                                };
                                _context.ChiTietHD.Add(ct);
                                _context.SaveChanges();
                                countCT++;
                            }
                        }
                    }
                    MessageBox.Show($"Nhập thành công {countHD} hóa đơn và {countCT} dòng chi tiết!", "Hoàn tất");
                    TaiDuLieuLenBang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi nhập: " + ex.Message, "Lỗi định dạng Excel");
                }
            }
        }
    }
}
