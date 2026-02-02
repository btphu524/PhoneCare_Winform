using PhoneCareApp.Data;
using PhoneCareApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneCareApp.Services
{
    public class HistoryService
    {
        public void AddOrderHistory(OrderHistory oh)
        {
            using var db = new PhoneCareDbContext();
            db.OrderHistories.Add(oh);
            db.SaveChanges();
        }

        public void AddOrderDetailHistory(OrderDetailHistory odh)
        {
            using var db = new PhoneCareDbContext();
            db.OrderDetailHistories.Add(odh);
            db.SaveChanges();
        }
    }
}
