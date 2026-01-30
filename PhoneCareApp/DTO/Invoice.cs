using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.DTO
{
    public class Invoice
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = null!;
        public string CustomerPhone { get; set; } = null!;
        public string CustomerAddress { get; set; } = null!;

        public string ProductModel { get; set; } = null!;
        public string IMEI { get; set; } = null!;
        public string Color { get; set; } = null!;
        public string Password { get; set; } = null!;

        public int TechnicianId { get; set; }
        public int StatusId { get; set; }
        public string Note { get; set; } = null!;

        public DateTime CreatedDate { get; set; }
    }
}
