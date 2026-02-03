using PhoneCareApp.DTO;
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

namespace PhoneCareApp.UI.UserControls.WorkplaceUC
{
    public partial class WorkplaceUC : UserControl
    {
        WorkplaceServices _service = new WorkplaceServices();
        private int _selectedId = -1;

        public WorkplaceUC()
        {
            InitializeComponent();
        }

        private void WorkplaceUC_Load(object sender, EventArgs e)
        {
            LoadWorkplaces();
        }

        private void LoadWorkplaces()
        {
            dgvWP.DataSource = null;
            dgvWP.DataSource = _service.GetAll();
        }

        private void dgvWP_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvWP.CurrentRow == null)
            {
                _selectedId = -1;
                return;
            }

            var workplace = dgvWP.CurrentRow.DataBoundItem as WorkplaceDTO;
            if (workplace == null)
            {
                _selectedId = -1;
                return;
            }

            _selectedId = workplace.WorkplaceId;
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

            dgvWP.DataSource = list;

            lblMessage.Visible = list.Count == 0;
        }

        private void AddWorkplace()
        {
            using (var form = new WorkplaceForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadWorkplaces();
                }
            }
        }

        private void cmtAdd_Click(object sender, EventArgs e)
        {
            AddWorkplace();
        }

        private void EditWorkplace()
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Vui lòng chọn cơ sở cần chỉnh sửa");
                return;
            }

            using (var form = new WorkplaceForm(_selectedId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadWorkplaces();
                }
            }
        }

        private void cmtEdit_Click(object sender, EventArgs e)
        {
            EditWorkplace();
        }

        private void DeleteWorkplace()
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Vui lòng chọn cơ sở cần xóa");
                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa cơ sở này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            _service.Delete(_selectedId);
            LoadWorkplaces();

            _selectedId = -1;
        }

        private void cmtDelete_Click(object sender, EventArgs e)
        {
            DeleteWorkplace();
        }

        private void dgvWP_DoubleClick(object sender, EventArgs e)
        {
            EditWorkplace();
        }
    }
}
