namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmHoaDon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            dgvDSHoaDon = new DataGridView();
            MaHD = new DataGridViewTextBoxColumn();
            HoTenNV = new DataGridViewTextBoxColumn();
            HoTenKH = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            GiamGia = new DataGridViewTextBoxColumn();
            PT_ThanhToan = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            XemChiTiet = new DataGridViewLinkColumn();
            btnLapHD = new Button();
            btnInHD = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            btnTimKiem = new Button();
            btnXuat = new Button();
            btnNhap = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDSHoaDon).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvDSHoaDon);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1377, 429);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách hóa đơn";
            // 
            // dgvDSHoaDon
            // 
            dgvDSHoaDon.AllowUserToAddRows = false;
            dgvDSHoaDon.AllowUserToDeleteRows = false;
            dgvDSHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDSHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDSHoaDon.Columns.AddRange(new DataGridViewColumn[] { MaHD, HoTenNV, HoTenKH, NgayLap, TongTien, GiamGia, PT_ThanhToan, GhiChu, XemChiTiet });
            dgvDSHoaDon.Dock = DockStyle.Fill;
            dgvDSHoaDon.Location = new Point(3, 26);
            dgvDSHoaDon.MultiSelect = false;
            dgvDSHoaDon.Name = "dgvDSHoaDon";
            dgvDSHoaDon.ReadOnly = true;
            dgvDSHoaDon.RowHeadersWidth = 51;
            dgvDSHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSHoaDon.Size = new Size(1371, 400);
            dgvDSHoaDon.TabIndex = 0;
            dgvDSHoaDon.CellClick += dgvDSHoaDon_CellClick;
            dgvDSHoaDon.CellContentClick += dgvDSHoaDon_CellContentClick;
            // 
            // MaHD
            // 
            MaHD.DataPropertyName = "MaHD";
            MaHD.HeaderText = "Mã hóa đơn";
            MaHD.MinimumWidth = 6;
            MaHD.Name = "MaHD";
            MaHD.ReadOnly = true;
            // 
            // HoTenNV
            // 
            HoTenNV.DataPropertyName = "HoTenNV";
            HoTenNV.HeaderText = "Nhân viên";
            HoTenNV.MinimumWidth = 6;
            HoTenNV.Name = "HoTenNV";
            HoTenNV.ReadOnly = true;
            // 
            // HoTenKH
            // 
            HoTenKH.DataPropertyName = "HoTenKH";
            HoTenKH.HeaderText = "Khách hàng";
            HoTenKH.MinimumWidth = 6;
            HoTenKH.Name = "HoTenKH";
            HoTenKH.ReadOnly = true;
            // 
            // NgayLap
            // 
            NgayLap.DataPropertyName = "NgayLap";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Format = "dd/MM/yyyy";
            NgayLap.DefaultCellStyle = dataGridViewCellStyle1;
            NgayLap.HeaderText = "Ngày lập";
            NgayLap.MinimumWidth = 6;
            NgayLap.Name = "NgayLap";
            NgayLap.ReadOnly = true;
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Blue;
            dataGridViewCellStyle2.Format = "N0";
            TongTien.DefaultCellStyle = dataGridViewCellStyle2;
            TongTien.HeaderText = "Tổng tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            TongTien.ReadOnly = true;
            // 
            // GiamGia
            // 
            GiamGia.DataPropertyName = "GiamGia";
            dataGridViewCellStyle3.Format = "N0";
            GiamGia.DefaultCellStyle = dataGridViewCellStyle3;
            GiamGia.HeaderText = "Giảm giá";
            GiamGia.MinimumWidth = 6;
            GiamGia.Name = "GiamGia";
            GiamGia.ReadOnly = true;
            // 
            // PT_ThanhToan
            // 
            PT_ThanhToan.DataPropertyName = "PT_ThanhToan";
            PT_ThanhToan.HeaderText = "Phương thức thanh toán";
            PT_ThanhToan.MinimumWidth = 6;
            PT_ThanhToan.Name = "PT_ThanhToan";
            PT_ThanhToan.ReadOnly = true;
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            GhiChu.ReadOnly = true;
            // 
            // XemChiTiet
            // 
            XemChiTiet.DataPropertyName = "XemChiTiet";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            XemChiTiet.DefaultCellStyle = dataGridViewCellStyle4;
            XemChiTiet.HeaderText = "Chi tiết";
            XemChiTiet.MinimumWidth = 6;
            XemChiTiet.Name = "XemChiTiet";
            XemChiTiet.ReadOnly = true;
            XemChiTiet.Resizable = DataGridViewTriState.True;
            XemChiTiet.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // btnLapHD
            // 
            btnLapHD.Location = new Point(12, 449);
            btnLapHD.Name = "btnLapHD";
            btnLapHD.Size = new Size(167, 29);
            btnLapHD.TabIndex = 1;
            btnLapHD.Text = "Lập hóa đơn mới..";
            btnLapHD.UseVisualStyleBackColor = true;
            btnLapHD.Click += btnLapHD_Click;
            // 
            // btnInHD
            // 
            btnInHD.Font = new Font("Segoe UI", 10F);
            btnInHD.Location = new Point(223, 449);
            btnInHD.Name = "btnInHD";
            btnInHD.Size = new Size(132, 29);
            btnInHD.TabIndex = 2;
            btnInHD.Text = "In hóa đơn";
            btnInHD.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(400, 449);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(132, 29);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(582, 449);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(132, 29);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(760, 449);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(132, 29);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(933, 449);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(132, 29);
            btnTimKiem.TabIndex = 6;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(1092, 449);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(132, 29);
            btnXuat.TabIndex = 7;
            btnXuat.Text = "Xuất Excel";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(1233, 449);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(132, 29);
            btnNhap.TabIndex = 8;
            btnNhap.Text = " Nhập Excel";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // frmHoaDon
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1377, 490);
            Controls.Add(btnNhap);
            Controls.Add(btnXuat);
            Controls.Add(btnTimKiem);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnInHD);
            Controls.Add(btnLapHD);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 10F);
            Name = "frmHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa đơn";
            Load += frmHoaDon_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDSHoaDon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvDSHoaDon;
        private Button btnLapHD;
        private Button btnInHD;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private Button btnTimKiem;
        private Button btnXuat;
        private DataGridViewTextBoxColumn MaHD;
        private DataGridViewTextBoxColumn HoTenNV;
        private DataGridViewTextBoxColumn HoTenKH;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewTextBoxColumn TongTien;
        private DataGridViewTextBoxColumn GiamGia;
        private DataGridViewTextBoxColumn PT_ThanhToan;
        private DataGridViewTextBoxColumn GhiChu;
        private DataGridViewLinkColumn XemChiTiet;
        private Button btnNhap;
    }
}