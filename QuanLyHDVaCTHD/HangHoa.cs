using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyHDVaCTHD {
	[Serializable]
	internal class HangHoa {
		private string mahang;
		private string donhang;
		private string donvitinh;
		private double dongia;

		public HangHoa() {
			this.mahang = null;
			this.donhang = null;
			this.donvitinh = null;
			this.dongia = 0.0;
		}

		public HangHoa(string mahang, string donhang, string donvitinh, double dongia) {
			this.mahang = mahang;
			this.donhang = donhang;
			this.donvitinh = donvitinh;
			this.dongia = dongia;
		}

		public string Mahang {
			get { return this.mahang; }	
			set { this.mahang = value; }
		}

		public string Tenhang {
			get { return this.donhang; }	
			set { this.donhang = value; }
		}

		public string Donvitinh {
			get { return this.donvitinh; }
			set { this.donvitinh = value;}
		}

		public double Dongia {
			get { return this.dongia;}
			set { this.dongia = value; }	
		}

		public override string ToString() {
			return this.Tenhang;
		}
	}
}
