namespace PhoneCareApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menu = new MenuStrip();
            mnuTrangChu = new ToolStripMenuItem();
            mnuQuanTri = new ToolStripMenuItem();
            mnuQLNV = new ToolStripMenuItem();
            mnuQLCN = new ToolStripMenuItem();
            mnuDonHang = new ToolStripMenuItem();
            mnuTaiKhoan = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            pnlContent = new Panel();
            mnuDangXuat = new ToolStripMenuItem();
            menu.SuspendLayout();
            SuspendLayout();
            // 
            // menu
            // 
            menu.ImageScalingSize = new Size(20, 20);
            menu.Items.AddRange(new ToolStripItem[] { mnuTrangChu, mnuQuanTri, mnuDonHang, mnuTaiKhoan, mnuTroGiup, mnuDangXuat });
            menu.Location = new Point(0, 0);
            menu.Name = "menu";
            menu.Size = new Size(1282, 28);
            menu.TabIndex = 0;
            menu.Text = "menuStrip1";
            // 
            // mnuTrangChu
            // 
            mnuTrangChu.Name = "mnuTrangChu";
            mnuTrangChu.Size = new Size(87, 24);
            mnuTrangChu.Text = "Trang chủ";
            mnuTrangChu.Click += mnuTrangChu_Click;
            // 
            // mnuQuanTri
            // 
            mnuQuanTri.DropDownItems.AddRange(new ToolStripItem[] { mnuQLNV, mnuQLCN });
            mnuQuanTri.Name = "mnuQuanTri";
            mnuQuanTri.Size = new Size(76, 24);
            mnuQuanTri.Text = "Quản trị";
            // 
            // mnuQLNV
            // 
            mnuQLNV.Name = "mnuQLNV";
            mnuQLNV.Size = new Size(209, 26);
            mnuQLNV.Text = "Quản lý nhân viên";
            mnuQLNV.Click += mnuQLNV_Click;
            // 
            // mnuQLCN
            // 
            mnuQLCN.Name = "mnuQLCN";
            mnuQLCN.Size = new Size(209, 26);
            mnuQLCN.Text = "Quản lý chi nhánh";
            mnuQLCN.Click += mnuQLCN_Click;
            // 
            // mnuDonHang
            // 
            mnuDonHang.Name = "mnuDonHang";
            mnuDonHang.Size = new Size(88, 24);
            mnuDonHang.Text = "Đơn hàng";
            // 
            // mnuTaiKhoan
            // 
            mnuTaiKhoan.Name = "mnuTaiKhoan";
            mnuTaiKhoan.Size = new Size(85, 24);
            mnuTaiKhoan.Text = "Tài khoản";
            mnuTaiKhoan.Click += mnuTaiKhoan_Click;
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(78, 24);
            mnuTroGiup.Text = "Trợ giúp";
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 28);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1282, 725);
            pnlContent.TabIndex = 1;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(91, 24);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1282, 753);
            Controls.Add(pnlContent);
            Controls.Add(menu);
            MainMenuStrip = menu;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản trị hệ thống PhoneCare";
            Load += MainForm_Load;
            menu.ResumeLayout(false);
            menu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menu;
        private ToolStripMenuItem mnuQuanTri;
        private ToolStripMenuItem mnuQLNV;
        private ToolStripMenuItem mnuDonHang;
        private ToolStripMenuItem mnuTaiKhoan;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuQLCN;
        private Panel pnlContent;
        private ToolStripMenuItem mnuTrangChu;
        private ToolStripMenuItem mnuDangXuat;
    }
}