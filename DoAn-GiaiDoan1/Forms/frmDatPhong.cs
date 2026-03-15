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
            btnLuu.Enabled = !giaTri;
            btnHuy.Enabled = !giaTri;
            btnThem.Enabled = giaTri;
            btnSua.Enabled = giaTri;
            btnXoa.Enabled = giaTri;
            cbKhachHang.Enabled = giaTri;
            cbPhong.Enabled = giaTri;
            dtpBatDau.Enabled = giaTri;
            dtpKetThuc.Enabled = giaTri;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {

        }

        private void frmDatPhong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView1.AutoGenerateColumns = false;

            List<DatPhong> dp = new List<DatPhong>();
            dp = context.DatPhong.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = dp;

            cbKhachHang.DataBindings.Clear();
            cbKhachHang.DataBindings.Add("SelectedIndex", bindingSource, "KHID", false, DataSourceUpdateMode.Never);
            cbPhong.DataBindings.Clear();
            cbPhong.DataBindings.Add("SelectedIndex", bindingSource, "PhongID", false, DataSourceUpdateMode.Never);

            dtpBatDau.DataBindings.Clear();
            dtpBatDau.DataBindings.Add("Value", bindingSource, "TGBatDau", false, DataSourceUpdateMode.Never);
            dtpKetThuc.DataBindings.Clear();
            dtpKetThuc.DataBindings.Add("Value", bindingSource, "TGKetThuc", false, DataSourceUpdateMode.Never);
            dataGridView1.DataSource = bindingSource;


        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cbKhachHang.Text = "";
            cbPhong.Text = "";
            dtpBatDau.Value = DateTime.Now;
            dtpKetThuc.Value = DateTime.Now;
            dtpNgayDat.Value = DateTime.Now;
        }
    }
}
