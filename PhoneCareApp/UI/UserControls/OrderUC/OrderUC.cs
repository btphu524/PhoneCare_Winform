using PhoneCareApp.DTO;
using PhoneCareApp.Models;
using PhoneCareApp.Services;
using ClosedXML.Excel;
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
using PhoneCareApp.Data;

namespace PhoneCareApp.UI.UserControls.OrderUC
{
    public partial class OrderUC : UserControl
    {
        OrderServices _serviceOrder;
        WorkplaceServices _serviceWorkplace = new WorkplaceServices();
        private int _selectedId = -1;
        private Employee _currentEmployee;
        private PagedResult<OrderDTO>? _pageResult;

        int _pageIndex = 1;
        int _pageSize = 10;
        int _totalPages = 1;

        public OrderUC(Employee currentEmployee)
        {
            InitializeComponent();
            _currentEmployee = currentEmployee;
            _serviceOrder = new OrderServices(_currentEmployee);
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
            if (backgroundWorker.IsBusy)
                return;

            toolStripStatusLabel.Text = "Đang tải đơn hàng...";
            toolStripProgressBar.Visible = true;
            toolStripProgressBar.Style = ProgressBarStyle.Marquee;
            
            backgroundWorker.RunWorkerAsync();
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
            comboxStandard.ValueMember = "LevelName";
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
            if (_currentEmployee.Role == "Admin")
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
            else
            {
                var workplaces = _serviceWorkplace
                    .GetAll()
                    .Where(w => w.WorkplaceId == _currentEmployee.WorkplaceId)
                    .ToList();

                comboxWorkplace.DataSource = workplaces;
                comboxWorkplace.DisplayMember = "Name";
                comboxWorkplace.ValueMember = "WorkplaceId";

                comboxWorkplace.SelectedValue = _currentEmployee.WorkplaceId;
                comboxWorkplace.Enabled = false;
            }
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

        private void dgvOrder_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrder.CurrentRow == null)
            {
                _selectedId = -1;
                return;
            }

            var order = dgvOrder.CurrentRow.DataBoundItem as OrderDTO;
            if (order == null)
            {
                _selectedId = -1;
                return;
            }

            _selectedId = order.OrderId;
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(dgvOrder);
        }
        private void ExportToExcel(DataGridView dgv)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.FileName = "DanhSachDonHang.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                // Lấy danh sách OrderId đang hiển thị
                var orderIds = dgv.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow)
                    .Select(r => Convert.ToInt32(r.Cells["OrderId"].Value))
                    .ToList();

                using var _context = new PhoneCareDbContext();

                // OrderDetail gộp thành chuỗi
                var orderDetailDict = _context.OrderDetails
                .Where(x => orderIds.Contains(x.OrderId))
                .GroupBy(x => x.OrderId)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(", ",
                        g.Select(d => $"{d.Name} ({d.Price:N0})"))
                );

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Orders");

                    // 3. Header
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        ws.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
                        ws.Cell(1, i + 1).Style.Font.Bold = true;
                    }

                    int detailColIndex = dgv.Columns.Count + 1;
                    ws.Cell(1, detailColIndex).Value = "OrderDetails";
                    ws.Cell(1, detailColIndex).Style.Font.Bold = true;

                    // 4. Data
                    int row = 2;
                    foreach (DataGridViewRow dgvr in dgv.Rows)
                    {
                        if (dgvr.IsNewRow) continue;

                        for (int col = 0; col < dgv.Columns.Count; col++)
                        {
                            ws.Cell(row, col + 1)
                                .SetValue(dgvr.Cells[col].Value?.ToString());
                        }

                        int orderId = Convert.ToInt32(dgvr.Cells["OrderId"].Value);

                        if (orderDetailDict.TryGetValue(orderId, out string detailText))
                            ws.Cell(row, detailColIndex).Value = detailText;
                        else
                            ws.Cell(row, detailColIndex).Value = "";

                        row++;
                    }

                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
        }

        private void AddOrder()
        {
            using (var form = new OrderForm(_currentEmployee))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void cmtAdd_Click(object sender, EventArgs e)
        {
            AddOrder();
        }

        private void EditOrder()
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần chỉnh sửa");
                return;
            }

            var _order = _serviceOrder.GetById(_selectedId);

            using (var form = new OrderForm(_order!, _currentEmployee))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                }
            }
        }

        private void cmtEdit_Click(object sender, EventArgs e)
        {
            EditOrder();
        }

        private void dgvOrder_DoubleClick(object sender, EventArgs e)
        {
            EditOrder();
        }

        private void backgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            string? serviceLevel = null;
            int? statusId = null;
            int? workplaceId = null;

            // ServiceLevel
            if (comboxStandard.SelectedValue != null)
            {
                var sl = comboxStandard.SelectedValue.ToString();

                if (!string.IsNullOrWhiteSpace(sl) && sl != "-")
                {
                    serviceLevel = sl;
                }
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

            _pageResult = _serviceOrder.GetPaged(
                _pageIndex,
                _pageSize,
                serviceLevel,
                statusId,
                workplaceId,
                fromDate,
                toDate,
                txtSearch.Text
            );
        }

        private void backgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            toolStripProgressBar.Value = e.ProgressPercentage;
        }

        private void backgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            dgvOrder.DataSource = null;
            dgvOrder.DataSource = _pageResult!.Items;

            _totalPages = _pageResult.TotalPages;

            lblCurPage.Text = $"{_pageResult.PageIndex} / {_pageResult.TotalPages}";

            UpdatePagerButtons();

            toolStripProgressBar.Visible = false;
            toolStripStatusLabel.Text = $"Đã tải {_pageResult.Items.Count} đơn hàng";
        }
    }
}
