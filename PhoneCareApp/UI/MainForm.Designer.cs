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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            menu = new MenuStrip();
            mnuTrangChu = new ToolStripMenuItem();
            mnuQuanTri = new ToolStripMenuItem();
            mnuQLNV = new ToolStripMenuItem();
            mnuQLCN = new ToolStripMenuItem();
            mnuDonHang = new ToolStripMenuItem();
            mnuHoTro = new ToolStripMenuItem();
            mnuCaiDat = new ToolStripMenuItem();
            mnuTaiKhoan = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            pnlContent = new Panel();
            notifyIcon = new NotifyIcon(components);
            menu.SuspendLayout();
            SuspendLayout();
            // 
            // menu
            // 
            menu.ImageScalingSize = new Size(20, 20);
            menu.Items.AddRange(new ToolStripItem[] { mnuTrangChu, mnuQuanTri, mnuDonHang, mnuHoTro, mnuCaiDat });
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
            mnuDonHang.Click += mnuDonHang_Click;
            // 
            // mnuHoTro
            // 
            mnuHoTro.Name = "mnuHoTro";
            mnuHoTro.Size = new Size(66, 24);
            mnuHoTro.Text = "Hỗ trợ";
            mnuHoTro.Click += mnuHoTro_Click;
            // 
            // mnuCaiDat
            // 
            mnuCaiDat.DropDownItems.AddRange(new ToolStripItem[] { mnuTaiKhoan, mnuDangXuat });
            mnuCaiDat.Name = "mnuCaiDat";
            mnuCaiDat.Size = new Size(70, 24);
            mnuCaiDat.Text = "Cài đặt";
            // 
            // mnuTaiKhoan
            // 
            mnuTaiKhoan.Name = "mnuTaiKhoan";
            mnuTaiKhoan.Size = new Size(160, 26);
            mnuTaiKhoan.Text = "Tài khoản";
            mnuTaiKhoan.Click += mnuTaiKhoan_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(160, 26);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 28);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1282, 725);
            pnlContent.TabIndex = 1;
            // 
            // notifyIcon
            // 
            notifyIcon.Icon = (Icon)resources.GetObject("notifyIcon.Icon");
            notifyIcon.Text = "PhoneCare";
            notifyIcon.DoubleClick += notifyIcon_DoubleClick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1282, 753);
            Controls.Add(pnlContent);
            Controls.Add(menu);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menu;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản trị hệ thống PhoneCare";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            Resize += MainForm_Resize;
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
        private ToolStripMenuItem mnuCaiDat;
        private ToolStripMenuItem mnuQLCN;
        private Panel pnlContent;
        private ToolStripMenuItem mnuTrangChu;
        private ToolStripMenuItem mnuTaiKhoan;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuHoTro;
        private NotifyIcon notifyIcon;
    }
}