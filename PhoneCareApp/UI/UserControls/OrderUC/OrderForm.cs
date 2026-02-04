using PhoneCareApp.Data;
using PhoneCareApp.DTO;
using PhoneCareApp.Models;
using PhoneCareApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneCareApp.UI.UserControls.OrderUC
{
    public partial class OrderForm : Form
    {
        OrderServices _serviceOrder;
        OrderDetailService _serviceOrderDetail = new OrderDetailService();
        HistoryService _serviceHistory = new HistoryService();
        private Employee _currentEmployee;
        private Order _currentOrder;
        private List<OrderDetailDTO> _details = new();
        private List<OrderDetailDTO> _deletedDetails = new();
        private decimal _levelPrice = 0;
        private decimal _detailPrice = 0;
        int y;
        int pageWidth = 220;
        int leftMargin = 5;
        int rightMargin = 5;
        int orderId;

        public OrderForm(Employee currentEmployee)
        {
            InitializeComponent();
            _currentEmployee = currentEmployee;
            _serviceOrder = new OrderServices(_currentEmployee);
            configDocument();
        }

        public OrderForm(Order currentorder, Employee currentEmployee)
        {
            InitializeComponent();
            _currentEmployee = currentEmployee;
            _currentOrder = currentorder;
            _serviceOrder = new OrderServices(_currentEmployee);
            configDocument();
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
                foreach (var d in _deletedDetails)
                {
                    _serviceOrderDetail.Delete(d.OrderDetailId);
                }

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
                orderId = od.OrderId;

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
            lblTotalAmount.Text = $"{_detailPrice + _levelPrice:#,##0}";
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

        public string GenerateOrderCodeSimple()
        {
            return $"#PC{_currentOrder.DateCreated:yyyyMMdd}-{_currentOrder.OrderId:000000}";
        }


        private void printDocumentInvoice_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Font normal = new Font("Arial", 9);
            Font italic = new Font("Arial", 8, FontStyle.Italic);
            Font bold = new Font("Arial", 9, FontStyle.Bold);
            Font title = new Font("Arial", 11, FontStyle.Bold);

            y = 5;

            DrawCenter(g, "PHONECARE", title);
            DrawCenter(g, "www.phonecare.com.vn", normal);
            DrawCenter(g, $"Địa chỉ: {_currentEmployee.Workplace.Address}", normal);
            DrawCenter(g, $"Điện thoại: {_currentEmployee.Phone}", normal);

            y += 10;

            DrawCenter(g, "HÓA ĐƠN THANH TOÁN", bold);
            y += 20;

            DrawLeft(g, $"Mã phiếu: {GenerateOrderCodeSimple()}", normal);
            DrawLeft(g, $"Ngày: {DateTime.Now:dd/MM/yyyy HH:mm}", normal);
            DrawLeft(g, $"Người lập: {_currentEmployee.FullName}", normal);
            DrawLeft(g, $"Người thu: {_currentEmployee.FullName}", normal);
            DrawLeft(g, $"Loại dịch vụ: {GetSelectedServiceNames()}", normal);
            y += 20;

            DrawLeft(g, $"Khách hàng: {txtCusName.Text}", normal);
            DrawLeft(g, $"Điện thoại: {txtCusPhone.Text}", normal);
            DrawLeftWrap(g, $"Địa chỉ: {txtCusAddress.Text}", normal);
            y += 10;

            DrawLeft(g, $"Model: {txtProModel.Text}", normal);
            DrawLeft(g, $"IMEI: {txtProIMEI.Text}", normal);
            DrawLeft(g, $"Màu sắc: {txtProColor.Text}", normal);
            DrawLeft(g, $"Mật khẩu: {txtProPassword.Text}", normal);
            y += 10;

            DrawLine(g);
            y -= 5;

            decimal total = 0;

            foreach (DataGridViewRow row in dgvService.Rows)
            {
                if (row.IsNewRow) continue;

                string service = row.Cells["Name"].Value.ToString();
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

                DrawLeftWrap(g, service, normal);
                DrawRight(g, price.ToString("#,##0"), normal);

                total += price;
                y += 5;
            }

            y += 6;
            DrawLine(g);

            DrawRight(g, $"Tổng tiền: {total:#,##0} VNĐ", bold);
            y += 15;

            DrawParagraph(g, "Lưu ý: Quý khách vui lòng kiểm tra máy trước khi rời khỏi cửa hàng.", italic);
            y += 10;

            DrawCenter(g, "Cảm ơn quý khách!", normal);

            g.DrawString("", normal, Brushes.Black, 0, y);
            y += 30;
            g.DrawString("", normal, Brushes.Black, 0, y);

            e.HasMorePages = false;
        }

        void DrawLeft(Graphics g, string text, Font font)
        {
            g.DrawString(text, font, Brushes.Black, 5, y);
            y += 14;
        }
        void DrawLeftWrap(Graphics g, string text, Font font)
        {
            float width = printDocumentInvoice.DefaultPageSettings.PaperSize.Width - 30;

            RectangleF rect = new RectangleF(5, y, width, 1000);

            g.DrawString(text, font, Brushes.Black, rect);

            SizeF size = g.MeasureString(text, font, (int)width);
            y += (int)size.Height + 2;
        }

        void DrawRight(Graphics g, string text, Font font)
        {
            y += 2;
            int width = printDocumentInvoice.DefaultPageSettings.PaperSize.Width - 10;
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, Brushes.Black, width - size.Width, y);
            y += 10;
        }

        void DrawCenter(Graphics g, string text, Font font)
        {
            int width = printDocumentInvoice.DefaultPageSettings.PaperSize.Width;
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, Brushes.Black, (width - size.Width) / 2, y);
            y += 14;
        }

        void DrawLine(Graphics g)
        {
            g.DrawLine(Pens.Black, 5, y,
                printDocumentInvoice.DefaultPageSettings.PaperSize.Width - 5, y);
            y += 12;
        }

        void DrawParagraph(Graphics g, string text, Font font)
        {
            float width = pageWidth - leftMargin - rightMargin - 30;

            RectangleF rect = new RectangleF(
                leftMargin,
                y,
                width,
                500
            );

            g.DrawString(text, font, Brushes.Black, rect);

            SizeF size = g.MeasureString(
                text,
                font,
                (int)width
            );

            y += (int)size.Height + 5;
        }

        private void configDocument()
        {
            printDocumentInvoice.DefaultPageSettings.PaperSize =
                new PaperSize("Receipt58mm", 200, 1000);

            printDocumentInvoice.DefaultPageSettings.Margins =
                new Margins(5, 5, 5, 5);

            printDocumentReceipt.DefaultPageSettings.PaperSize =
                new PaperSize("Receipt58mm", 200, 1000);
            printDocumentReceipt.DefaultPageSettings.Margins =
                new Margins(5, 5, 5, 5);
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            printPreviewDialogInvoice.ShowDialog();
            using (PrintDialog dlg = new PrintDialog())
            {
                dlg.Document = printDocumentInvoice;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    y = 10;
                    printDocumentInvoice.Print();

                    MessageBox.Show("In hóa đơn thành công!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đã hủy in hóa đơn.");
                }
            }
        }

        private void printDocumentReceipt_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Font normal = new Font("Arial", 9);
            Font italic = new Font("Arial", 8, FontStyle.Italic);
            Font bold = new Font("Arial", 9, FontStyle.Bold);
            Font title = new Font("Arial", 11, FontStyle.Bold);

            y = 5;

            DrawCenter(g, "PHONECARE", title);
            DrawCenter(g, "www.phonecare.com.vn", normal);
            DrawCenter(g, $"Địa chỉ: {_currentEmployee.Workplace.Address}", normal);
            DrawCenter(g, $"Điện thoại: {_currentEmployee.Phone}", normal);

            y += 10;

            DrawCenter(g, "PHIẾU NHẬN MÁY", bold);
            y += 20;

            DrawLeft(g, $"Mã phiếu: {GenerateOrderCodeSimple()}", normal);
            DrawLeft(g, $"Ngày: {DateTime.Now:dd/MM/yyyy HH:mm}", normal);
            DrawLeft(g, $"Người lập: {_currentEmployee.FullName}", normal);
            DrawLeft(g, $"Loại dịch vụ: {GetSelectedServiceNames()}", normal);
            y += 20;

            DrawLeft(g, $"Khách hàng: {txtCusName.Text}", normal);
            DrawLeft(g, $"Điện thoại: {txtCusPhone.Text}", normal);
            DrawLeftWrap(g, $"Địa chỉ: {txtCusAddress.Text}", normal);
            y += 10;

            DrawLeft(g, $"Model: {txtProModel.Text}", normal);
            DrawLeft(g, $"IMEI: {txtProIMEI.Text}", normal);
            DrawLeft(g, $"Màu sắc: {txtProColor.Text}", normal);
            DrawLeft(g, $"Mật khẩu: {txtProPassword.Text}", normal);
            y += 10;

            DrawParagraph(g, $"Lỗi gặp phải: {txtNote.Text}", normal); y += 20;

            DrawLine(g);

            y -= 5;

            decimal total = 0;

            foreach (DataGridViewRow row in dgvService.Rows)
            {
                if (row.IsNewRow) continue;

                string service = row.Cells["Name"].Value.ToString();
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

                DrawLeftWrap(g, service, normal);
                DrawRight(g, price.ToString("#,##0"), normal);

                total += price;
                y += 5;
            }

            y += 6;
            DrawLine(g);

            DrawRight(g, $"Tổng tiền: {total:#,##0} VNĐ", bold);
            y += 15;

            DrawParagraph(g, "Lưu ý: Cửa hàng chỉ bảo quản máy trong 3 tháng. Máy để quá 3 tháng thất lạc cửa hàng không chịu trách nhiệm.", italic);
            y += 10;

            DrawCenter(g, "Cảm ơn quý khách!", normal);

            g.DrawString("", normal, Brushes.Black, 0, y);
            y += 30;
            g.DrawString("", normal, Brushes.Black, 0, y);

            e.HasMorePages = false;
        }

        private void btnPhieuNhan_Click(object sender, EventArgs e)
        {
            printPreviewDialogReceipt.ShowDialog();
            using (PrintDialog dlg = new PrintDialog())
            {
                dlg.Document = printDocumentReceipt;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    y = 10;
                    printDocumentReceipt.Print();

                    MessageBox.Show("In phiếu nhận thành công!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đã hủy in phiếu nhận.");
                }
            }
        }

        private void cmtAddDetail_Click(object sender, EventArgs e)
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

        private void cmtDeleteDetail_Click(object sender, EventArgs e)
        {
            if (dgvService.SelectedRows.Count == 0) return;

            var item = dgvService.SelectedRows[0].DataBoundItem as OrderDetailDTO;
            if (item == null) return;

            if (MessageBox.Show(
                "Bạn có chắc muốn xóa dịch vụ này?",
                "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            // Nếu detail đã tồn tại DB đưa vào danh sách chờ xóa
            if (item.OrderDetailId > 0)
            {
                _deletedDetails.Add(item);
            }

            _details.Remove(item);
            LoadDetailGrid();

            _detailPrice = _details.Sum(d => d.Price);
            UpdateTotalAmount();
        }
    }
}
