using PhoneCareApp.Data;
using PhoneCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.Services
{
    public class OrderDetailService
    {
        public void Add(OrderDetail od)
        {
            using var db = new PhoneCareDbContext();
            db.OrderDetails.Add(od);
            db.SaveChanges();
        }
    }
}
