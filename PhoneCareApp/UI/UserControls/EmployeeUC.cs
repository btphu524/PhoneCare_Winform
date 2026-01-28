using PhoneCareApp.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneCareApp.UI.UserControls
{
    public partial class EmployeeUC : BaseUC
    {
        public EmployeeUC()
        {
            InitializeComponent();
        }

        public override void OnShow()
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            // gọi DB, load grid
        }
    }
}
