using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyHDVaCTHD {
	public partial class FormQuanLyHoaDon : Form {
		HoaDon hoadon = new HoaDon();
		QuanLyHoaDon quanlyhoadon = new QuanLyHoaDon();

		public FormQuanLyHoaDon() {
			InitializeComponent();
			cbb_tenhang.DataSource = quanlyhoadon.Laydanhsachhanghoa();
			cbb_tenhang.DisplayMember = "Tenhang";
			cbb_tenhang.ValueMember = "Mahang";
			Hienthidanhsachhoadon();
			Hienthidanhsachchitiethoadon();
		}

		private string Laymahanghoa() {
			return cbb_tenhang.SelectedValue.ToString();
		}

		private void Hienthidanhsachchitiethoadon() {
			dgv_chitiethoadon.DataSource = hoadon.Chitiethoadon.ToList();
		}

		private void Hienthidanhsachhoadon() {
			dgv_hoadon.DataSource = quanlyhoadon.Laydanhsachhoadon().ToList();	
		}

		private void btn_chonhanghoa_Click(object sender, EventArgs e) {
			if(txt_soluong.Text == "" || !int.TryParse(txt_soluong.Text, out int soluong)) {
				MessageBox.Show(
					"Vui lòng nhập số lượng hàng hóa hợp lệ",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			string mahanghoa = Laymahanghoa();
			HangHoa hanghoa = quanlyhoadon.Timhanghoatheoma(mahanghoa);
			ChiTietHoaDon cthd = new ChiTietHoaDon(
				soluong,
				hanghoa.Dongia,
				hanghoa
			);
			hoadon.Chitiethoadon.Add(cthd);
			Hienthidanhsachchitiethoadon();
		}

		private void btn_xemhoadon_Click(object sender, EventArgs e) {
			Hienthidanhsachhoadon();	
		}

		private void btn_laphoadon_Click(object sender, EventArgs e) {
			if(txt_sohoadon.Text == "" || txt_tenkhachhang.Text == "") {
				MessageBox.Show(
					"Vui lòng nhập đủ thông tin hóa đơn",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			hoadon.Sohoadon = txt_sohoadon.Text;
			hoadon.Tenkhachhang = txt_tenkhachhang.Text;
			quanlyhoadon.Laydanhsachhoadon().Add(hoadon);
			Hienthidanhsachhoadon();
			hoadon = null;
			MessageBox.Show(
				"Thêm hóa đơn thành công",
				"Thông báo",
				MessageBoxButtons.OK,
				MessageBoxIcon.Information
			);
		}

		private void btn_thoat_Click(object sender, EventArgs e) {
			this.Close();
		}
	}
}
