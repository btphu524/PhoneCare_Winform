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
    public partial class OrderDetailForm : Form
    {
        public OrderDetailDTO Detail { get; private set; }

        public OrderDetailForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Detail = new OrderDetailDTO
            {
                Name = txtNameService.Text,
                Price = decimal.Parse(txtPrice.Text)
            };
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                lblPrice.Text = "0 VNĐ";
                return;
            }

            if (decimal.TryParse(txtPrice.Text, out decimal price))
            {
                lblPrice.Text = $"{price:#,##0} VNĐ";
            }
            else
            {
                lblPrice.Text = "0 VNĐ";
            }
        }
    }
}
