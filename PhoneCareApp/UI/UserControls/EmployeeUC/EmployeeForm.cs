using PhoneCareApp.Helpers;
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

namespace PhoneCareApp.UI.UserControls.EmployeeUC
{
    public partial class EmployeeForm : Form
    {
        EmployeeServices _serviceEmp;
        WorkplaceServices _serviceWorkp = new WorkplaceServices();
        private int _employeeId = -1;
        private Employee _employee;

        public EmployeeForm(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            _serviceEmp = new EmployeeServices(_employee);
        }

        public EmployeeForm(int employeeId, Employee employee)
        {
            InitializeComponent();
            _employeeId = employeeId;
            _employee = employee;
            _serviceEmp = new EmployeeServices(_employee);
        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
            LoadWorkplaces();

            if (_employeeId != -1)
            {
                LoadEmployee();
                this.Text = "Chỉnh sửa nhân viên";
                btnSaveEmp.Text = "Cập nhật";
            }
        }

        private void LoadEmployee()
        {
            _employee = _serviceEmp.GetById(_employeeId);

            if (_employee == null)
            {
                MessageBox.Show("Không tìm thấy nhân viên");
                Close();
                return;
            }

            txtName.Text = _employee.FullName;
            txtUsername.Text = _employee.Username;
            txtPassword.Text = "";
            txtPassword.PlaceholderText = "Nhập mật khẩu mới nếu muốn đổi";
            txtEmail.Text = _employee.Email;
            txtPhone.Text = _employee.Phone;
            txtRole.Text = _employee.Role;
            comboxWorkplace.SelectedValue = _employee.WorkplaceId;
            chkboxIsDeleted.Checked = _employee.IsDeleted;
        }

        private Boolean Valid()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên");
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Vui lòng nhập tài khoản");
                txtUsername.Focus();
                return false;
            }

            if (_serviceEmp.IsUsernameExists(txtUsername.Text.Trim(), _employeeId))
            {
                MessageBox.Show("Tài khoản đã tồn tại");
                txtUsername.Focus();
                return false;
            }

            if (_employeeId == -1 && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu");
                txtPassword.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng nhập email");
                txtEmail.Focus();
                return false;
            }

            if (_serviceEmp.IsEmailExists(txtEmail.Text.Trim(), _employeeId))
            {
                MessageBox.Show("Email đã tồn tại");
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại");
                txtPhone.Focus();
                return false;
            }

            if (!txtPhone.Text.All(char.IsDigit) || txtPhone.Text.Length < 9)
            {
                MessageBox.Show("Số điện thoại không hợp lệ");
                txtPhone.Focus();
                return false;
            }

            if (_serviceEmp.IsPhoneExists(txtPhone.Text.Trim(), _employeeId))
            {
                MessageBox.Show("Số điện thoại đã tồn tại");
                txtPhone.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRole.Text))
            {
                MessageBox.Show("Vui lòng nhập chức vụ");
                txtRole.Focus();
                return false;
            }

            if (comboxWorkplace.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn cơ sở làm việc");
                comboxWorkplace.Focus();
                return false;
            }

            return true;
        }

        private void LoadWorkplaces()
        {
            var workplaces = _serviceWorkp.GetAll();

            comboxWorkplace.DataSource = workplaces;
            comboxWorkplace.DisplayMember = "Name";
            comboxWorkplace.ValueMember = "WorkplaceId";
            comboxWorkplace.SelectedIndex = -1;
        }

        private void btnSaveEmp_Click(object sender, EventArgs e)
        {
            if (!Valid()) return;

            if (_employeeId != -1)
            {
                _employee.FullName = txtName.Text;
                _employee.Username = txtUsername.Text;
                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    _employee.Password = PasswordHelper.HashPassword(txtPassword.Text);
                }
                _employee.Email = txtEmail.Text;
                _employee.Phone = txtPhone.Text;
                _employee.Role = txtRole.Text;
                _employee.WorkplaceId = (int)comboxWorkplace.SelectedValue!;
                _employee.IsDeleted = chkboxIsDeleted.Checked;
                _employee.UpdatedAt = DateTime.Now;

                _serviceEmp.Update(_employee);
                MessageBox.Show("Cập nhật nhân viên thành công!");
            }
            else
            {
                var employee = new Employee
                {
                    FullName = txtName.Text,
                    Username = txtUsername.Text,
                    Password = PasswordHelper.HashPassword(txtPassword.Text),
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Role = txtRole.Text,
                    WorkplaceId = (int)comboxWorkplace.SelectedValue!,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                };
                _serviceEmp.Add(employee);
                MessageBox.Show("Thêm nhân viên thành công!");
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
