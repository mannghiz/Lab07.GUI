namespace Lab07.GUI
{
    partial class Form1
    {
        // Khai báo biến
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuChucNang;
        private System.Windows.Forms.ToolStripMenuItem menuF1;
        private System.Windows.Forms.ToolStripMenuItem menuF2;
        private System.Windows.Forms.ToolStripMenuItem menuReport;

        private System.Windows.Forms.Label lblTieuDe;

        // Khu vực Tìm kiếm
        private System.Windows.Forms.Label lblTieuDeTimKiem; // Label "Thông tin nhân viên" nhỏ
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Button btnTim;

        // Khu vực GroupBox
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSLXN;
        private System.Windows.Forms.TextBox txtSLXN;
        private System.Windows.Forms.Label lblKQ;
        private System.Windows.Forms.RadioButton radAmTinh;
        private System.Windows.Forms.RadioButton radDuongTinh;
        private System.Windows.Forms.Label lblCongTy;
        private System.Windows.Forms.ComboBox cboCongTy;
        private System.Windows.Forms.Button btnCapNhat;

        // Lưới dữ liệu
        private System.Windows.Forms.DataGridView dgvNhanVien;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.menuF1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuF2 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReport = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTieuDeTimKiem = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSLXN = new System.Windows.Forms.Label();
            this.txtSLXN = new System.Windows.Forms.TextBox();
            this.lblKQ = new System.Windows.Forms.Label();
            this.radAmTinh = new System.Windows.Forms.RadioButton();
            this.radDuongTinh = new System.Windows.Forms.RadioButton();
            this.lblCongTy = new System.Windows.Forms.Label();
            this.cboCongTy = new System.Windows.Forms.ComboBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuChucNang});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            //this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // menuChucNang
            // 
            this.menuChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuF1,
            this.menuF2,
            this.menuReport});
            this.menuChucNang.Name = "menuChucNang";
            this.menuChucNang.Size = new System.Drawing.Size(93, 24);
            this.menuChucNang.Text = "Chức năng";
            // 
            // menuF1
            // 
            this.menuF1.Name = "menuF1";
            this.menuF1.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.menuF1.Size = new System.Drawing.Size(323, 26);
            this.menuF1.Text = "Danh Sách NV Dương Tính";
            // 
            // menuF2
            // 
            this.menuF2.Name = "menuF2";
            this.menuF2.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.menuF2.Size = new System.Drawing.Size(323, 26);
            this.menuF2.Text = "Danh Sách Cty đã Test theo Y/C";
            // 
            // menuReport
            // 
            this.menuReport.Name = "menuReport";
            this.menuReport.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.menuReport.Size = new System.Drawing.Size(323, 26);
            this.menuReport.Text = "Xuất Báo cáo";
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.Blue;
            this.lblTieuDe.Location = new System.Drawing.Point(427, 49);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(356, 40);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "Thông tin xét nghiệm";
            // 
            // lblTieuDeTimKiem
            // 
            this.lblTieuDeTimKiem.AutoSize = true;
            this.lblTieuDeTimKiem.Location = new System.Drawing.Point(27, 105);
            this.lblTieuDeTimKiem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDeTimKiem.Name = "lblTieuDeTimKiem";
            this.lblTieuDeTimKiem.Size = new System.Drawing.Size(122, 16);
            this.lblTieuDeTimKiem.TabIndex = 2;
            this.lblTieuDeTimKiem.Text = "Thông tin nhân viên";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(47, 135);
            this.lblID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(88, 16);
            this.lblID.TabIndex = 3;
            this.lblID.Text = "CCCD/CMND";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(153, 132);
            this.txtID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtID.MaxLength = 12;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(185, 22);
            this.txtID.TabIndex = 4;
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(353, 129);
            this.btnTim.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(80, 28);
            this.btnTim.TabIndex = 5;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblHoTen);
            this.grpThongTin.Controls.Add(this.txtHoTen);
            this.grpThongTin.Controls.Add(this.lblSLXN);
            this.grpThongTin.Controls.Add(this.txtSLXN);
            this.grpThongTin.Controls.Add(this.lblKQ);
            this.grpThongTin.Controls.Add(this.radAmTinh);
            this.grpThongTin.Controls.Add(this.radDuongTinh);
            this.grpThongTin.Controls.Add(this.lblCongTy);
            this.grpThongTin.Controls.Add(this.cboCongTy);
            this.grpThongTin.Controls.Add(this.btnCapNhat);
            this.grpThongTin.Enabled = false;
            this.grpThongTin.Location = new System.Drawing.Point(27, 172);
            this.grpThongTin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpThongTin.Size = new System.Drawing.Size(427, 308);
            this.grpThongTin.TabIndex = 6;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin xét nghiệm";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(20, 37);
            this.lblHoTen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(46, 16);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ tên";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(127, 33);
            this.txtHoTen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(279, 22);
            this.txtHoTen.TabIndex = 1;
            // 
            // lblSLXN
            // 
            this.lblSLXN.AutoSize = true;
            this.lblSLXN.Location = new System.Drawing.Point(20, 86);
            this.lblSLXN.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSLXN.Name = "lblSLXN";
            this.lblSLXN.Size = new System.Drawing.Size(41, 16);
            this.lblSLXN.TabIndex = 2;
            this.lblSLXN.Text = "SLXN";
            // 
            // txtSLXN
            // 
            this.txtSLXN.Location = new System.Drawing.Point(127, 82);
            this.txtSLXN.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSLXN.Name = "txtSLXN";
            this.txtSLXN.ReadOnly = true;
            this.txtSLXN.Size = new System.Drawing.Size(65, 22);
            this.txtSLXN.TabIndex = 3;
            this.txtSLXN.Text = "1";
            // 
            // lblKQ
            // 
            this.lblKQ.AutoSize = true;
            this.lblKQ.Location = new System.Drawing.Point(20, 135);
            this.lblKQ.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKQ.Name = "lblKQ";
            this.lblKQ.Size = new System.Drawing.Size(25, 16);
            this.lblKQ.TabIndex = 4;
            this.lblKQ.Text = "KQ";
            // 
            // radAmTinh
            // 
            this.radAmTinh.AutoSize = true;
            this.radAmTinh.Checked = true;
            this.radAmTinh.Location = new System.Drawing.Point(127, 133);
            this.radAmTinh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radAmTinh.Name = "radAmTinh";
            this.radAmTinh.Size = new System.Drawing.Size(77, 20);
            this.radAmTinh.TabIndex = 5;
            this.radAmTinh.TabStop = true;
            this.radAmTinh.Text = "Âm Tính";
            this.radAmTinh.UseVisualStyleBackColor = true;
            // 
            // radDuongTinh
            // 
            this.radDuongTinh.AutoSize = true;
            this.radDuongTinh.Location = new System.Drawing.Point(240, 133);
            this.radDuongTinh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.radDuongTinh.Name = "radDuongTinh";
            this.radDuongTinh.Size = new System.Drawing.Size(97, 20);
            this.radDuongTinh.TabIndex = 6;
            this.radDuongTinh.Text = "Dương Tính";
            this.radDuongTinh.UseVisualStyleBackColor = true;
            // 
            // lblCongTy
            // 
            this.lblCongTy.AutoSize = true;
            this.lblCongTy.Location = new System.Drawing.Point(20, 185);
            this.lblCongTy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCongTy.Name = "lblCongTy";
            this.lblCongTy.Size = new System.Drawing.Size(58, 16);
            this.lblCongTy.TabIndex = 7;
            this.lblCongTy.Text = "Công Ty";
            // 
            // cboCongTy
            // 
            this.cboCongTy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCongTy.FormattingEnabled = true;
            this.cboCongTy.Location = new System.Drawing.Point(127, 181);
            this.cboCongTy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboCongTy.Name = "cboCongTy";
            this.cboCongTy.Size = new System.Drawing.Size(279, 24);
            this.cboCongTy.TabIndex = 8;
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Location = new System.Drawing.Point(127, 234);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(133, 37);
            this.btnCapNhat.TabIndex = 9;
            this.btnCapNhat.Text = "Cập Nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhanVien.Location = new System.Drawing.Point(480, 129);
            this.dgvNhanVien.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.RowHeadersWidth = 51;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.Size = new System.Drawing.Size(667, 351);
            this.dgvNhanVien.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 554);
            this.Controls.Add(this.dgvNhanVien);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.lblTieuDeTimKiem);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý xét nghiệm";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}