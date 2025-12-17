using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Lab07.BUS;
using Lab07.DAL;

namespace Lab07.GUI
{
    public partial class Form1 : Form
    {
        private readonly NhanVienBUS bus = new NhanVienBUS();

        public Form1()
        {
            InitializeComponent(); // Gọi hàm vẽ từ file Designer
            DangKySuKien();        // Gán sự kiện click
        }

        // --- ĐĂNG KÝ SỰ KIỆN ---
        private void DangKySuKien()
        {
            this.Load += Form1_Load;
            btnTim.Click += BtnTim_Click;
            btnCapNhat.Click += BtnCapNhat_Click;
            menuF1.Click += MenuF1_Click;
            menuF2.Click += MenuF2_Click;
            menuReport.Click += MenuReport_Click;
            dgvNhanVien.CellClick += DgvNhanVien_CellClick;
        }

        // --- 1. LOAD FORM ---
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCombobox();
                LoadDataGrid(bus.GetListNhanVien());
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void LoadCombobox()
        {
            cboCongTy.DataSource = bus.GetListCongTy();
            cboCongTy.DisplayMember = "TenCty";
            cboCongTy.ValueMember = "MaCty";
        }

        private void LoadDataGrid(List<NHANVIEN> data)
        {
            // Hiển thị Âm Tính / +
            var listHienThi = data.Select(nv => new
            {
                nv.ID,
                nv.HoTen,
                nv.SoLanXN,
                KetQua = (nv.AmTinh == true) ? "Âm Tính" : "+",
                nv.MaCty
            }).ToList();

            dgvNhanVien.DataSource = listHienThi;

            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.Columns["ID"].HeaderText = "CMND/CCCD";
                dgvNhanVien.Columns["HoTen"].HeaderText = "Họ và Tên";
                dgvNhanVien.Columns["SoLanXN"].HeaderText = "Số lần XN";
                dgvNhanVien.Columns["KetQua"].HeaderText = "Kết Quả";
                if (dgvNhanVien.Columns["MaCty"] != null) dgvNhanVien.Columns["MaCty"].Visible = false;
            }
        }

        // --- 2. NÚT TÌM (Logic tăng SLXN) ---
        private void BtnTim_Click(object sender, EventArgs e)
        {
            string id = txtID.Text.Trim();
            // Validate
            if (id.Length != 9 && id.Length != 12) { MessageBox.Show("Vui lòng nhập CCCD/CMND (9 hoặc 12 số)."); return; }
            long check;
            if (!long.TryParse(id, out check)) { MessageBox.Show("ID chỉ là các kí tự số."); return; }

            NHANVIEN nv = bus.FindNhanVien(id);
            grpThongTin.Enabled = true; // Mở khóa

            if (nv == null) // CHƯA CÓ -> NHẬP MỚI
            {
                txtHoTen.Text = "";
                txtSLXN.Text = "1"; // Mặc định lần đầu là 1
                radAmTinh.Checked = true;
                if (cboCongTy.Items.Count > 0) cboCongTy.SelectedIndex = 0;
                txtHoTen.Focus();
            }
            else // ĐÃ CÓ -> LOAD CŨ VÀ TĂNG SLXN
            {
                txtHoTen.Text = nv.HoTen;

                // QUAN TRỌNG: Tự động cộng thêm 1 vào số lần cũ
                txtSLXN.Text = (nv.SoLanXN + 1).ToString();

                if (nv.AmTinh == true) radAmTinh.Checked = true; else radDuongTinh.Checked = true;
                cboCongTy.SelectedValue = nv.MaCty;
            }
        }

        // --- 3. NÚT CẬP NHẬT (Sửa lỗi không lưu SLXN) ---
        private void BtnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtHoTen.Text)) { MessageBox.Show("Vui lòng nhập họ tên."); return; }

            NHANVIEN nv = new NHANVIEN();
            nv.ID = txtID.Text;
            nv.HoTen = txtHoTen.Text;

            // --- SỬA LỖI Ở ĐÂY: Lấy giá trị từ TextBox gán vào biến ---
            int slxn = 1;
            int.TryParse(txtSLXN.Text, out slxn);
            nv.SoLanXN = slxn;
            // ---------------------------------------------------------

            nv.AmTinh = radAmTinh.Checked;
            nv.MaCty = cboCongTy.SelectedValue.ToString();

            // Kiểm tra ID để biết Thêm hay Sửa
            if (bus.FindNhanVien(nv.ID) == null)
            {
                bus.AddNhanVien(nv);
                MessageBox.Show("Thêm mới thành công!");
            }
            else
            {
                bus.UpdateNhanVien(nv);
                MessageBox.Show("Cập nhật thành công!");
            }

            // Reset Form sau khi lưu
            LoadDataGrid(bus.GetListNhanVien());
            grpThongTin.Enabled = false;
            txtID.Text = ""; txtHoTen.Text = ""; txtSLXN.Text = "";
            radAmTinh.Checked = true;
        }

        // --- 4. MENU F1 ---
        private void MenuF1_Click(object sender, EventArgs e)
        {
            var list = bus.GetListNhanVien().Where(x => x.AmTinh == false).ToList();
            LoadDataGrid(list);
        }

        // --- 5. MENU F2 (Logic đếm số lượng) ---
        private void MenuF2_Click(object sender, EventArgs e)
        {
            var listCty = bus.GetListCongTy();
            var listNV = bus.GetListNhanVien();
            string msg = "Các Cty đã test đủ Y/C:\n";
            int count = 0;

            foreach (var c in listCty)
            {
                // Đếm số nhân viên của cty này trong danh sách đã test
                int daTest = listNV.Count(n => n.MaCty == c.MaCty);

                if (daTest >= c.SLNV)
                {
                    count++;
                    msg += $"{count}. {c.TenCty} (Yêu cầu: {c.SLNV} - Đã test: {daTest})\n";
                }
            }
            if (count == 0) msg = "Chưa có cty nào đủ yêu cầu.";
            MessageBox.Show(msg);
        }

        private void MenuReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Report cần file .rdlc.");
        }

        private void DgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvNhanVien.Rows[e.RowIndex].Cells["ID"].Value != null)
            {
                string id = dgvNhanVien.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                NHANVIEN nv = bus.FindNhanVien(id);
                if (nv != null)
                {
                    txtID.Text = nv.ID;
                    txtHoTen.Text = nv.HoTen;
                    txtSLXN.Text = nv.SoLanXN.ToString();
                    if (nv.AmTinh == true) radAmTinh.Checked = true; else radDuongTinh.Checked = true;
                    cboCongTy.SelectedValue = nv.MaCty;
                    grpThongTin.Enabled = true;
                }
            }
        }
    }
}