using PhoneCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.DTO
{
    public class OrderDTO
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
        public decimal TotalAmount { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime DateCreated { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string StatusName{ get; set; } = null!;
        public int ServiceLevelId { get; set; }
    }
}
