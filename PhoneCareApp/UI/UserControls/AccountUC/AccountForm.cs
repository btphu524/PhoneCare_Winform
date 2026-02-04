using PhoneCareApp.Models;
using PhoneCareApp.Services;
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
    public partial class AccountForm : Form
    {
        Employee _employee;
        public AccountForm(Employee e)
        {
            InitializeComponent();
            _employee = e;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOldPass.Text) ||
                string.IsNullOrWhiteSpace(txtNewPass.Text) ||
                string.IsNullOrWhiteSpace(txtReNewPass.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            if (txtNewPass.Text != txtReNewPass.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp");
                txtReNewPass.Clear();
                txtReNewPass.Focus();
                return;
            }

            var service = new EmployeeServices(_employee);

            bool result = service.ChangePassword(
                _employee.EmployeeId,
                txtOldPass.Text,
                txtNewPass.Text
            );

            if (result)
            {
                MessageBox.Show("Đổi mật khẩu thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Mật khẩu cũ không đúng");
                txtOldPass.Clear();
                txtOldPass.Focus();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
