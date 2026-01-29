using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.DTO
{
    public class WorkplaceDTO
    {
        public int WorkplaceId { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string HomePhone { get; set; } = "";
        public string Hotline { get; set; } = "";
        public bool IsDeleted { get; set; }
    }
}
