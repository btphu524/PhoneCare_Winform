using Microsoft.EntityFrameworkCore;
using PhoneCareApp.Data;
using PhoneCareApp.Helpers;
using PhoneCareApp.Models;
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
    public partial class LoginForm : Form
    {
        public Employee? LoggedInEmployee { get; private set; }
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu");
                return;
            }

            using (var db = new PhoneCareDbContext())
            {
                var employee = db.Employees
                    .Include(e => e.Workplace)
                    .FirstOrDefault(e =>
                        e.Username == username &&
                        !e.IsDeleted);

                if (employee == null)
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                    return;
                }

                bool isPasswordValid = PasswordHelper.VerifyPassword(password, employee.Password);
                if (!isPasswordValid)
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                    return;
                }

                // Login OK
                LoggedInEmployee = employee;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
