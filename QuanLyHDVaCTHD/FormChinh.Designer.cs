namespace QuanLyHDVaCTHD {
	partial class FormChinh {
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
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.quảnLýHàngHóaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.quảnLýHóaĐơnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ghiDữLiệuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.label1 = new System.Windows.Forms.Label();
			this.menuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quảnLýHàngHóaToolStripMenuItem,
            this.quảnLýHóaĐơnToolStripMenuItem,
            this.ghiDữLiệuToolStripMenuItem,
            this.thoátToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(800, 28);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// quảnLýHàngHóaToolStripMenuItem
			// 
			this.quảnLýHàngHóaToolStripMenuItem.Name = "quảnLýHàngHóaToolStripMenuItem";
			this.quảnLýHàngHóaToolStripMenuItem.Size = new System.Drawing.Size(139, 24);
			this.quảnLýHàngHóaToolStripMenuItem.Text = "Quản lý hàng hóa";
			this.quảnLýHàngHóaToolStripMenuItem.Click += new System.EventHandler(this.quảnLýHàngHóaToolStripMenuItem_Click);
			// 
			// quảnLýHóaĐơnToolStripMenuItem
			// 
			this.quảnLýHóaĐơnToolStripMenuItem.Name = "quảnLýHóaĐơnToolStripMenuItem";
			this.quảnLýHóaĐơnToolStripMenuItem.Size = new System.Drawing.Size(132, 24);
			this.quảnLýHóaĐơnToolStripMenuItem.Text = "Quản lý hóa đơn";
			this.quảnLýHóaĐơnToolStripMenuItem.Click += new System.EventHandler(this.quảnLýHóaĐơnToolStripMenuItem_Click);
			// 
			// ghiDữLiệuToolStripMenuItem
			// 
			this.ghiDữLiệuToolStripMenuItem.Name = "ghiDữLiệuToolStripMenuItem";
			this.ghiDữLiệuToolStripMenuItem.Size = new System.Drawing.Size(95, 24);
			this.ghiDữLiệuToolStripMenuItem.Text = "Ghi dữ liệu";
			this.ghiDữLiệuToolStripMenuItem.Click += new System.EventHandler(this.ghiDữLiệuToolStripMenuItem_Click);
			// 
			// thoátToolStripMenuItem
			// 
			this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
			this.thoátToolStripMenuItem.Size = new System.Drawing.Size(61, 24);
			this.thoátToolStripMenuItem.Text = "Thoát";
			this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
			this.label1.Location = new System.Drawing.Point(115, 188);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(580, 39);
			this.label1.TabIndex = 1;
			this.label1.Text = "QUẢN LÝ HÀNG HÓA VÀ HÓA ĐƠN";
			// 
			// FormChinh
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.menuStrip1);
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "FormChinh";
			this.Text = "Form1";
			this.Load += new System.EventHandler(this.FormChinh_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.ToolStripMenuItem quảnLýHàngHóaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem quảnLýHóaĐơnToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem ghiDữLiệuToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
		private System.Windows.Forms.Label label1;
	}
}

