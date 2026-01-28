using PhoneCareApp.Models;
using PhoneCareApp.UI;
using PhoneCareApp.UI.Base;
using PhoneCareApp.UI.UserControls;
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
        private Dictionary<ScreenType, BaseUC> _screens = new();
        public MainForm(Employee employee)
        {
            InitializeComponent();
            _currentEmployee = employee;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (_currentEmployee.Role != "Admin")
            {
                mnuQuanTri.Visible = false;
            }
            LoadScreen(ScreenType.HomeUC);
        }

        private BaseUC CreateUC(ScreenType screen)
        {
            return screen switch
            {
                ScreenType.HomeUC => new HomeUC(),
                ScreenType.EmployeeUC => new EmployeeUC(),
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

            uc.OnShow(); // lifecycle
        }

        private void mnuTrangChu_Click(object sender, EventArgs e)
        {
            LoadScreen(ScreenType.HomeUC);
        }
    }
}
