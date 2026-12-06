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
	public partial class FormQuanLyHangHoa : Form {
		QuanLyHangHoa quanlyhanghoa = new QuanLyHangHoa();

		public FormQuanLyHangHoa() {
			InitializeComponent();
			Hienthidanhsach();
		}

		private bool Kiemtranhapdu() {
			if (txt_mahang.Text == "" || txt_tenhang.Text == "" || txt_dongia.Text == "" || txt_donvitinh.Text == "") {
				return false;
			}
			return true;
		}

		private void Hienthidanhsach() {
			dgv_danhsachhanghoa.DataSource = quanlyhanghoa.Laydanhsachhanghoa().ToList();
		}

		private void btn_them_Click(object sender, EventArgs e) {
			if (!Kiemtranhapdu()) {
				MessageBox.Show(
					"Vui lòng nhập đủ thông tin",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			HangHoa hh = new HangHoa(
				txt_mahang.Text,
				txt_tenhang.Text,
				txt_donvitinh.Text,
				double.Parse(txt_dongia.Text)
			);
			if (quanlyhanghoa.Them(hh)) {
				Hienthidanhsach();
			}
			else {
				MessageBox.Show(
					"Không thể thêm hàng mới vì trùng mã",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
			}
		}

		private void btn_xoa_Click(object sender, EventArgs e) {
			if (txt_mahang.Text == "") {
				MessageBox.Show(
					"Vui lòng nhập mã hàng muốn xóa",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (quanlyhanghoa.Xoa(txt_mahang.Text)) {
				Hienthidanhsach();
			}
			else {
				MessageBox.Show(
					"Không thể xóa vì không tìm thấy hàng hợp lệ",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
			}
		}

		private void btn_sua_Click(object sender, EventArgs e) {
			if (!Kiemtranhapdu()) {
				MessageBox.Show(
					"Vui lòng nhập đủ thông tin",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			HangHoa hh = new HangHoa(
				txt_mahang.Text,
				txt_tenhang.Text,
				txt_donvitinh.Text,
				double.Parse(txt_dongia.Text)
			);
			if (quanlyhanghoa.Sua(hh)) {
				Hienthidanhsach();
			}
			else {
				MessageBox.Show(
					"Không thể sửa vì không tìm thấy hàng hợp lệ",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
			}
		}

		private void btn_quaylai_Click(object sender, EventArgs e) {
			this.Close();
		}
	}
}
