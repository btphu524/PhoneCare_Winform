using Microsoft.EntityFrameworkCore;
using PhoneCareApp.Data;
using PhoneCareApp.DTO;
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

        public List<OrderDetailDTO> GetByOrderId(int orderId)
        {
            using var db = new PhoneCareDbContext();
            return db.OrderDetails
                    .AsNoTracking()
                    .Where(od => od.OrderId == orderId)
                    .Select(od => new OrderDetailDTO
                    {
                        OrderDetailId = od.OrderDetailId,
                        Name = od.Name,
                        Price = od.Price,
                    })
                    .ToList();
        }

        public void Update(OrderDetail od)
        {
            using var db = new PhoneCareDbContext();
            db.OrderDetails.Update(od);
            db.SaveChanges();
        }

        public void Delete(int orderDetailId)
        {
            using var db = new PhoneCareDbContext();
            var od = new OrderDetail { OrderDetailId = orderDetailId };
            db.OrderDetails.Remove(od);
            db.SaveChanges();
        }
    }
}
