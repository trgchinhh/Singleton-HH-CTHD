namespace QuanLyHDVaCTHD {
	partial class FormQuanLyHangHoa {
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing) {
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			this.btn_quaylai = new System.Windows.Forms.Button();
			this.btn_sua = new System.Windows.Forms.Button();
			this.btn_xoa = new System.Windows.Forms.Button();
			this.dgv_danhsachhanghoa = new System.Windows.Forms.DataGridView();
			this.btn_them = new System.Windows.Forms.Button();
			this.txt_dongia = new System.Windows.Forms.TextBox();
			this.txt_donvitinh = new System.Windows.Forms.TextBox();
			this.txt_tenhang = new System.Windows.Forms.TextBox();
			this.txt_mahang = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgv_danhsachhanghoa)).BeginInit();
			this.SuspendLayout();
			// 
			// btn_quaylai
			// 
			this.btn_quaylai.Location = new System.Drawing.Point(643, 222);
			this.btn_quaylai.Name = "btn_quaylai";
			this.btn_quaylai.Size = new System.Drawing.Size(97, 38);
			this.btn_quaylai.TabIndex = 45;
			this.btn_quaylai.Text = "Quay lại";
			this.btn_quaylai.UseVisualStyleBackColor = true;
			this.btn_quaylai.Click += new System.EventHandler(this.btn_quaylai_Click);
			// 
			// btn_sua
			// 
			this.btn_sua.Location = new System.Drawing.Point(643, 170);
			this.btn_sua.Name = "btn_sua";
			this.btn_sua.Size = new System.Drawing.Size(97, 38);
			this.btn_sua.TabIndex = 44;
			this.btn_sua.Text = "Sửa";
			this.btn_sua.UseVisualStyleBackColor = true;
			this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
			// 
			// btn_xoa
			// 
			this.btn_xoa.Location = new System.Drawing.Point(643, 121);
			this.btn_xoa.Name = "btn_xoa";
			this.btn_xoa.Size = new System.Drawing.Size(97, 38);
			this.btn_xoa.TabIndex = 43;
			this.btn_xoa.Text = "Xóa";
			this.btn_xoa.UseVisualStyleBackColor = true;
			this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
			// 
			// dgv_danhsachhanghoa
			// 
			this.dgv_danhsachhanghoa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgv_danhsachhanghoa.Location = new System.Drawing.Point(39, 284);
			this.dgv_danhsachhanghoa.Name = "dgv_danhsachhanghoa";
			this.dgv_danhsachhanghoa.RowHeadersWidth = 51;
			this.dgv_danhsachhanghoa.RowTemplate.Height = 24;
			this.dgv_danhsachhanghoa.Size = new System.Drawing.Size(757, 301);
			this.dgv_danhsachhanghoa.TabIndex = 42;
			// 
			// btn_them
			// 
			this.btn_them.Location = new System.Drawing.Point(643, 72);
			this.btn_them.Name = "btn_them";
			this.btn_them.Size = new System.Drawing.Size(97, 38);
			this.btn_them.TabIndex = 41;
			this.btn_them.Text = "Thêm";
			this.btn_them.UseVisualStyleBackColor = true;
			this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
			// 
			// txt_dongia
			// 
			this.txt_dongia.Location = new System.Drawing.Point(188, 229);
			this.txt_dongia.Name = "txt_dongia";
			this.txt_dongia.Size = new System.Drawing.Size(339, 22);
			this.txt_dongia.TabIndex = 40;
			// 
			// txt_donvitinh
			// 
			this.txt_donvitinh.Location = new System.Drawing.Point(188, 181);
			this.txt_donvitinh.Name = "txt_donvitinh";
			this.txt_donvitinh.Size = new System.Drawing.Size(339, 22);
			this.txt_donvitinh.TabIndex = 39;
			// 
			// txt_tenhang
			// 
			this.txt_tenhang.Location = new System.Drawing.Point(188, 129);
			this.txt_tenhang.Name = "txt_tenhang";
			this.txt_tenhang.Size = new System.Drawing.Size(339, 22);
			this.txt_tenhang.TabIndex = 38;
			// 
			// txt_mahang
			// 
			this.txt_mahang.Location = new System.Drawing.Point(188, 83);
			this.txt_mahang.Name = "txt_mahang";
			this.txt_mahang.Size = new System.Drawing.Size(339, 22);
			this.txt_mahang.TabIndex = 37;
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(47, 229);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(53, 16);
			this.label5.TabIndex = 36;
			this.label5.Text = "Đơn giá";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(47, 181);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(67, 16);
			this.label4.TabIndex = 35;
			this.label4.Text = "Đơn vị tính";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(47, 132);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(64, 16);
			this.label3.TabIndex = 34;
			this.label3.Text = "Tên hàng";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(47, 83);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(59, 16);
			this.label2.TabIndex = 33;
			this.label2.Text = "Mã hàng";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
			this.label1.Location = new System.Drawing.Point(292, 20);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(285, 31);
			this.label1.TabIndex = 32;
			this.label1.Text = "QUẢN LÝ HÀNG HÓA";
			// 
			// FormQuanLyHangHoa
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(834, 605);
			this.Controls.Add(this.btn_quaylai);
			this.Controls.Add(this.btn_sua);
			this.Controls.Add(this.btn_xoa);
			this.Controls.Add(this.dgv_danhsachhanghoa);
			this.Controls.Add(this.btn_them);
			this.Controls.Add(this.txt_dongia);
			this.Controls.Add(this.txt_donvitinh);
			this.Controls.Add(this.txt_tenhang);
			this.Controls.Add(this.txt_mahang);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "FormQuanLyHangHoa";
			this.Text = "FormQuanLyHangHoa";
			((System.ComponentModel.ISupportInitialize)(this.dgv_danhsachhanghoa)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button btn_quaylai;
		private System.Windows.Forms.Button btn_sua;
		private System.Windows.Forms.Button btn_xoa;
		private System.Windows.Forms.DataGridView dgv_danhsachhanghoa;
		private System.Windows.Forms.Button btn_them;
		private System.Windows.Forms.TextBox txt_dongia;
		private System.Windows.Forms.TextBox txt_donvitinh;
		private System.Windows.Forms.TextBox txt_tenhang;
		private System.Windows.Forms.TextBox txt_mahang;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}