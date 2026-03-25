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

namespace QuanLyCuaHangMyPham.Forms
{
    public partial class frmHangSanXuat : Form
    {
        private QLCHMPDbContext _context = new QLCHMPDbContext();
        private bool _xuLyThem = false;
        private string _maHSX; // Dùng để lưu mã Loại SP khi Sửa/Xóa
        private CoGianGiaoDien _hoTroCoGianForm;
        public frmHangSanXuat()
        {
            InitializeComponent();
            _hoTroCoGianForm = new CoGianGiaoDien(this);
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            txtTenHSX.Enabled = giaTri;
            txtMaHSX.Enabled = false; // Mã loại tự sinh, không dc sửa
            txtXuatXu.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void TaiDuLieuLenBang()
        {
            try
            {
                // 1. Lấy danh sách Loại sản phẩm từ CSDL 
                List<HangSanXuat> hsx = _context.HangSanXuat.ToList();

                // 2. Thiết lập BindingSource để đồng bộ hóa dữ liệu 
                BindingSource bindingSource = new BindingSource();
                bindingSource.DataSource = hsx;

                // 3. Xóa các liên kết cũ để tránh lỗi chồng chéo 
                txtMaHSX.DataBindings.Clear();
                txtTenHSX.DataBindings.Clear();
                txtXuatXu.DataBindings.Clear();

                // 4. Thiết lập DataBindings cho các TextBox 
                txtMaHSX.DataBindings.Add("Text", bindingSource, "MaHSX", false, DataSourceUpdateMode.Never);
                txtTenHSX.DataBindings.Add("Text", bindingSource, "TenHSX", false, DataSourceUpdateMode.Never);
                txtXuatXu.DataBindings.Add("Text", bindingSource, "XuatXu", false, DataSourceUpdateMode.Never);

                // 5. Đổ dữ liệu lên lưới hiển thị
                dgvHSX.DataSource = bindingSource;
                BatTatChucNang(false);
                // Gọi hàm BatTatChucNang(false) để đưa các ô nhập liệu về trạng thái đóng

                // Nếu danh sách rỗng (count == 0) thì khóa nút Xóa và Sửa
                bool coDuLieu = hsx.Count > 0;
                btnXoa.Enabled = coDuLieu;
                btnSua.Enabled = coDuLieu;
                btnXuat.Enabled = coDuLieu;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối với Cơ sở dữ liệu! Vui lòng kiểm tra lại SQL Server.\nChi tiết: " + ex.Message,
                                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void frmHangSanXuat_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            TaiDuLieuLenBang();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _xuLyThem = true;
            BatTatChucNang(true);
            txtTenHSX.Clear();
            txtXuatXu.Clear();
            txtTenHSX.Focus();


            var dsMa = _context.HangSanXuat.Select(c => c.MaHSX).ToList();
            txtMaHSX.Text = SinhMaTuDong.TuSinhMa(dsMa, "MaHSX", "HSX", 3);
            txtMaHSX.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHSX.CurrentRow == null) return;
            _xuLyThem = false;
            BatTatChucNang(true);
            _maHSX = Convert.ToString(dgvHSX.CurrentRow.Cells["MaHSX"].Value); // Lấy mã để sửa
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHSX.Text))
            {
                MessageBox.Show("Vui lòng nhập tên hãng sản xuất!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_xuLyThem) // Trường hợp thêm mới 
            {
                HangSanXuat hsx = new HangSanXuat
                {
                    TenHSX = txtTenHSX.Text,
                    MaHSX = txtMaHSX.Text,
                    XuatXu = txtXuatXu.Text
                };
                _context.HangSanXuat.Add(hsx);
            }
            else // Trường hợp sửa 
            {
                var hsx = _context.HangSanXuat.Find(_maHSX);
                if (hsx != null)
                {
                    hsx.TenHSX = txtTenHSX.Text;
                    hsx.XuatXu = txtXuatXu.Text;
                    _context.HangSanXuat.Update(hsx);
                }
            }
            _context.SaveChanges();
            TaiDuLieuLenBang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHSX.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa hãng sản xuất này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _maHSX = Convert.ToString(dgvHSX.CurrentRow.Cells["MaHSX"].Value);
                var hsx = _context.HangSanXuat.Find(_maHSX);
                if (hsx != null)
                {
                    _context.HangSanXuat.Remove(hsx);
                    _context.SaveChanges();
                    TaiDuLieuLenBang();
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show("Bạn chắc chắn muốn hủy bỏ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ketQua == DialogResult.Yes)
            {
                _xuLyThem = false;
                TaiDuLieuLenBang();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult thoat = MessageBox.Show("Bạn chắc chắn muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (thoat == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu Hãng sản xuất từ Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xlsx;*.xls";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                int thanhCong = 0;
                int dongLoi = 0;
                StringBuilder chiTietLoi = new StringBuilder();

                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        var rows = worksheet.RowsUsed().Skip(1); // Bỏ qua dòng tiêu đề

                        foreach (var row in rows)
                        {
                            try
                            {
                                string tenHSX = row.Cell(2).Value.ToString().Trim();
                                // Cột C (3) là Xuất Xứ
                                string xuatXu = row.Cell(3).Value.ToString().Trim();

                                if (string.IsNullOrEmpty(tenHSX)) throw new Exception("Tên hãng bị trống.");

                                // 1. Kiểm tra trùng tên trong Database để tránh thêm rác
                                var trungTen = _context.HangSanXuat.FirstOrDefault(h => h.TenHSX == tenHSX);
                                if (trungTen != null) throw new Exception($"Hãng '{tenHSX}' đã tồn tại trong hệ thống.");

                                var dsMa = _context.HangSanXuat.Select(c => c.MaHSX).ToList();
                                string maMoi = SinhMaTuDong.TuSinhMa(dsMa, "MaHSX", "HSX", 3);

                                // 3. Tạo đối tượng và thêm vào CSDL
                                HangSanXuat hsx = new HangSanXuat
                                {
                                    MaHSX = maMoi,
                                    TenHSX = tenHSX,
                                    XuatXu = xuatXu
                                };

                                _context.HangSanXuat.Add(hsx);
                                _context.SaveChanges();
                                thanhCong++;
                            }
                            catch (Exception ex)
                            {
                                dongLoi++;
                                chiTietLoi.AppendLine($"- Dòng {row.RowNumber()}: {ex.Message}");
                            }
                        }
                    }

                    string thongBao = $"Nhập hoàn tất!\n- Thành công: {thanhCong} dòng.\n- Lỗi: {dongLoi} dòng.";
                    if (dongLoi > 0) thongBao += "\n\nChi tiết:\n" + chiTietLoi.ToString();

                    MessageBox.Show(thongBao, "Kết quả Import", MessageBoxButtons.OK,
                                    dongLoi > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                    TaiDuLieuLenBang(); // Load lại GridView cho Vy thấy
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách Hãng sản xuất ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "HangSanXuat_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("Mã Hãng", typeof(string));
                    table.Columns.Add("Tên Hãng Sản Xuất", typeof(string));
                    table.Columns.Add("Xuất Xứ", typeof(string));

                    var danhSach = _context.HangSanXuat.ToList();
                    if (danhSach.Count == 0)
                    {
                        MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                        return;
                    }

                    foreach (var item in danhSach)
                    {
                        table.Rows.Add(item.MaHSX, item.TenHSX, item.XuatXu);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "HangSanXuat");
                        sheet.Columns().AdjustToContents(); // Tự căn chỉnh cột cho đẹp
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Xuất file thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi hệ thống");
                }
            }
        }
    }
}
