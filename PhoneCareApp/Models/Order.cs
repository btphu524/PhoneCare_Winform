using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PhoneCareApp.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CusName { get; set; } = null!;
        public string CusPhone { get; set; } = null!;
        public string CusAddress { get; set; } = null!;
        public string ProductModel { get; set; } = null!;
        public string ProductIMEI { get; set; } = null!;
        public string ProductColor { get; set; } = null!;
        public string ProductPassword { get; set; } = null!;
        public string OrderNote { get; set; } = null!;
        public string ServiceName { get; set; } = null!;
        public string ServiceLevel { get; set; } = null!;
        public string Technician { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public string CreatedBy { get; set; } = null!;
        public string ModifyBy { get; set; } = null!;
        public DateTime DateCreated { get; set; }
        public DateTime? DateModify { get; set; }

        public int EmployeeId { get; set; }
        public int WorkplaceId { get; set; }
        public int StatusId { get; set; }


        public Employee Employee { get; set; } = null!;
        public Workplace Workplace { get; set; } = null!;
        public Status Status { get; set; } = null!;


        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
