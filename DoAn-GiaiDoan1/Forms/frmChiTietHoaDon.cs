using DoAn_GiaiDoan1.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel.DataAnnotations.Schema;
namespace DoAn_GiaiDoan1.Forms
{
    public partial class frmChiTietHoaDon : Form
    {
        public frmChiTietHoaDon(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;
        }
        QLQKOKDbContext context = new QLQKOKDbContext();
        int id;
        BindingList<DanhSachChiTietHoaDon> chiTietHoaDon = new BindingList<DanhSachChiTietHoaDon>();

        public void LayNhanVien()
        {
            cbNhanVien.DataSource = context.NhanVien.ToList();
            cbNhanVien.ValueMember = "ID";
            cbNhanVien.DisplayMember = "TenNV";
        }
        public void LayKhachHang()
        {
            cbKhachHang.DataSource = context.KhachHang.ToList();
            cbKhachHang.ValueMember = "ID";
            cbKhachHang.DisplayMember = "TenKH";
        }
        public void LayTenPhong()
        {
            cbTenPhong.DataSource = context.Phong.ToList();
            cbTenPhong.ValueMember = "ID";
            cbTenPhong.DisplayMember = "TenPhong";
        }

        public void LayDichVu()
        {
            cbDichVu.DataSource = context.DichVu.ToList();
            cbDichVu.ValueMember = "ID";
            cbDichVu.DisplayMember = "TenDV";
        }
        public void BatTatChucNang()
        {
            if (id == 0 && dataGridView1.Rows.Count > 0)
            {
                cbDichVu.Text = "";
                cbNhanVien.Text = "";
                cbKhachHang.Text = "";
                cbTenPhong.Text = "";
            }

            btnLuu.Enabled = dataGridView1.Rows.Count > 0;
            btnXoa.Enabled = dataGridView1.Rows.Count > 0;

        }
        private void frmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            LayDichVu();
            LayKhachHang();
            LayNhanVien();
            LayTenPhong();

            dataGridView1.AutoGenerateColumns = false;

            if (id != 0)
            {
                var hoaDon = context.HoaDon.Where(r => r.ID == id).SingleOrDefault();
                cbNhanVien.SelectedValue = hoaDon.NVID;
                cbKhachHang.SelectedValue = hoaDon.KHID;
                cbTenPhong.SelectedValue = hoaDon.PhongID;


                var ct = context.ChiTietHoaDon.Where(r => r.ID == id).Select(r => new DanhSachChiTietHoaDon
                {
                    ID = r.ID,
                    HoaDonID = r.HoaDonID,
                    DVID = r.DVID,
                    TenDV = r.DichVu.TenDV,
                    DonGia = r.DonGia,
                    // ThanhTien = (r.GioRa - r.GioVao).TotalHours * r.DonGia,
                    GioVao = r.GioVao,
                    GioRa = r.GioRa
                }).ToList();
                chiTietHoaDon = new BindingList<DanhSachChiTietHoaDon>(ct);
            }
            dataGridView1.DataSource = chiTietHoaDon;
            BatTatChucNang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int maDichVu = Convert.ToInt32(dataGridView1.CurrentRow.Cells["DVID"].Value.ToString());
            var chiTiet = chiTietHoaDon.FirstOrDefault(x => x.DVID == maDichVu);
            if (chiTiet != null)
            {
                chiTietHoaDon.Remove(chiTiet);
            }
            BatTatChucNang();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbKhachHang.Text))
                MessageBox.Show("Vui lòng chọn khách hàng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cbNhanVien.Text))
                MessageBox.Show("Vui lòng chọn nhân viên lập", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cbTenPhong.Text))
                MessageBox.Show("Vui lòng chọn phòng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (id != 0)
                {
                    HoaDon hd = context.HoaDon.Find(id);
                    if (hd != null)
                    {
                        hd.KHID = Convert.ToInt32(cbKhachHang.SelectedValue.ToString());
                        hd.NVID = Convert.ToInt32(cbNhanVien.SelectedValue.ToString());
                        hd.PhongID = Convert.ToInt32(cbTenPhong.SelectedValue.ToString());
                        context.HoaDon.Update(hd);

                        var old = context.ChiTietHoaDon.Where(r => r.HoaDonID == id).ToList();
                        context.ChiTietHoaDon.RemoveRange(old);

                        foreach (var item in chiTietHoaDon)
                        {
                            ChiTietHoaDon ct = new ChiTietHoaDon();
                            ct.HoaDonID = id;
                            ct.DVID = item.DVID;
                            ct.GioVao = item.GioVao;
                            ct.GioRa = item.GioRa;
                            ct.DonGia = item.DonGia;
                            context.ChiTietHoaDon.Add(ct);
                        }
                        context.SaveChanges();
                    }
                }
                else
                {
                    HoaDon hd = new HoaDon();
                    hd.NVID = Convert.ToInt32(cbNhanVien.SelectedValue.ToString());
                    hd.KHID = Convert.ToInt32(cbKhachHang.SelectedValue.ToString());
                    hd.PhongID = Convert.ToInt32(cbTenPhong.SelectedValue.ToString());
                    hd.NgayLap = DateTime.Now;
                    context.HoaDon.Add(hd);
                    context.SaveChanges();

                    foreach (var item in chiTietHoaDon)
                    {
                        ChiTietHoaDon ct = new ChiTietHoaDon();
                        ct.HoaDonID = hd.ID;
                        ct.DVID = item.DVID;
                        ct.GioVao = item.GioVao;
                        ct.GioRa = item.GioRa;
                        ct.DonGia = item.DonGia;
                        context.ChiTietHoaDon.Add(ct);
                    }
                    context.SaveChanges();
                }
                MessageBox.Show("Lưu thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cbDichVu_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int maDichVu = Convert.ToInt32(cbDichVu.SelectedValue.ToString());
            var dichVu = context.DichVu.Find(maDichVu);
            numDonGia.Value = dichVu.DonGia;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
