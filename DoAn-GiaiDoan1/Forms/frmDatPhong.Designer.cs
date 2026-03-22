namespace DoAn_GiaiDoan1.Forms
{
    partial class frmDatPhong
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
            btnHuy = new Button();
            groupBox1 = new GroupBox();
            groupBox3 = new GroupBox();
            rdbDaTra = new RadioButton();
            rdbDaDat = new RadioButton();
            rdbDaNhan = new RadioButton();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            dtpBatDau = new DateTimePicker();
            dtpKetThuc = new DateTimePicker();
            dtpNgayDat = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            cbPhong = new ComboBox();
            cbKhachHang = new ComboBox();
            btnSua = new Button();
            btnThoat = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenKhachHang = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            TGBatDau = new DataGridViewTextBoxColumn();
            TGKetThuc = new DataGridViewTextBoxColumn();
            NgayDat = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.White;
            btnHuy.Location = new Point(845, 105);
            btnHuy.Margin = new Padding(4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(114, 34);
            btnHuy.TabIndex = 6;
            btnHuy.Text = "Huỷ bỏ";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(dtpBatDau);
            groupBox1.Controls.Add(dtpKetThuc);
            groupBox1.Controls.Add(dtpNgayDat);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cbPhong);
            groupBox1.Controls.Add(cbKhachHang);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnHuy);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(13, 13);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(967, 237);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Đặt Phòng";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rdbDaTra);
            groupBox3.Controls.Add(rdbDaDat);
            groupBox3.Controls.Add(rdbDaNhan);
            groupBox3.Location = new Point(17, 136);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(339, 94);
            groupBox3.TabIndex = 28;
            groupBox3.TabStop = false;
            groupBox3.Text = "Trạng Thái";
            // 
            // rdbDaTra
            // 
            rdbDaTra.AutoSize = true;
            rdbDaTra.Location = new Point(232, 41);
            rdbDaTra.Name = "rdbDaTra";
            rdbDaTra.Size = new Size(70, 23);
            rdbDaTra.TabIndex = 2;
            rdbDaTra.TabStop = true;
            rdbDaTra.Text = "Đã trả";
            rdbDaTra.UseVisualStyleBackColor = true;
            // 
            // rdbDaDat
            // 
            rdbDaDat.AutoSize = true;
            rdbDaDat.Location = new Point(131, 41);
            rdbDaDat.Name = "rdbDaDat";
            rdbDaDat.Size = new Size(72, 23);
            rdbDaDat.TabIndex = 1;
            rdbDaDat.TabStop = true;
            rdbDaDat.Text = "Đã đặt";
            rdbDaDat.UseVisualStyleBackColor = true;
            // 
            // rdbDaNhan
            // 
            rdbDaNhan.AutoSize = true;
            rdbDaNhan.Location = new Point(29, 41);
            rdbDaNhan.Name = "rdbDaNhan";
            rdbDaNhan.Size = new Size(86, 23);
            rdbDaNhan.TabIndex = 0;
            rdbDaNhan.TabStop = true;
            rdbDaNhan.Text = "Đã nhận";
            rdbDaNhan.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(305, 50);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(159, 19);
            label8.TabIndex = 27;
            label8.Text = "Thời Gian Bắt Đầu(*):";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(305, 94);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(169, 19);
            label7.TabIndex = 26;
            label7.Text = "Thời Gian Kết Thúc (*):";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(363, 142);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(101, 19);
            label6.TabIndex = 25;
            label6.Text = "Ngày Đặt (*):";
            // 
            // dtpBatDau
            // 
            dtpBatDau.Format = DateTimePickerFormat.Time;
            dtpBatDau.Location = new Point(483, 45);
            dtpBatDau.Name = "dtpBatDau";
            dtpBatDau.Size = new Size(200, 26);
            dtpBatDau.TabIndex = 24;
            // 
            // dtpKetThuc
            // 
            dtpKetThuc.Format = DateTimePickerFormat.Time;
            dtpKetThuc.Location = new Point(483, 88);
            dtpKetThuc.Name = "dtpKetThuc";
            dtpKetThuc.Size = new Size(200, 26);
            dtpKetThuc.TabIndex = 23;
            // 
            // dtpNgayDat
            // 
            dtpNgayDat.Format = DateTimePickerFormat.Custom;
            dtpNgayDat.Location = new Point(483, 136);
            dtpNgayDat.Name = "dtpNgayDat";
            dtpNgayDat.Size = new Size(200, 26);
            dtpNgayDat.TabIndex = 22;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 55);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(115, 19);
            label2.TabIndex = 16;
            label2.Text = "Khách Hàng(*):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 95);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(73, 19);
            label1.TabIndex = 15;
            label1.Text = "Phòng(*):";
            // 
            // cbPhong
            // 
            cbPhong.FormattingEnabled = true;
            cbPhong.Location = new Point(139, 87);
            cbPhong.Name = "cbPhong";
            cbPhong.Size = new Size(147, 27);
            cbPhong.TabIndex = 14;
            // 
            // cbKhachHang
            // 
            cbKhachHang.FormattingEnabled = true;
            cbKhachHang.Location = new Point(139, 44);
            cbKhachHang.Name = "cbKhachHang";
            cbKhachHang.Size = new Size(147, 27);
            cbKhachHang.TabIndex = 13;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.White;
            btnSua.Location = new Point(708, 105);
            btnSua.Margin = new Padding(4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(114, 34);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.White;
            btnThoat.Location = new Point(845, 171);
            btnThoat.Margin = new Padding(4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(114, 34);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.Khaki;
            btnLuu.ForeColor = Color.Red;
            btnLuu.Location = new Point(708, 171);
            btnLuu.Margin = new Padding(4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(114, 34);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Khaki;
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(845, 39);
            btnXoa.Margin = new Padding(4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(114, 34);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.White;
            btnThem.Location = new Point(708, 39);
            btnThem.Margin = new Padding(4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(114, 34);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(13, 257);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(967, 294);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách đặt phòng";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, TenKhachHang, TenPhong, TGBatDau, TGKetThuc, NgayDat, TrangThai });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(961, 269);
            dataGridView1.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.Name = "ID";
            // 
            // TenKhachHang
            // 
            TenKhachHang.DataPropertyName = "TenKhachHang";
            TenKhachHang.HeaderText = "Khách Hàng";
            TenKhachHang.Name = "TenKhachHang";
            // 
            // TenPhong
            // 
            TenPhong.DataPropertyName = "TenPhong";
            TenPhong.HeaderText = "Phòng";
            TenPhong.Name = "TenPhong";
            // 
            // TGBatDau
            // 
            TGBatDau.DataPropertyName = "TGBatDau";
            TGBatDau.HeaderText = "TG Bắt Đầu";
            TGBatDau.Name = "TGBatDau";
            // 
            // TGKetThuc
            // 
            TGKetThuc.DataPropertyName = "TGKetThuc";
            TGKetThuc.HeaderText = "TG Kết Thúc";
            TGKetThuc.Name = "TGKetThuc";
            // 
            // NgayDat
            // 
            NgayDat.DataPropertyName = "NgayDat";
            NgayDat.HeaderText = "Ngày Đặt";
            NgayDat.Name = "NgayDat";
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng Thái";
            TrangThai.Name = "TrangThai";
            // 
            // frmDatPhong
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(1029, 570);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frmDatPhong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmDatPhong";
            Load += frmDatPhong_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnHuy;
        private GroupBox groupBox1;
        private Button btnSua;
        private Button btnThoat;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnThem;
        private GroupBox groupBox2;
        private Label label2;
        private Label label1;
        private ComboBox cbPhong;
        private ComboBox cbKhachHang;
        private Label label8;
        private Label label7;
        private Label label6;
        private DateTimePicker dtpBatDau;
        private DateTimePicker dtpKetThuc;
        private DateTimePicker dtpNgayDat;
        private GroupBox groupBox3;
        private RadioButton rdbDaDat;
        private RadioButton rdbDaNhan;
        private RadioButton rdbDaTra;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenKhachHang;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn TGBatDau;
        private DataGridViewTextBoxColumn TGKetThuc;
        private DataGridViewTextBoxColumn NgayDat;
        private DataGridViewTextBoxColumn TrangThai;
    }
}