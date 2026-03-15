using DoAn_GiaiDoan1.Data;
using DocumentFormat.OpenXml.EMMA;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;

namespace DoAn_GiaiDoan1.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        QLQKOKDbContext context = new QLQKOKDbContext();
        frmLoaiPhong loaiPhong = null;
        frmPhong phong = null;
        frmDichVu dichVu = null;
        frmKhachHang khachHang = null;
        frmNhanVien nhanVien = null;
        frmHoaDon hoaDon = null;
        frmTaiKhoan taiKhoan = null;
        string hoVaTenNhanVien = "";

        private void mnuLoaiPhong_Click(object sender, EventArgs e)
        {
            if (loaiPhong == null || loaiPhong.IsDisposed)
            {
                loaiPhong = new frmLoaiPhong();
                loaiPhong.MdiParent = this;
                loaiPhong.Show();
            }
            else
                loaiPhong.Activate();
        }

        private void mnuPhong_Click(object sender, EventArgs e)
        {
            if (phong == null || phong.IsDisposed)
            {
                phong = new frmPhong();
                phong.MdiParent = this;
                phong.Show();
            }
            else
                phong.Activate();
        }

        private void mnuDichVu_Click(object sender, EventArgs e)
        {
            if (dichVu == null || dichVu.IsDisposed)
            {
                dichVu = new frmDichVu();
                dichVu.MdiParent = this;
                dichVu.Show();
            }
            else
                dichVu.Activate();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            if (khachHang == null || khachHang.IsDisposed)
            {
                khachHang = new frmKhachHang();
                khachHang.MdiParent = this;
                khachHang.Show();
            }
            else
                khachHang.Activate();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVien == null || nhanVien.IsDisposed)
            {
                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();
            }
            else
                nhanVien.Activate();
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            if (hoaDon == null || hoaDon.IsDisposed)
            {
                hoaDon = new frmHoaDon();
                hoaDon.MdiParent = this;
                hoaDon.Show();
            }
            else
                hoaDon.Activate();
        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = "explorer.exe";
            info.Arguments = "https://fit.agu.edu.vn";
            Process.Start(info);
        }

        private void DangNhap()
        {
        LamLai:
            if (taiKhoan == null || taiKhoan.IsDisposed)
                taiKhoan = new frmTaiKhoan();
            if (taiKhoan.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = taiKhoan.txtTenDangNhap.Text;
                string matKhau = taiKhoan.txtMatKhau.Text;
                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    taiKhoan.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    taiKhoan.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    var nhanVien = context.NhanVien.Where(r => r.TenDangNhap == tenDangNhap).SingleOrDefault();
                    if (nhanVien == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        taiKhoan.txtTenDangNhap.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (BCrypt.Net.BCrypt.Verify(matKhau, nhanVien.MatKhau))
                        {
                            hoVaTenNhanVien = nhanVien.TenNV;
                            if (nhanVien.ChucVu == "Quản Lý")
                                QuyenQuanLy();
                            else if (nhanVien.ChucVu == "Nhân Viên")
                                QuyenNhanVien();
                            else
                                ChuaDangNhap(); 
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            taiKhoan.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }
                }
            }
        }


        public void ChuaDangNhap()
        {
            mnuDangNhap.Enabled = true;
            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;
            mnuLoaiPhong.Enabled = false;
            mnuPhong.Enabled = false;
            mnuDichVu.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuHoaDon.Enabled = false;
            mnuThongKePhong.Enabled = false;
            mnuThongKeDoanhThu.Enabled = false;
            lblTrangThai.Text = "Chưa đăng nhập.";
        }

        public void QuyenQuanLy()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;
            mnuLoaiPhong.Enabled = true;
            mnuPhong.Enabled = true;
            mnuDichVu.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuThongKePhong.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;
            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            mnuDangNhap.Enabled = false;
            mnuLoaiPhong.Enabled = false;
            mnuPhong.Enabled = false;
            mnuDichVu.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuThongKePhong.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;
            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
            ChuaDangNhap();
        }
    }
}
