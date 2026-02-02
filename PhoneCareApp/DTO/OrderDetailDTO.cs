using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.DTO
{
    public class OrderDetailDTO
    {
        public int OrderDetailId { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
    }
}
