using PhoneCareApp.Models;
using PhoneCareApp.UI.UserControls.EmployeeUC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneCareApp.UI.UserControls.AccountUC
{
    public partial class AccountUC : UserControl
    {
        Employee _employee;
        public AccountUC(Employee e)
        {
            InitializeComponent();
            _employee = e;
        }

        private void LoadAccountInfo()
        {
            txtFullName.Text = _employee.FullName;
            txtUsername.Text = _employee.Username;
            txtEmail.Text = _employee.Email;
            txtPhone.Text = _employee.Phone;
            txtRole.Text = _employee.Role;
            txtWorkplace.Text = _employee.Workplace.Name;
        }

        private void btnEditPass_Click(object sender, EventArgs e)
        {
            using (var form = new AccountForm(_employee))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadAccountInfo();
                }
            }
        }

        private void AccountUC_Load(object sender, EventArgs e)
        {
            LoadAccountInfo();
        }
    }
}
