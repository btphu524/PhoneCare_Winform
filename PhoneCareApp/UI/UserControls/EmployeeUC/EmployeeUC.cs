using PhoneCareApp.DTO;
using PhoneCareApp.Models;
using PhoneCareApp.Services;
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

namespace PhoneCareApp.UI.UserControls.EmployeeUC
{
    public partial class EmployeeUC : UserControl
    {
        private Employee _employee;
        EmployeeServices _service;
        private int _selectedId = -1;

        public EmployeeUC(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            _service = new EmployeeServices(_employee);
        }

        private void EmployeeUC_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            dgvNV.DataSource = null;
            dgvNV.DataSource = _service.GetAll();
        }

        private void dgvNV_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNV.CurrentRow == null)
            {
                _selectedId = -1;
                return;
            }

            var employee = dgvNV.CurrentRow.DataBoundItem as EmployeeDTO;
            if (employee == null)
            {
                _selectedId = -1;
                return;
            }

            _selectedId = employee.EmployeeId;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            timer.Stop();
            timer.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Stop();

            var keyword = txtSearch.Text.Trim();

            var list = string.IsNullOrEmpty(keyword)
                ? _service.GetAll()
                : _service.Search(keyword);

            dgvNV.DataSource = list;

            lblMessage.Visible = list.Count == 0;
        }

        private void dgvNV_DoubleClick(object sender, EventArgs e)
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần chỉnh sửa");
                return;
            }

            using (var form = new EmployeeForm(_selectedId, _employee))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployees();
                }
            }
        }

        private void AddEmployee()
        {
            using (var form = new EmployeeForm(_employee))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployees();
                }
            }
        }

        private void cmtAdd_Click(object sender, EventArgs e)
        {
            AddEmployee();
        }

        private void EditEmployee()
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần chỉnh sửa");
                return;
            }

            using (var form = new EmployeeForm(_selectedId, _employee))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadEmployees();
                }
            }
        }

        private void cmtEdit_Click(object sender, EventArgs e)
        {
            EditEmployee();
        }

        private void DeleteEmployee()
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa");
                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            _service.Delete(_selectedId);
            LoadEmployees();

            _selectedId = -1;
        }

        private void cmtDelete_Click(object sender, EventArgs e)
        {
            DeleteEmployee();
        }
    }
}
