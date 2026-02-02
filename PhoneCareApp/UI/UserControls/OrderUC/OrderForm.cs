using PhoneCareApp.Data;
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
        OrderDetailService _serviceOrderDetail = new OrderDetailService();
        HistoryService _serviceHistory = new HistoryService();
        private Employee _currentEmployee;
        private Order _currentOrder;
        private List<OrderDetailDTO> _details = new();
        private decimal _levelPrice = 0;
        private decimal _detailPrice = 0;

        public OrderForm(Employee currentEmployee)
        {
            InitializeComponent();
            _currentEmployee = currentEmployee;
        }

        public OrderForm(Order currentorder, Employee currentEmployee)
        {
            InitializeComponent();
            _currentEmployee = currentEmployee;
            _currentOrder = currentorder;
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadStatuses();
            LoadTechnician();
            LoadServicesLevel();

            if (_currentOrder != null)
            {
                LoadOrder();
            }
        }

        private void LoadOrder()
        {
            txtCusName.Text = _currentOrder.CusName;
            txtCusPhone.Text = _currentOrder.CusPhone;
            txtCusAddress.Text = _currentOrder.CusAddress;
            txtProModel.Text = _currentOrder.ProductModel;
            txtProIMEI.Text = _currentOrder.ProductIMEI;
            txtProColor.Text = _currentOrder.ProductColor;
            txtProPassword.Text = _currentOrder.ProductPassword;
            txtNote.Text = _currentOrder.OrderNote;
            comboxLevel.Text = _currentOrder.ServiceLevel;
            
            var services = _currentOrder.ServiceName.Split(", ");
            chkBaoHanh.Checked = services.Contains("Bảo hành");
            chkCaiDat.Checked = services.Contains("Cài đặt");
            chkSuaChua.Checked = services.Contains("Sửa chữa");
            chkVeSinh.Checked = services.Contains("Vệ sinh");
            
            comboxTechician.Text = _currentOrder.Technician;
            comboxStatus.SelectedValue = _currentOrder.StatusId;
            
            _details = _serviceOrderDetail.GetByOrderId(_currentOrder.OrderId);
            LoadDetailGrid();
            
            _detailPrice = _details.Sum(d => d.Price);
            if (comboxLevel.SelectedItem is ServiceLevel level)
            {
                _levelPrice = level.ExtraPrice;
            }
            UpdateTotalAmount();
            
            this.Text = "Chỉnh sửa đơn hàng";
            btnSave.Text = "Cập nhật";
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
            comboxLevel.ValueMember = "LevelName";
            comboxLevel.SelectedIndex = 0;
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            using (var form = new OrderDetailForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _details.Add(form.Detail);
                    LoadDetailGrid();
                    _detailPrice = _details.Sum(d => d.Price);
                }
                UpdateTotalAmount();
            }
        }

        private void LoadDetailGrid()
        {
            dgvService.DataSource = null;
            dgvService.DataSource = _details;
        }
        private string GetSelectedServiceNames()
        {
            var services = new List<string>();

            if (chkBaoHanh.Checked) services.Add("Bảo hành");
            if (chkCaiDat.Checked) services.Add("Cài đặt");
            if (chkSuaChua.Checked) services.Add("Sửa chữa");
            if (chkVeSinh.Checked) services.Add("Vệ sinh");

            return string.Join(", ", services);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Valid()) return;
            
            if (_currentOrder != null)
            {
                _currentOrder.CusName = txtCusName.Text;
                _currentOrder.CusPhone = txtCusPhone.Text;
                _currentOrder.CusAddress = txtCusAddress.Text;
                _currentOrder.ProductModel = txtProModel.Text;
                _currentOrder.ProductIMEI = txtProIMEI.Text;
                _currentOrder.ProductColor = txtProColor.Text;
                _currentOrder.ProductPassword = txtProPassword.Text;
                _currentOrder.OrderNote = txtNote.Text;
                _currentOrder.ServiceLevel = comboxLevel.Text;
                _currentOrder.ServiceName = GetSelectedServiceNames();
                _currentOrder.Technician = comboxTechician.Text;
                _currentOrder.TotalAmount = decimal.Parse(lblTotalAmount.Text);
                _currentOrder.ModifyBy = _currentEmployee.Username;
                _currentOrder.DateModify = DateTime.Now;
                _currentOrder.StatusId = (int)comboxStatus.SelectedValue!;
                _serviceOrder.Update(_currentOrder);

                foreach (var d in _details)
                {
                    if (d.OrderDetailId == 0)
                    {
                        var newdetail = new OrderDetail
                        {
                            OrderId = _currentOrder.OrderId,
                            Name = d.Name,
                            Price = d.Price,
                            CreatedBy = _currentEmployee.Username,
                            ModifyBy = _currentEmployee.Username,
                            DateCreated = DateTime.Now,
                            DateModify = DateTime.Now
                        };
                        _serviceOrderDetail.Add(newdetail);
                    }
                    else
                    {
                        var detail = new OrderDetail
                        {
                            OrderDetailId = d.OrderDetailId,
                            OrderId = _currentOrder.OrderId,
                            Name = d.Name,
                            Price = d.Price,
                            ModifyBy = _currentEmployee.Username,
                            CreatedBy = _currentOrder.CreatedBy,
                            DateCreated = _currentOrder.DateCreated,
                            DateModify = DateTime.Now
                        };
                        _serviceOrderDetail.Update(detail);
                    }
                }

                // Save to history
                var orderHistory = MapToOrderHistory(_currentOrder);
                _serviceHistory.AddOrderHistory(orderHistory);

                foreach (var d in _details)
                {
                    var detailHistory = MapToOrderDetailHistory(new OrderDetail
                    {
                        OrderDetailId = d.OrderDetailId,
                        OrderId = _currentOrder.OrderId,
                        Name = d.Name,
                        Price = d.Price,
                        CreatedBy = _currentOrder.CreatedBy,
                        ModifyBy = _currentEmployee.Username,
                        DateCreated = _currentOrder.DateCreated,
                        DateModify = DateTime.Now
                    });
                    _serviceHistory.AddOrderDetailHistory(detailHistory);
                }
            }
            else
            {
                var od = new Order
                {
                    CusName = txtCusName.Text,
                    CusPhone = txtCusPhone.Text,
                    CusAddress = txtCusAddress.Text,
                    ProductModel = txtProModel.Text,
                    ProductIMEI = txtProIMEI.Text,
                    ProductColor = txtProColor.Text,
                    ProductPassword = txtProPassword.Text,
                    OrderNote = txtNote.Text,
                    ServiceLevel = comboxLevel.Text,
                    ServiceName = GetSelectedServiceNames(),
                    Technician = comboxTechician.Text,
                    TotalAmount = decimal.Parse(lblTotalAmount.Text),
                    CreatedBy = _currentEmployee.Username,
                    ModifyBy = _currentEmployee.Username,
                    DateCreated = DateTime.Now,
                    DateModify = DateTime.Now,
                    EmployeeId = _currentEmployee.EmployeeId,
                    StatusId = (int)comboxStatus.SelectedValue!,
                    WorkplaceId = _currentEmployee.WorkplaceId,
                };
                _serviceOrder.Add(od);
                int orderId = od.OrderId;

                var oderHistory = MapToOrderHistory(od);
                _serviceHistory.AddOrderHistory(oderHistory);

                foreach (var d in _details)
                {
                    var detail = new OrderDetail
                    {
                        OrderId = orderId,
                        Name = d.Name,
                        Price = d.Price,
                        CreatedBy = _currentEmployee.Username,
                        ModifyBy = _currentEmployee.Username,
                        DateCreated = DateTime.Now,
                        DateModify = DateTime.Now
                    };
                    _serviceOrderDetail.Add(detail);

                    var detailHistory = MapToOrderDetailHistory(detail);
                    _serviceHistory.AddOrderDetailHistory(detailHistory);
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void comboxLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboxLevel.SelectedItem is ServiceLevel level)
            {
                _levelPrice = level.ExtraPrice;
            }
            UpdateTotalAmount();
        }

        private void UpdateTotalAmount()
        {
            lblTotalAmount.Text = $"{_detailPrice + _levelPrice}";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool Valid()
        {
            if (string.IsNullOrWhiteSpace(txtCusName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng");
                txtCusName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCusPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại");
                txtCusPhone.Focus();
                return false;
            }

            if (!txtCusPhone.Text.All(char.IsDigit) || txtCusPhone.Text.Length < 9)
            {
                MessageBox.Show("Số điện thoại không hợp lệ");
                txtCusPhone.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCusAddress.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ");
                txtCusAddress.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProModel.Text))
            {
                MessageBox.Show("Vui lòng nhập model sản phẩm");
                txtProModel.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProIMEI.Text))
            {
                MessageBox.Show("Vui lòng nhập IMEI");
                txtProIMEI.Focus();
                return false;
            }

            if (_serviceOrder.IsImeiInActiveOrder(
                    txtProIMEI.Text.Trim(),
                    _currentOrder?.OrderId))
            {
                MessageBox.Show("IMEI đang tồn tại trong đơn hàng chưa hoàn thành");
                return false;
            }

            if (comboxLevel.SelectedIndex <= 0)
            {
                MessageBox.Show("Vui lòng chọn cấp độ dịch vụ");
                comboxLevel.Focus();
                return false;
            }

            if (!chkBaoHanh.Checked && !chkCaiDat.Checked &&
                !chkSuaChua.Checked && !chkVeSinh.Checked)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một dịch vụ");
                return false;
            }

            if (_details.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một dịch vụ chi tiết");
                return false;
            }

            if (comboxTechician.SelectedIndex <= 0)
            {
                MessageBox.Show("Vui lòng chọn kỹ thuật viên");
                comboxTechician.Focus();
                return false;
            }

            if (comboxStatus.SelectedIndex <= 0)
            {
                MessageBox.Show("Vui lòng chọn trạng thái đơn hàng");
                comboxStatus.Focus();
                return false;
            }

            return true;
        }

        private OrderHistory MapToOrderHistory(Order order)
        {
            return new OrderHistory
            {
                OrderId = order.OrderId,
                CusName = order.CusName,
                CusPhone = order.CusPhone,
                CusAddress = order.CusAddress,
                ProductModel = order.ProductModel,
                ProductIMEI = order.ProductIMEI,
                ProductColor = order.ProductColor,
                ProductPassword = order.ProductPassword,
                OrderNote = order.OrderNote,
                ServiceName = order.ServiceName,
                ServiceLevel = order.ServiceLevel,
                Technician = order.Technician,
                TotalAmount = order.TotalAmount,
                CreatedBy = order.CreatedBy,
                ModifyBy = _currentEmployee.Username,
                DateCreated = order.DateCreated,
                DateModify = DateTime.Now,
                EmployeeId = order.EmployeeId,
                WorkplaceId = order.WorkplaceId,
                StatusId = order.StatusId
            };
        }
        private OrderDetailHistory MapToOrderDetailHistory(OrderDetail detail)
        {
            return new OrderDetailHistory
            {
                OrderDetailId = detail.OrderDetailId,
                OrderId = detail.OrderId,
                Name = detail.Name,
                Price = detail.Price,
                CreatedBy = detail.CreatedBy,
                ModifyBy = _currentEmployee.Username,
                DateCreated = detail.DateCreated,
                DateModify = DateTime.Now
            };
        }
    }
}
