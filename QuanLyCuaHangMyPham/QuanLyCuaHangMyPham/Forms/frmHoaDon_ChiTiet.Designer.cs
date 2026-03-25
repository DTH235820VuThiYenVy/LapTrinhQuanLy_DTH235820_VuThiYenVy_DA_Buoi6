namespace QuanLyCuaHangMyPham.Forms
{
    partial class frmHoaDon_ChiTiet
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
            groupBox1 = new GroupBox();
            cboPT_ThanhToan = new ComboBox();
            label10 = new Label();
            btnThemKHMoi = new Button();
            cboHoTenKH = new ComboBox();
            cboHoTenNV = new ComboBox();
            dtpNgayLap = new DateTimePicker();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            txtGhiChu = new TextBox();
            txtMaHD = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnXacNhanBan = new Button();
            btnThoat = new Button();
            btnXoa = new Button();
            groupBox2 = new GroupBox();
            label9 = new Label();
            lblTongThanhToan = new Label();
            dgvDSChiTiet = new DataGridView();
            STT = new DataGridViewTextBoxColumn();
            MaSP = new DataGridViewTextBoxColumn();
            TenSP = new DataGridViewTextBoxColumn();
            GiaBan = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            numSoLuong = new NumericUpDown();
            label4 = new Label();
            numGiaBan = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            lblTienGiam = new Label();
            ckbDoiDiem = new CheckBox();
            cboTenSP = new ComboBox();
            label11 = new Label();
            lblTongDiemTichLuy = new Label();
            label14 = new Label();
            btnLuuHD = new Button();
            btnInHD = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDSChiTiet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboPT_ThanhToan);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(btnThemKHMoi);
            groupBox1.Controls.Add(cboHoTenKH);
            groupBox1.Controls.Add(cboHoTenNV);
            groupBox1.Controls.Add(dtpNgayLap);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(txtMaHD);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(3, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1271, 174);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hóa đơn";
            // 
            // cboPT_ThanhToan
            // 
            cboPT_ThanhToan.FormattingEnabled = true;
            cboPT_ThanhToan.Location = new Point(955, 33);
            cboPT_ThanhToan.Name = "cboPT_ThanhToan";
            cboPT_ThanhToan.Size = new Size(270, 31);
            cboPT_ThanhToan.TabIndex = 35;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(817, 37);
            label10.Name = "label10";
            label10.Size = new Size(102, 23);
            label10.TabIndex = 34;
            label10.Text = "Thanh toán:";
            // 
            // btnThemKHMoi
            // 
            btnThemKHMoi.Location = new Point(955, 74);
            btnThemKHMoi.Name = "btnThemKHMoi";
            btnThemKHMoi.Size = new Size(170, 29);
            btnThemKHMoi.TabIndex = 33;
            btnThemKHMoi.Text = "Thêm khách hàng";
            btnThemKHMoi.UseVisualStyleBackColor = true;
            btnThemKHMoi.Click += btnThemKHMoi_Click;
            // 
            // cboHoTenKH
            // 
            cboHoTenKH.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboHoTenKH.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboHoTenKH.FormattingEnabled = true;
            cboHoTenKH.Location = new Point(616, 75);
            cboHoTenKH.Name = "cboHoTenKH";
            cboHoTenKH.Size = new Size(270, 31);
            cboHoTenKH.TabIndex = 32;
            cboHoTenKH.SelectedIndexChanged += cboHoTenKH_SelectedIndexChanged;
            // 
            // cboHoTenNV
            // 
            cboHoTenNV.FormattingEnabled = true;
            cboHoTenNV.Location = new Point(153, 75);
            cboHoTenNV.Name = "cboHoTenNV";
            cboHoTenNV.Size = new Size(270, 31);
            cboHoTenNV.TabIndex = 31;
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.Location = new Point(616, 34);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(149, 30);
            dtpNgayLap.TabIndex = 23;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(476, 38);
            label5.Name = "label5";
            label5.Size = new Size(82, 23);
            label5.TabIndex = 16;
            label5.Text = "Ngày lập:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(478, 79);
            label6.Name = "label6";
            label6.Size = new Size(101, 23);
            label6.TabIndex = 18;
            label6.Text = "Khách hàng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 122);
            label3.Name = "label3";
            label3.Size = new Size(73, 23);
            label3.TabIndex = 12;
            label3.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(153, 122);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(1072, 30);
            txtGhiChu.TabIndex = 13;
            // 
            // txtMaHD
            // 
            txtMaHD.Location = new Point(153, 34);
            txtMaHD.Name = "txtMaHD";
            txtMaHD.Size = new Size(270, 30);
            txtMaHD.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 80);
            label2.Name = "label2";
            label2.Size = new Size(120, 23);
            label2.TabIndex = 8;
            label2.Text = "Nhân viên lập:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 38);
            label1.Name = "label1";
            label1.Size = new Size(103, 23);
            label1.TabIndex = 10;
            label1.Text = "Mã hóa đơn";
            // 
            // btnXacNhanBan
            // 
            btnXacNhanBan.Location = new Point(902, 115);
            btnXacNhanBan.Name = "btnXacNhanBan";
            btnXacNhanBan.Size = new Size(142, 29);
            btnXacNhanBan.TabIndex = 22;
            btnXacNhanBan.Text = "Xác nhận bán";
            btnXacNhanBan.UseVisualStyleBackColor = true;
            btnXacNhanBan.Click += btnXacNhanBan_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(848, 518);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(140, 29);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(1083, 115);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(142, 29);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(lblTongThanhToan);
            groupBox2.Controls.Add(dgvDSChiTiet);
            groupBox2.Controls.Add(numSoLuong);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(numGiaBan);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(lblTienGiam);
            groupBox2.Controls.Add(ckbDoiDiem);
            groupBox2.Controls.Add(btnXacNhanBan);
            groupBox2.Controls.Add(cboTenSP);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(lblTongDiemTichLuy);
            groupBox2.Controls.Add(label14);
            groupBox2.Location = new Point(3, 192);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1271, 320);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hóa đơn";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(325, 93);
            label9.Name = "label9";
            label9.Size = new Size(143, 23);
            label9.TabIndex = 42;
            label9.Text = "Tổng thanh toán:";
            // 
            // lblTongThanhToan
            // 
            lblTongThanhToan.AutoSize = true;
            lblTongThanhToan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongThanhToan.Location = new Point(505, 93);
            lblTongThanhToan.Name = "lblTongThanhToan";
            lblTongThanhToan.Size = new Size(20, 23);
            lblTongThanhToan.TabIndex = 41;
            lblTongThanhToan.Text = "0";
            // 
            // dgvDSChiTiet
            // 
            dgvDSChiTiet.AllowUserToAddRows = false;
            dgvDSChiTiet.AllowUserToDeleteRows = false;
            dgvDSChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDSChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDSChiTiet.Columns.AddRange(new DataGridViewColumn[] { STT, MaSP, TenSP, GiaBan, SoLuong, ThanhTien });
            dgvDSChiTiet.Dock = DockStyle.Bottom;
            dgvDSChiTiet.Location = new Point(3, 174);
            dgvDSChiTiet.MultiSelect = false;
            dgvDSChiTiet.Name = "dgvDSChiTiet";
            dgvDSChiTiet.ReadOnly = true;
            dgvDSChiTiet.RowHeadersWidth = 51;
            dgvDSChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSChiTiet.Size = new Size(1265, 143);
            dgvDSChiTiet.TabIndex = 40;
            dgvDSChiTiet.CellClick += dgvDSChiTiet_CellClick;
            dgvDSChiTiet.RowPostPaint += dgvDSChiTiet_RowPostPaint;
            // 
            // STT
            // 
            STT.DataPropertyName = "STT";
            STT.HeaderText = "STT";
            STT.MinimumWidth = 6;
            STT.Name = "STT";
            STT.ReadOnly = true;
            // 
            // MaSP
            // 
            MaSP.DataPropertyName = "MaSP";
            MaSP.HeaderText = "Mã sản phẩm";
            MaSP.MinimumWidth = 6;
            MaSP.Name = "MaSP";
            MaSP.ReadOnly = true;
            // 
            // TenSP
            // 
            TenSP.DataPropertyName = "TenSP";
            TenSP.HeaderText = "Tên sản phẩm";
            TenSP.MinimumWidth = 6;
            TenSP.Name = "TenSP";
            TenSP.ReadOnly = true;
            // 
            // GiaBan
            // 
            GiaBan.DataPropertyName = "GiaBan";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N0";
            GiaBan.DefaultCellStyle = dataGridViewCellStyle1;
            GiaBan.HeaderText = "Giá bán";
            GiaBan.MinimumWidth = 6;
            GiaBan.Name = "GiaBan";
            GiaBan.ReadOnly = true;
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            SoLuong.DefaultCellStyle = dataGridViewCellStyle2;
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Blue;
            dataGridViewCellStyle3.Format = "N0";
            ThanhTien.DefaultCellStyle = dataGridViewCellStyle3;
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.ReadOnly = true;
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(902, 35);
            numSoLuong.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(150, 30);
            numSoLuong.TabIndex = 39;
            numSoLuong.ThousandsSeparator = true;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(758, 38);
            label4.Name = "label4";
            label4.Size = new Size(116, 23);
            label4.TabIndex = 38;
            label4.Text = "Số lượng bán:";
            // 
            // numGiaBan
            // 
            numGiaBan.Location = new Point(555, 36);
            numGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numGiaBan.Name = "numGiaBan";
            numGiaBan.ReadOnly = true;
            numGiaBan.Size = new Size(150, 30);
            numGiaBan.TabIndex = 37;
            numGiaBan.ThousandsSeparator = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 131);
            label8.Name = "label8";
            label8.Size = new Size(110, 23);
            label8.TabIndex = 36;
            label8.Text = "Số tiền giảm:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 93);
            label7.Name = "label7";
            label7.Size = new Size(156, 23);
            label7.TabIndex = 35;
            label7.Text = "Tổng điểm tích lũy:";
            // 
            // lblTienGiam
            // 
            lblTienGiam.AutoSize = true;
            lblTienGiam.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTienGiam.Location = new Point(185, 131);
            lblTienGiam.Name = "lblTienGiam";
            lblTienGiam.Size = new Size(20, 23);
            lblTienGiam.TabIndex = 34;
            lblTienGiam.Text = "0";
            // 
            // ckbDoiDiem
            // 
            ckbDoiDiem.AutoSize = true;
            ckbDoiDiem.Location = new Point(1124, 44);
            ckbDoiDiem.Name = "ckbDoiDiem";
            ckbDoiDiem.Size = new Size(101, 27);
            ckbDoiDiem.TabIndex = 33;
            ckbDoiDiem.Text = "Đổi điểm";
            ckbDoiDiem.UseVisualStyleBackColor = true;
            ckbDoiDiem.CheckedChanged += ckbDoiDiem_CheckedChanged;
            // 
            // cboTenSP
            // 
            cboTenSP.FormattingEnabled = true;
            cboTenSP.Location = new Point(153, 35);
            cboTenSP.Name = "cboTenSP";
            cboTenSP.Size = new Size(221, 31);
            cboTenSP.TabIndex = 31;
            cboTenSP.SelectionChangeCommitted += cboTenSP_SelectionChangeCommitted;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(417, 38);
            label11.Name = "label11";
            label11.Size = new Size(108, 23);
            label11.TabIndex = 18;
            label11.Text = "Đơn giá bán:";
            // 
            // lblTongDiemTichLuy
            // 
            lblTongDiemTichLuy.AutoSize = true;
            lblTongDiemTichLuy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongDiemTichLuy.Location = new Point(185, 90);
            lblTongDiemTichLuy.Name = "lblTongDiemTichLuy";
            lblTongDiemTichLuy.Size = new Size(20, 23);
            lblTongDiemTichLuy.TabIndex = 12;
            lblTongDiemTichLuy.Text = "0";
            lblTongDiemTichLuy.Click += lblDiemHienCo_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(15, 41);
            label14.Name = "label14";
            label14.Size = new Size(91, 23);
            label14.TabIndex = 8;
            label14.Text = "Sản phẩm:";
            // 
            // btnLuuHD
            // 
            btnLuuHD.Location = new Point(304, 518);
            btnLuuHD.Name = "btnLuuHD";
            btnLuuHD.Size = new Size(140, 29);
            btnLuuHD.TabIndex = 8;
            btnLuuHD.Text = "Lưu hóa đơn";
            btnLuuHD.UseVisualStyleBackColor = true;
            btnLuuHD.Click += btnLuuHD_Click;
            // 
            // btnInHD
            // 
            btnInHD.Location = new Point(568, 518);
            btnInHD.Name = "btnInHD";
            btnInHD.Size = new Size(140, 29);
            btnInHD.TabIndex = 9;
            btnInHD.Text = "In hóa đơn";
            btnInHD.UseVisualStyleBackColor = true;
            // 
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1286, 559);
            Controls.Add(btnInHD);
            Controls.Add(btnLuuHD);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnThoat);
            Font = new Font("Segoe UI", 10F);
            Name = "frmHoaDon_ChiTiet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chi tiết hóa đơn";
            Load += frmHoaDon_ChiTiet_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDSChiTiet).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblTongThanhToan;
        private TextBox txtEmail;
        private ComboBox cboLuongCoBan;
        private DateTimePicker dtpNgayVao;
        private Label lblTienGiam;
        private Label label8;
        private ComboBox cboChucVu;
        private DateTimePicker dtpNgayLap;
        private Button btnXacNhanBan;
        private Button btnThoat;
        private Button btnXoa;
        private Label label5;
        private Label label6;
        private Label label3;
        private TextBox txtSDT;
        private TextBox txtGhiChu;
        private TextBox txtMaHD;
        private TextBox txtHoTenNV;
        private Label label2;
        private Label label1;
        private ComboBox cboHoTenKH;
        private ComboBox cboHoTenNV;
        private TextBox txtHoTenKH;
        private GroupBox groupBox2;
        private ComboBox cboTenSP;
        private Label label11;
        private Label label14;
        private CheckBox ckbDoiDiem;
        private Label lblTongDiemTichLuy;
        private Label label7;
        private Button btnThemKHMoi;
        private NumericUpDown numSoLuong;
        private Label label4;
        private NumericUpDown numGiaBan;
        private Button btnLuuHD;
        private Button btnInHD;
        private DataGridView dgvDSChiTiet;
        private Label label9;
        private ComboBox cboPT_ThanhToan;
        private Label label10;
        private DataGridViewTextBoxColumn STT;
        private DataGridViewTextBoxColumn MaSP;
        private DataGridViewTextBoxColumn TenSP;
        private DataGridViewTextBoxColumn GiaBan;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}