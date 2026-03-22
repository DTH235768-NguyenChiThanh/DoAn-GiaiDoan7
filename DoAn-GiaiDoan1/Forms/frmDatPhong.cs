using DoAn_GiaiDoan1.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn_GiaiDoan1.Forms
{
    public partial class frmDatPhong : Form
    {
        public frmDatPhong()
        {
            InitializeComponent();
        }
        QLQKOKDbContext context = new QLQKOKDbContext();
        bool xuLyThem = false;
        int id;


        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            cbKhachHang.Enabled = giaTri;
            cbPhong.Enabled = giaTri;
            dtpBatDau.Enabled = giaTri;
            dtpKetThuc.Enabled = giaTri;
        }

        public void LayKhachHang()
        {
            cbKhachHang.DataSource = context.KhachHang.ToList();
            cbKhachHang.ValueMember = "ID";
            cbKhachHang.DisplayMember = "TenKH";
        }

        public void LayPhong()
        {
            cbPhong.DataSource = context.Phong.Where(p => p.TrangThai == "Trống").ToList();
            cbPhong.ValueMember = "ID";
            cbPhong.DisplayMember = "TenPhong";
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbKhachHang.SelectedValue == null
                || cbPhong.SelectedValue == null
                || !int.TryParse(cbKhachHang.SelectedValue.ToString(), out _)
                || !int.TryParse(cbPhong.SelectedValue.ToString(), out _))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng và phòng hợp lệ!", "Lỗi");
                    return;
                }

            string trangThai = rdbDaDat.Checked ? "Đã đặt" : rdbDaNhan.Checked ? "Đã nhận" : "Đã trả";

            if (xuLyThem)
            {
                DatPhong dp = new DatPhong();

                dp.KhachHangID = (int)cbKhachHang.SelectedValue;
                dp.PhongID = (int)cbPhong.SelectedValue;
                dp.TGBatDau = dtpBatDau.Value;
                dp.TGKetThuc = dtpKetThuc.Value;
                dp.NgayDat = dtpNgayDat.Value;
                dp.TrangThai = trangThai;

                context.DatPhong.Add(dp);
            }
            else
            {
                DatPhong dp = context.DatPhong.Find(id);

                if (dp != null)
                {
                    dp.KhachHangID = (int)cbKhachHang.SelectedValue;
                    dp.PhongID = (int)cbPhong.SelectedValue;
                    dp.TGBatDau = dtpBatDau.Value;
                    dp.TGKetThuc = dtpKetThuc.Value;
                    dp.NgayDat = dtpNgayDat.Value;
                    dp.TrangThai = trangThai;

                    context.DatPhong.Update(dp);
                }
            }
            int idPhong = (int)cbPhong.SelectedValue;
            Phong p = context.Phong.Find(idPhong);

            if (p != null)
            {
                if (trangThai == "Đã nhận")
                {
                    p.TrangThai = "Đang dùng";
                }
                else if (trangThai == "Đã trả")
                {
                    p.TrangThai = "Trống";
                }
                context.Phong.Update(p);
            }
            context.SaveChanges();
            MessageBox.Show("Lưu thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

            frmDatPhong_Load(sender, e);
        }

        private void frmDatPhong_Load(object sender, EventArgs e)
        {
            LayKhachHang();
            LayPhong();
            //cbKhachHang.SelectedIndex = -1;
            //cbPhong.SelectedIndex = -1;
            BatTatChucNang(false);
            dataGridView1.AutoGenerateColumns = false;

            List<DanhSachDatPhong> dp = new List<DanhSachDatPhong>();
            dp = context.DatPhong.Select(r => new DanhSachDatPhong
            {
                ID = r.ID,
                KhachHangID = r.KhachHangID,
                PhongID = r.PhongID,
                TenKhachHang = r.KhachHang.TenKH,
                TenPhong = r.Phong.TenPhong,
                TGBatDau = r.TGBatDau,
                TGKetThuc = r.TGKetThuc,
                NgayDat = r.NgayDat,
                TrangThai = r.TrangThai
            }).ToList();


            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = dp;

            cbKhachHang.DataBindings.Clear();
            cbKhachHang.DataBindings.Add("SelectedValue", bindingSource, "KhachHangID", false, DataSourceUpdateMode.Never);
            cbPhong.DataBindings.Clear();
            cbPhong.DataBindings.Add("SelectedValue", bindingSource, "PhongID", false, DataSourceUpdateMode.Never);

            dtpBatDau.DataBindings.Clear();
            dtpBatDau.DataBindings.Add("Value", bindingSource, "TGBatDau", false, DataSourceUpdateMode.Never);
            dtpKetThuc.DataBindings.Clear();
            dtpKetThuc.DataBindings.Add("Value", bindingSource, "TGKetThuc", false, DataSourceUpdateMode.Never);
            dtpNgayDat.DataBindings.Clear();
            dtpNgayDat.DataBindings.Add("Value", bindingSource, "NgayDat", false, DataSourceUpdateMode.Never);

            bindingSource.CurrentChanged += (s, ev) =>
            {
                if (bindingSource.Current is DanhSachDatPhong current)
                {
                    rdbDaDat.Checked = current.TrangThai == "Đã đặt";
                    rdbDaNhan.Checked = current.TrangThai == "Đã nhận";
                    rdbDaTra.Checked = current.TrangThai == "Đã trả";
                }
            };
            dataGridView1.DataSource = bindingSource;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cbKhachHang.SelectedIndex = -1;
            cbPhong.SelectedIndex = -1;
            dtpBatDau.Value = DateTime.Now;
            dtpKetThuc.Value = DateTime.Now;
            dtpNgayDat.Value = DateTime.Now;
            rdbDaDat.Checked = true;

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value.ToString());
                DatPhong dp = context.DatPhong.Find(id);
                if (dp != null)
                {
                    context.DatPhong.Remove(dp);
                }
                context.SaveChanges();
                frmDatPhong_Load(sender, e);
            }

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            frmDatPhong_Load(sender, e);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

                DatPhong dp = context.DatPhong.Find(id);

                cbKhachHang.SelectedValue = dp.KhachHangID;
                cbPhong.SelectedValue = dp.PhongID;
                dtpBatDau.Value = dp.TGBatDau;
                dtpKetThuc.Value = dp.TGKetThuc;
                dtpNgayDat.Value = dp.NgayDat;

                rdbDaDat.Checked = dp.TrangThai == "Đã đặt";
                rdbDaNhan.Checked = dp.TrangThai == "Đã nhận";
                rdbDaTra.Checked = dp.TrangThai == "Đã trả";
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
