using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.Models
{
    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ServiceId { get; set; }
        public string Name { get; set; } = null!; // snapshot ServiceName
        public decimal Price { get; set; }
        public string CreatedBy { get; set; } = null!;
        public string ModifyBy { get; set; } = null!;
        public DateTime DateCreated { get; set; }
        public DateTime? DateModify { get; set; }


        public Order Order { get; set; } = null!;
        public Service Service { get; set; } = null!;
    }
}
