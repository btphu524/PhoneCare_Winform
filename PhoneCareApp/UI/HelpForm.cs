using Microsoft.EntityFrameworkCore;
using PhoneCareApp.Data;
using PhoneCareApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneCareApp.UI
{
    public partial class HelpForm : Form
    {
        public HelpForm()
        {
            InitializeComponent();
        }

        private void HelpForm_Load(object sender, EventArgs e)
        {
            using var db = new PhoneCareDbContext();
            var dev = db.Developers.AsNoTracking().FirstOrDefault();
            if (dev != null)
            {
                lblDevName.Text = dev.DevName;
                lblDevEmail.Text = dev.Email;
                lblDevPhone.Text = dev.Phone;
            }
        }
    }
}
