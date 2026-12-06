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
	public partial class FormChinh : Form {
		public FormChinh() {
			InitializeComponent();
		}

		private void quảnLýHàngHóaToolStripMenuItem_Click(object sender, EventArgs e) {
			FormQuanLyHangHoa formquanlyhanghoa = new FormQuanLyHangHoa();
			formquanlyhanghoa.ShowDialog();
		}

		private void quảnLýHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e) {
			FormQuanLyHoaDon formquanlyhoadon = new FormQuanLyHoaDon();
			formquanlyhoadon.ShowDialog();
		}

		private void ghiDữLiệuToolStripMenuItem_Click(object sender, EventArgs e) {
			if (TruyCapDuLieu.Ghifile("dulieu.dat")) {
				MessageBox.Show(
					"Ghi file thành công",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information
				);
			} else {
				MessageBox.Show(
					"Ghi file không thành công",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
			}
		}

		private void thoátToolStripMenuItem_Click(object sender, EventArgs e) {
			this.Close();
		}

		private void FormChinh_Load(object sender, EventArgs e) {
			TruyCapDuLieu.Docfile("dulieu.dat");
		}
	}
}
