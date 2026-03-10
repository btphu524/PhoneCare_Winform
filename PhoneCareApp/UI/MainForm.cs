using PhoneCareApp.Models;
using PhoneCareApp.UI;
using PhoneCareApp.UI.UserControls;
using PhoneCareApp.UI.UserControls.EmployeeUC;
using PhoneCareApp.UI.UserControls.WorkplaceUC;
using PhoneCareApp.UI.UserControls.AccountUC;
using PhoneCareApp.UI.UserControls.OrderUC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneCareApp
{
    public partial class MainForm : Form
    {
        private Employee _currentEmployee;
        private Dictionary<ScreenType, UserControl> _screens = new();
        private bool _isLoggibgOut = false;
        private HelpForm _helpForm;

        public MainForm(Employee employee)
        {
            InitializeComponent();
            _currentEmployee = employee;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (_currentEmployee.Role != "admin" && _currentEmployee.Role != "manager")
            {
                mnuQuanTri.Visible = false;
            }

            if (_currentEmployee.Role == "manager")
            {
                mnuQLCN.Visible = false;
            }

            LoadScreen(ScreenType.HomeUC);
        }

        private UserControl CreateUC(ScreenType screen)
        {
            return screen switch
            {
                ScreenType.HomeUC => new HomeUC(),
                ScreenType.EmployeeUC => new EmployeeUC(_currentEmployee),
                ScreenType.WorkplaceUC => new WorkplaceUC(),
                ScreenType.AccountUC => new AccountUC(_currentEmployee),
                ScreenType.OrderUC => new OrderUC(_currentEmployee),
                _ => throw new NotImplementedException()
            };
        }

        private void LoadScreen(ScreenType screen)
        {
            if (!_screens.ContainsKey(screen))
            {
                _screens[screen] = CreateUC(screen);
            }

            pnlContent.Controls.Clear();

            var uc = _screens[screen];
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
        }

        private void mnuTrangChu_Click(object sender, EventArgs e)
        {
            LoadScreen(ScreenType.HomeUC);
        }

        private void mnuQLNV_Click(object sender, EventArgs e)
        {
            LoadScreen(ScreenType.EmployeeUC);
        }

        private void mnuQLCN_Click(object sender, EventArgs e)
        {
            LoadScreen(ScreenType.WorkplaceUC);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isLoggibgOut)
            {
                e.Cancel = true;
                Logout();
            }
        }

        private void Logout()
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _isLoggibgOut = true;
            this.Close();
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            LoadScreen(ScreenType.AccountUC);
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            Logout();
        }

        private void mnuDonHang_Click(object sender, EventArgs e)
        {
            LoadScreen(ScreenType.OrderUC);
        }

        private void mnuHoTro_Click(object sender, EventArgs e)
        {
            if (_helpForm == null || _helpForm.IsDisposed)
            {
                _helpForm = new HelpForm();
                _helpForm.Show();
            }
            else
            {
                if (_helpForm.WindowState == FormWindowState.Minimized)
                    _helpForm.WindowState = FormWindowState.Normal;

                _helpForm.Activate();
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                notifyIcon.Visible = true;
                this.Hide();
            }
        }

        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
            notifyIcon.Visible = false;
        }
    }
}
