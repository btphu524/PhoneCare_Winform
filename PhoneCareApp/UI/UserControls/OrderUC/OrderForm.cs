using PhoneCareApp.DTO;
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

namespace PhoneCareApp.UI.UserControls.OrderUC
{
    public partial class OrderForm : Form
    {
        OrderServices _serviceOrder = new OrderServices();

        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadStatuses();
            LoadTechnician();
            LoadServicesLevel();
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

        private void LoadTechnician()
        {
            var technicians = _serviceOrder.GetTechnician();

            technicians.Insert(0, new EmployeeDTO
            {
                EmployeeId = 0,
                FullName = "-",
                Role = ""
            });

            comboxTechician.DataSource = technicians;
            comboxTechician.DisplayMember = "FullName";
            comboxTechician.ValueMember = "EmployeeId";
            comboxTechician.SelectedIndex = 0;
        }

        private void LoadServicesLevel()
        {
            var serviceLevels = _serviceOrder.GetServicesLevel();

            serviceLevels.Insert(0, new ServiceLevel
            {
                ServiceLevelId = 0,
                LevelName = "-"
            });

            comboxLevel.DataSource = serviceLevels;
            comboxLevel.DisplayMember = "LevelName";
            comboxLevel.ValueMember = "ServiceLevelId";
            comboxLevel.SelectedIndex = 0;
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            //var orderDetail = new OrderDetail
            //{
                
            //}
        }
    }
}
