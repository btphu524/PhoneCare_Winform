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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PhoneCareApp.UI.UserControls.OrderUC
{
    public partial class OrderUC : UserControl
    {
        OrderServices _serviceOrder = new OrderServices();
        WorkplaceServices _serviceWorkplace = new WorkplaceServices();
        private int _selectedId = -1;
        int _pageIndex = 1;
        int _pageSize = 10;
        int _totalPages = 1;

        public OrderUC()
        {
            InitializeComponent();
        }

        private void OrderUC_Load(object sender, EventArgs e)
        {
            LoadPageSize();
            LoadOrders();
            LoadServicesLevel();
            LoadStatuses();
            LoadWorkplaces();
        }

        private void LoadOrders()
        {
            int? serviceLevelId = null;
            int? statusId = null;
            int? workplaceId = null;

            // ServiceLevel
            if (comboxStandard.SelectedValue != null &&
                int.TryParse(comboxStandard.SelectedValue.ToString(), out int slId) &&
                slId > 0)
            {
                serviceLevelId = slId;
            }

            // Status
            if (comboxStatus.SelectedValue != null &&
                int.TryParse(comboxStatus.SelectedValue.ToString(), out int stId) &&
                stId > 0)
            {
                statusId = stId;
            }

            // Workplace
            if (comboxWorkplace.SelectedValue != null &&
                int.TryParse(comboxWorkplace.SelectedValue.ToString(), out int wpId) &&
                wpId > 0)
            {
                workplaceId = wpId;
            }

            // Date
            DateTime? fromDate = dtFirstDate.Checked
                ? dtFirstDate.Value.Date
                : null;

            DateTime? toDate = dtSecondDate.Checked
                ? dtSecondDate.Value.Date
                : null;

            var result = _serviceOrder.GetPaged(
                _pageIndex,
                _pageSize,
                serviceLevelId,
                statusId,
                workplaceId,
                fromDate,
                toDate,
                txtSearch.Text
            );

            dgvOrder.DataSource = result.Items;

            _totalPages = result.TotalPages;

            lblCurPage.Text = $"{result.PageIndex} / {result.TotalPages}";

            UpdatePagerButtons();
        }
        private void UpdatePagerButtons()
        {
            btnFirstPage.Enabled = _pageIndex > 1;
            btnPreviousPage.Enabled = _pageIndex > 1;

            btnNextPage.Enabled = _pageIndex < _totalPages;
            btnLastPage.Enabled = _pageIndex < _totalPages;
        }

        private void LoadServicesLevel()
        {
            var serviceLevels = _serviceOrder.GetServicesLevel();

            serviceLevels.Insert(0, new ServiceLevel
            {
                ServiceLevelId = 0,
                LevelName = "-"
            });

            comboxStandard.DataSource = serviceLevels;
            comboxStandard.DisplayMember = "LevelName";
            comboxStandard.ValueMember = "ServiceLevelId";
            comboxStandard.SelectedIndex = 0;
        }

        private void LoadStatuses()
        {
            var statuses = _serviceOrder.GetStatuses();

            statuses.Insert(0, new Status
            {
                StatusId = 0,
                StatusName = "-"
            });

            comboxStatus.DataSource = statuses;
            comboxStatus.DisplayMember = "StatusName";
            comboxStatus.ValueMember = "StatusId";
            comboxStatus.SelectedIndex = 0;
        }

        private void LoadWorkplaces()
        {
            var workplaces = _serviceWorkplace.GetAll();

            workplaces.Insert(0, new WorkplaceDTO
            {
                WorkplaceId = 0,
                Name = "-"
            });

            comboxWorkplace.DataSource = workplaces;
            comboxWorkplace.DisplayMember = "Name";
            comboxWorkplace.ValueMember = "WorkplaceId";
            comboxWorkplace.SelectedIndex = 0;
        }
        private void LoadPageSize()
        {
            comboxPag.Items.Clear();
            comboxPag.Items.Add(10);
            comboxPag.Items.Add(30);
            comboxPag.Items.Add(50);
            comboxPag.Items.Add(100);

            comboxPag.SelectedItem = 10;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _pageIndex = 1;
            LoadOrders();
        }

        private void btnPreviousPage_Click(object sender, EventArgs e)
        {
            if (_pageIndex > 1)
            {
                _pageIndex--;
                LoadOrders();
            }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            _pageIndex++;
            LoadOrders();
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            _pageIndex = _totalPages;
            LoadOrders();
        }

        private void btnFirstPage_Click(object sender, EventArgs e)
        {
            _pageIndex = 1;
            LoadOrders();
        }

        private void comboxPag_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboxPag.SelectedItem == null)
                return;

            _pageSize = (int)comboxPag.SelectedItem;

            _pageIndex = 1;
            LoadOrders();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new OrderForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }
    }
}
