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

namespace PhoneCareApp.UI.UserControls.WorkplaceUC
{
    public partial class WorkplaceForm : Form
    {
        WorkplaceServices _service = new WorkplaceServices();
        private int _workplaceId = -1;
        private Workplace _workplace;

        public WorkplaceForm()
        {
            InitializeComponent();
        }

        public WorkplaceForm(int workplaceId)
        {
            InitializeComponent();
            _workplaceId = workplaceId;
        }

        private void WorkplaceForm_Load(object sender, EventArgs e)
        {
            if (_workplaceId != -1)
            {
                LoadWorkplace();
                this.Text = "Chỉnh sửa cơ sở";
                btnSave.Text = "Cập nhật";
            }
        }

        private void LoadWorkplace()
        {
            _workplace = _service.GetById(_workplaceId);

            if (_workplace == null)
            {
                MessageBox.Show("Không tìm thấy cơ sở");
                Close();
                return;
            }

            txtCode.Text = _workplace.Code;
            txtName.Text = _workplace.Name;
            txtAddress.Text = _workplace.Address;
            txtHomePhone.Text = _workplace.HomePhone;
            txtHotline.Text = _workplace.Hotline;
            chkIsDeleted.Checked = _workplace.IsDeleted;
        }

        private Boolean Valid()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Vui lòng nhập mã cơ sở");
                txtCode.Focus();
                return false;
            }

            if (_service.IsCodeExists(txtCode.Text.Trim(), _workplaceId))
            {
                MessageBox.Show("Mã cơ sở đã tồn tại");
                txtCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên cơ sở");
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ");
                txtAddress.Focus();
                return false;
            }

            if (_service.IsAddressExists(txtAddress.Text.Trim(), _workplaceId))
            {
                MessageBox.Show("Địa chỉ đã tồn tại");
                txtAddress.Focus();
                return false;
            }


            if (string.IsNullOrWhiteSpace(txtHomePhone.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại");
                txtHomePhone.Focus();
                return false;
            }

            if (!txtHomePhone.Text.All(char.IsDigit) || txtHomePhone.Text.Length < 9)
            {
                MessageBox.Show("Số điện thoại không hợp lệ");
                txtHomePhone.Focus();
                return false;
            }

            if (_service.IsHomePhoneExists(txtHomePhone.Text.Trim(), _workplaceId))
            {
                MessageBox.Show("Số điện thoại đã tồn tại");
                txtHomePhone.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHotline.Text))
            {
                MessageBox.Show("Vui lòng nhập Hotline");
                txtHotline.Focus();
                return false;
            }

            if (!txtHotline.Text.All(char.IsDigit) || txtHotline.Text.Length < 9)
            {
                MessageBox.Show("Hotline không hợp lệ");
                txtHotline.Focus();
                return false;
            }

            if (_service.IsHotlineExists(txtHotline.Text.Trim(), _workplaceId))
            {
                MessageBox.Show("Hotline đã tồn tại");
                txtHotline.Focus();
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Valid()) return;

            if (_workplaceId != -1)
            {
                _workplace.Code = txtCode.Text;
                _workplace.Name = txtName.Text;
                _workplace.Address = txtAddress.Text;
                _workplace.HomePhone = txtHomePhone.Text;
                _workplace.Hotline = txtHotline.Text;
                _workplace.IsDeleted = chkIsDeleted.Checked;
                _workplace.UpdatedAt = DateTime.Now;

                _service.Update(_workplace);
                MessageBox.Show("Cập nhật cơ sở thành công");
            }
            else
            {
                var workplace = new Workplace
                {
                    Code = txtCode.Text,
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    HomePhone = txtHomePhone.Text,
                    Hotline = txtHotline.Text,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null,
                    IsDeleted = false
                };
                _service.Add(workplace);
                MessageBox.Show("Thêm cơ sở thành công");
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
