using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHDVaCTHD {
	[Serializable]
	internal class HoaDon {
		private string sohoadon;
		private DateTime ngaylap;
		private string tenkhachhang;
		private List<ChiTietHoaDon> chitiethoadon; 

		public HoaDon() {
			this.sohoadon = null;
			this.ngaylap = DateTime.Now.Date;
			this.tenkhachhang = null;
			this.chitiethoadon = new List<ChiTietHoaDon>();
		}

		public HoaDon(string sohoadon, DateTime ngaylap, string tenkhachhang) {
			this.sohoadon = sohoadon;
			this.ngaylap = ngaylap;
			this.tenkhachhang = tenkhachhang;
			this.chitiethoadon = new List<ChiTietHoaDon>();
		}

		public string Sohoadon {
			get { return this.sohoadon; }
			set { this.sohoadon = value;}
		}

		public DateTime Ngaylap {
			get { return this.ngaylap;}
			set { this.ngaylap=value;}
		}

		public string Tenkhachhang {
			get { return this.tenkhachhang;}	
			set { this.tenkhachhang=value;}
		}

		public List<ChiTietHoaDon> Chitiethoadon {
			get { return this.chitiethoadon; }
			set { this.chitiethoadon = value; }
		}

		public double Tinhthanhtien() {
			double tongthanhtien = 0;
			foreach(ChiTietHoaDon hd in this.chitiethoadon) {
				tongthanhtien += hd.Tinhthanhtien();
			}
			return tongthanhtien;
		}
	}
}
