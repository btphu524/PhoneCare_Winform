using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.DTO
{
    public class OrderFilterDTO
    {
        public string? ServiceLevel { get; set; }
        public int? StatusId { get; set; }
        public int? WorkplaceId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public string? Keyword { get; set; }
    }
}
