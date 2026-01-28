using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.Models
{
    public class ServiceLevel
    {
        public int ServiceLevelId { get; set; }
        public string LevelName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal ExtraPrice { get; set; }
    }
}
