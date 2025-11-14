using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Entity;
using BLL;

namespace _8thg11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        #region === FORM LOAD ===
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadChuyenNganh();
            if (cboMaCN.Items.Count > 0)
                cboMaCN.SelectedIndex = 0; // Chọn mặc định
            ConfigureDataGridView();
            LoadSach();
            SetupEvents();
            ResetForm();
            // Caau tab 1 
            txtMaSach.TabIndex = 1;
            txtTuaSach.TabIndex = 0;
            txtTacGỉa.TabIndex = 2;
            txtNamXB.TabIndex = 3;
            txtGia.TabIndex = 4;
            cboMaCN.TabIndex = 5;
            btnnhap.TabIndex = 6;
            btnsua.TabIndex = 7;
            btnxoa.TabIndex = 8;
            btntim.TabIndex = 9;
            btnthoat.TabIndex = 10;
            dgvHienThi.TabIndex = 11;
        }
        #endregion

        #region === CÀI ĐẶT GIAO DIỆN ===
        private void ConfigureDataGridView()
        {
            dgvHienThi.AutoGenerateColumns = false;
            dgvHienThi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHienThi.MultiSelect = false;
            dgvHienThi.ReadOnly = true;
            dgvHienThi.Columns.Clear();

            // THỨ TỰ PHẢI KHỚP VỚI SELECT TRONG DAL
            dgvHienThi.Columns.Add(CreateColumn("MaSach", "Mã Sách", 80));
            dgvHienThi.Columns.Add(CreateColumn("TuaSach", "Tựa Sách", 180));
            dgvHienThi.Columns.Add(CreateColumn("TacGia", "Tác Giả", 120));
            dgvHienThi.Columns.Add(CreateColumn("NamXB", "Năm XB", 80));
            dgvHienThi.Columns.Add(CreateColumn("Gia", "Giá", 100));
            dgvHienThi.Columns.Add(CreateColumn("MaCN", "MaCN", 0)); // ẨN
            dgvHienThi.Columns["MaCN"].Visible = false;
            dgvHienThi.Columns.Add(CreateColumn("TenCN", "Chuyên Ngành", 150));
        }

        private DataGridViewTextBoxColumn CreateColumn(string name, string header, int width)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = name,
                Width = width
            };
        }
        private void SetupEvents()
        {
            cboMaCN.SelectedIndexChanged += cboMaCN_SelectedIndexChanged;
            dgvHienThi.SelectionChanged += dgvHienThi_SelectionChanged;
            dgvHienThi.DataError += dgvHienThi_DataError;

            btnnhap.Click += btnnhap_Click;
            btnsua.Click += btnsua_Click;
            btnxoa.Click += btnxoa_Click;
            btntim.Click += btntim_Click;
            btnthoat.Click += btnthoat_Click;

            // CÂU 2: Enter từ txtMaSach → txtTuaSach
            txtMaSach.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    txtTuaSach.Focus();
                    e.Handled = true;
                }
            };

            // CÂU 2: Enter từ txtTuaSach → txtTacGia (THIẾU → ĐÃ BỔ SUNG)
            txtTuaSach.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    txtTacGỉa.Focus();
                    e.Handled = true;
                }
            };


        }

        private void dgvHienThi_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
        #endregion

        #region === TẢI DỮ LIỆU ===
        private void LoadChuyenNganh()
        {
            var dt = ChuyenNganhBLL.LayDanhSach();
            cboMaCN.DataSource = dt;
            cboMaCN.DisplayMember = "TenCN"; // CÂU 3: Load cboMaCN
            cboMaCN.ValueMember = "MaCN";
        }

        private void LoadSach()
        {
            if (cboMaCN.SelectedValue != null)
            {
                string maCN = cboMaCN.SelectedValue.ToString();
                var dt = SachBLL.LayTheoMaCN(maCN);
                dgvHienThi.DataSource = dt;
            }
        }

        private void cboMaCN_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSach();
            ResetForm(); // CÂU 3: Cập nhật dgv
        }
        #endregion

        #region === CHỌN DÒNG (CÂU 4) ===
        private void dgvHienThi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHienThi.CurrentRow == null || dgvHienThi.CurrentRow.Index < 0)
            {
                ResetForm();
                return;
            }

            var row = dgvHienThi.CurrentRow;

            txtMaSach.Text = SafeGetValue(row, "MaSach");
            txtTuaSach.Text = SafeGetValue(row, "TuaSach");
            txtTacGỉa.Text = SafeGetValue(row, "TacGia");
            txtNamXB.Text = SafeGetValue(row, "NamXB");
            txtGia.Text = SafeGetValue(row, "Gia");

            string maCN = SafeGetValue(row, "MaCN");
            if (!string.IsNullOrEmpty(maCN) && cboMaCN.Items.Count > 0)
            {
                var item = cboMaCN.Items.Cast<DataRowView>()
                    .FirstOrDefault(x => x["MaCN"].ToString() == maCN);
                if (item != null)
                    // Select the actual DataRowView item to avoid ValueMember type-mismatch
                    cboMaCN.SelectedItem = item;
                else
                    cboMaCN.SelectedIndex = -1;
            }

            // Câu 4: An/hiện/khóa nút
            btnnhap.Enabled = false;
            btnsua.Enabled = true;
            btnxoa.Enabled = true;
        }
        #endregion

        #region === THÊM, SỬA, XÓA, TÌM, THOÁT ===
        private void btnnhap_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var sach = new SachEntity
            {
                MaSach = txtMaSach.Text.Trim(),
                TuaSach = txtTuaSach.Text.Trim(),
                TacGia = string.IsNullOrWhiteSpace(txtTacGỉa.Text) ? null : txtTacGỉa.Text.Trim(),
                NamXB = int.Parse(txtNamXB.Text),
                Gia = int.Parse(txtGia.Text),
                MaCN = cboMaCN.SelectedValue.ToString()
            };

            if (SachBLL.Them(sach))
            {
                MessageBox.Show("Thêm thành công!", "Thành công");
                LoadSach();
                ClearInput();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!", "Lỗi");
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var sach = new SachEntity
            {
                MaSach = txtMaSach.Text.Trim(),
                TuaSach = txtTuaSach.Text.Trim(),
                TacGia = string.IsNullOrWhiteSpace(txtTacGỉa.Text) ? null : txtTacGỉa.Text.Trim(),
                NamXB = int.Parse(txtNamXB.Text),
                Gia = int.Parse(txtGia.Text),
                MaCN = cboMaCN.SelectedValue.ToString()
            };

            if (SachBLL.Sua(sach))
            {
                MessageBox.Show("Sửa thành công!", "Thành công");
                LoadSach();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Sửa thất bại!", "Lỗi");
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvHienThi.CurrentRow == null) return;

            string maSach = dgvHienThi.CurrentRow.Cells["MaSach"].Value.ToString();
            if (MessageBox.Show($"Xóa sách '{maSach}'?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (SachBLL.Xoa(maSach))
                {
                    MessageBox.Show("Xóa thành công!", "Thành công");
                    LoadSach();
                    ResetForm();
                }
            }
        }

        private void btntim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTacGỉa.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadSach();
                return;
            }

            string maCN = cboMaCN.SelectedValue?.ToString();
            var dt = SachBLL.TimKiem(tuKhoa, maCN);
            dgvHienThi.DataSource = dt;

            if (dt.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy!", "Thông báo");
        }
        // Câu 1
        private void btnthoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn thoát không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Application.Exit();
        }
        #endregion

        #region === HỖ TRỢ ===
        private string SafeGetValue(DataGridViewRow row, string colName)
        {
            // 1. Kiểm tra row có null không
            if (row == null) return "";

            // 2. Kiểm tra cột có tồn tại trong DataGridView không (dùng Columns)
            if (!dgvHienThi.Columns.Contains(colName)) return "";

            // 3. Lấy cell an toàn
            var cell = row.Cells[colName];

            // 4. Kiểm tra giá trị null hoặc DBNull
            if (cell.Value == null || cell.Value == DBNull.Value) return "";

            // 5. Trả về chuỗi
            return cell.Value.ToString();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text)) { Msg("Mã sách"); return false; }
            if (string.IsNullOrWhiteSpace(txtTuaSach.Text)) { Msg("Tựa sách"); return false; }
            if (!int.TryParse(txtNamXB.Text, out int nam) || nam < 0) { Msg("Năm XB ≥ 0"); return false; }
            if (!int.TryParse(txtGia.Text, out int gia) || gia < 0) { Msg("Giá ≥ 0"); return false; }
            if (cboMaCN.SelectedValue == null) { Msg("Chọn chuyên ngành"); return false; }
            return true;
        }

        private void Msg(string field) => MessageBox.Show($"Vui lòng nhập {field}!", "Lỗi");

        private void ResetForm()
        {
            btnnhap.Enabled = true;
            btnsua.Enabled = false;
            btnxoa.Enabled = false;
            ClearInput();
        }

        private void ClearInput()
        {
            txtMaSach.Clear(); txtTuaSach.Clear(); txtTacGỉa.Clear();
            txtNamXB.Clear(); txtGia.Clear();
            txtMaSach.Focus();
        }
        #endregion
    }
}